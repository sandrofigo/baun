using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Baun.ApiDocs;

/// <summary>
/// Writes types and members as C# declarations, such as <c>public static ToolResult Run(params string[] arguments)</c>.
/// </summary>
sealed class CSharp
{
    static readonly Dictionary<Type, string> Keywords = new()
    {
        [typeof(void)] = "void", [typeof(object)] = "object", [typeof(string)] = "string", [typeof(bool)] = "bool",
        [typeof(char)] = "char", [typeof(byte)] = "byte", [typeof(sbyte)] = "sbyte", [typeof(short)] = "short",
        [typeof(ushort)] = "ushort", [typeof(int)] = "int", [typeof(uint)] = "uint", [typeof(long)] = "long",
        [typeof(ulong)] = "ulong", [typeof(float)] = "float", [typeof(double)] = "double", [typeof(decimal)] = "decimal",
        [typeof(nint)] = "nint", [typeof(nuint)] = "nuint",
    };

    static readonly Dictionary<string, string> Operators = new()
    {
        ["op_Equality"] = "==", ["op_Inequality"] = "!=", ["op_Addition"] = "+", ["op_Subtraction"] = "-",
        ["op_Multiply"] = "*", ["op_Division"] = "/", ["op_Modulus"] = "%", ["op_LessThan"] = "<",
        ["op_GreaterThan"] = ">", ["op_LessThanOrEqual"] = "<=", ["op_GreaterThanOrEqual"] = ">=",
        ["op_UnaryNegation"] = "-", ["op_UnaryPlus"] = "+", ["op_LogicalNot"] = "!", ["op_BitwiseAnd"] = "&",
        ["op_BitwiseOr"] = "|", ["op_ExclusiveOr"] = "^", ["op_True"] = "true", ["op_False"] = "false",
    };

    readonly NullabilityInfoContext nullability = new();

    /// <summary>
    /// The name of a type as C# code, such as <c>IEnumerable&lt;string?&gt;</c>.
    /// </summary>
    public string Type(Type type, NullabilityInfo? info = null)
    {
        if (type.IsByRef) return Type(type.GetElementType()!, info);
        if (Nullable.GetUnderlyingType(type) is { } underlying) return Type(underlying) + "?";

        string name;
        if (type.IsArray) name = Type(type.GetElementType()!, info?.ElementType) + "[" + new string(',', type.GetArrayRank() - 1) + "]";
        else if (type.IsGenericParameter) name = type.Name;
        else if (Keywords.TryGetValue(type, out string? keyword)) name = keyword;
        else if (type.IsGenericType && type.FullName?.StartsWith("System.ValueTuple`", StringComparison.Ordinal) == true)
            name = "(" + string.Join(", ", type.GetGenericArguments().Select((argument, i) => Type(argument, info?.GenericTypeArguments.ElementAtOrDefault(i)))) + ")";
        else
        {
            name = (type.IsNested ? Name(type.DeclaringType!) + "." : "") + Name(type);
            if (type.IsGenericType)
                name += "<" + string.Join(", ", type.GetGenericArguments().Select((argument, i) => Type(argument, info?.GenericTypeArguments.ElementAtOrDefault(i)))) + ">";
        }

        bool nullable = info is not null && (info.ReadState == NullabilityState.Nullable || info.WriteState == NullabilityState.Nullable);
        return !type.IsValueType && nullable ? name + "?" : name;
    }

    /// <summary>
    /// The name of a type without its generic arity, such as <c>ToolCommand</c> for <c>ToolCommand`1</c>.
    /// </summary>
    public static string Name(Type type) => type.Name.Split('`')[0];

    /// <summary>
    /// The name of a type with the names of its type parameters, such as <c>ToolCommand&lt;TSelf&gt;</c>.
    /// </summary>
    public static string Title(Type type)
    {
        string name = (type.IsNested ? Name(type.DeclaringType!) + "." : "") + Name(type);
        return type.IsGenericTypeDefinition ? name + "<" + string.Join(", ", type.GetGenericArguments().Select(argument => argument.Name)) + ">" : name;
    }

    /// <summary>
    /// The C# keyword of a type by its full name, such as <c>string</c> for <c>System.String</c>.
    /// </summary>
    public static string? Keyword(string fullName) => Keywords.FirstOrDefault(pair => pair.Key.FullName == fullName).Value;

    public static bool IsDelegate(Type type) => type.BaseType == typeof(MulticastDelegate);

    public string Declaration(Type type)
    {
        string access = type.IsNestedFamily || type.IsNestedFamORAssem ? "protected" : "public";

        if (IsDelegate(type))
        {
            MethodInfo invoke = type.GetMethod("Invoke")!;
            return $"{access} delegate {Return(invoke)} {Title(type)}({Parameters(invoke.GetParameters(), false)});";
        }

        string kind;
        if (type.IsInterface) kind = "interface";
        else if (type.IsEnum) kind = "enum";
        else if (type.IsValueType)
            kind = (Has(type, typeof(IsReadOnlyAttribute)) ? "readonly " : "") + (IsRecord(type) ? "record struct" : "struct");
        else
            kind = (type.IsAbstract && type.IsSealed ? "static " : type.IsAbstract ? "abstract " : type.IsSealed ? "sealed " : "") +
                   (IsRecord(type) ? "record" : "class");

        var bases = new List<string>();
        if (type.IsEnum)
        {
            Type underlying = Enum.GetUnderlyingType(type);
            if (underlying != typeof(int)) bases.Add(Type(underlying));
        }
        else
        {
            if (type.BaseType is { } baseType && baseType != typeof(object) && baseType != typeof(ValueType)) bases.Add(Type(baseType));
            bases.AddRange(DirectInterfaces(type).Select(i => Type(i)));
        }

        string declaration = $"{access} {kind} {Title(type)}";
        if (type.IsInterface && type.IsGenericTypeDefinition)
            declaration = $"{access} {kind} {Name(type)}<{string.Join(", ", type.GetGenericArguments().Select(Variance))}>";

        return declaration + (bases.Count > 0 ? " : " + string.Join(", ", bases) : "") + Constraints(type.GetGenericArguments());
    }

    public string Declaration(MemberInfo member)
    {
        bool inInterface = member.DeclaringType!.IsInterface;

        switch (member)
        {
            case ConstructorInfo constructor:
                return $"{Access(constructor)} {Name(constructor.DeclaringType!)}({Parameters(constructor.GetParameters(), false)})";

            case MethodInfo method when method.Name is "op_Implicit" or "op_Explicit":
                return $"{Access(method)} static {(method.Name == "op_Implicit" ? "implicit" : "explicit")} operator {Return(method)}({Parameters(method.GetParameters(), false)})";

            case MethodInfo method when Operators.TryGetValue(method.Name, out string? symbol):
                return $"{Access(method)} static {Return(method)} operator {symbol}({Parameters(method.GetParameters(), false)})";

            case MethodInfo method:
                string generic = method.IsGenericMethod ? "<" + string.Join(", ", method.GetGenericArguments().Select(a => a.Name)) + ">" : "";
                bool extension = Has(method, typeof(ExtensionAttribute));
                return Prefix(method, inInterface) + $"{Return(method)} {method.Name}{generic}({Parameters(method.GetParameters(), extension)})" +
                       Constraints(method.IsGenericMethod ? method.GetGenericArguments() : []);

            case PropertyInfo property:
                MethodInfo accessor = (property.GetMethod is { } get && IsVisible(get) ? get : property.SetMethod)!;
                string name = property.GetIndexParameters() is { Length: > 0 } index ? $"this[{Parameters(index, false)}]" : property.Name;
                string required = Has(property, typeof(RequiredMemberAttribute)) ? "required " : "";
                return Prefix(accessor, inInterface) + required + $"{Type(property.PropertyType, nullability.Create(property))} {name} {{ {Accessors(property, accessor)} }}";

            case FieldInfo field:
                string modifiers = field.IsLiteral ? "const " : (field.IsStatic ? "static " : "") + (field.IsInitOnly ? "readonly " : "");
                string value = field.IsLiteral ? " = " + Literal(field.GetRawConstantValue(), field.FieldType) : "";
                return $"{(field.IsPublic ? "public" : "protected")} {modifiers}{Type(field.FieldType, nullability.Create(field))} {field.Name}{value};";

            case EventInfo @event:
                return Prefix(@event.AddMethod!, inInterface) + $"event {Type(@event.EventHandlerType!, nullability.Create(@event))} {@event.Name};";

            default:
                throw new NotSupportedException(member.GetType().Name);
        }
    }

    /// <summary>
    /// The heading of a member on its page, with the parameter types when <paramref name="overloaded"/>, such as
    /// <c>RunAsync(string[])</c>.
    /// </summary>
    public string Heading(MemberInfo member, bool overloaded)
    {
        switch (member)
        {
            case ConstructorInfo constructor:
                return $"{Name(constructor.DeclaringType!)}({ParameterTypes(constructor.GetParameters())})";
            case MethodInfo method when method.Name is "op_Implicit" or "op_Explicit":
                return $"{(method.Name == "op_Implicit" ? "implicit" : "explicit")} operator {Return(method)}({ParameterTypes(method.GetParameters())})";
            case MethodInfo method when Operators.TryGetValue(method.Name, out string? symbol):
                return $"operator {symbol}({ParameterTypes(method.GetParameters())})";
            case MethodInfo method:
                string generic = method.IsGenericMethod ? "<" + string.Join(", ", method.GetGenericArguments().Select(a => a.Name)) + ">" : "";
                return method.Name + generic + (overloaded ? $"({ParameterTypes(method.GetParameters())})" : "");
            case PropertyInfo property when property.GetIndexParameters() is { Length: > 0 } index:
                return $"this[{ParameterTypes(index)}]";
            default:
                return member.Name;
        }
    }

    public static bool IsRecord(Type type) =>
        type.IsValueType
            ? type.GetMethod("PrintMembers", BindingFlags.NonPublic | BindingFlags.Instance) is { } print && Has(print, typeof(CompilerGeneratedAttribute))
            : type.GetMethod("<Clone>$") is not null;

    public static bool IsVisible(MethodBase method) => method.IsPublic || method.IsFamily || method.IsFamilyOrAssembly;

    static bool Has(MemberInfo member, Type attribute) => member.CustomAttributes.Any(a => a.AttributeType == attribute);

    static bool Has(ParameterInfo parameter, Type attribute) => parameter.CustomAttributes.Any(a => a.AttributeType == attribute);

    static string Access(MethodBase method) => method.IsPublic ? "public" : "protected";

    static string Prefix(MethodInfo method, bool inInterface)
    {
        if (inInterface) return method.IsStatic ? "static " : "";

        bool isOverride = method.GetBaseDefinition().DeclaringType != method.DeclaringType;
        string modifiers =
            method.IsStatic ? "static " :
            method.IsAbstract ? "abstract " :
            isOverride ? (method.IsFinal ? "sealed override " : "override ") :
            method.IsVirtual && !method.IsFinal ? "virtual " : "";
        return Access(method) + " " + modifiers;
    }

    string Accessors(PropertyInfo property, MethodInfo visible)
    {
        var accessors = new List<string>();
        if (property.GetMethod is { } get && IsVisible(get)) accessors.Add(Accessibility(get, visible) + "get;");
        if (property.SetMethod is { } set && IsVisible(set))
        {
            bool init = set.ReturnParameter.GetRequiredCustomModifiers().Contains(typeof(IsExternalInit));
            accessors.Add(Accessibility(set, visible) + (init ? "init;" : "set;"));
        }

        return string.Join(" ", accessors);
    }

    static string Accessibility(MethodInfo accessor, MethodInfo property) =>
        accessor.IsPublic == property.IsPublic ? "" : Access(accessor) + " ";

    string Return(MethodInfo method) => Type(method.ReturnType, nullability.Create(method.ReturnParameter));

    string Parameters(ParameterInfo[] parameters, bool extension) =>
        string.Join(", ", parameters.Select((parameter, i) =>
        {
            string modifiers = (extension && i == 0 ? "this " : "") +
                               (Has(parameter, typeof(ParamArrayAttribute)) || Has(parameter, typeof(ParamCollectionAttribute)) ? "params " : "") +
                               RefKind(parameter);
            string value = parameter.HasDefaultValue ? " = " + Literal(parameter.RawDefaultValue, parameter.ParameterType) : "";
            return $"{modifiers}{Type(parameter.ParameterType, nullability.Create(parameter))} {parameter.Name}{value}";
        }));

    string ParameterTypes(ParameterInfo[] parameters) =>
        string.Join(", ", parameters.Select(parameter => RefKind(parameter) + Type(parameter.ParameterType, nullability.Create(parameter))));

    static string RefKind(ParameterInfo parameter) =>
        !parameter.ParameterType.IsByRef ? "" : parameter.IsOut ? "out " : parameter.IsIn ? "in " : "ref ";

    string Variance(Type parameter) =>
        (parameter.GenericParameterAttributes & GenericParameterAttributes.VarianceMask) switch
        {
            GenericParameterAttributes.Covariant => "out ",
            GenericParameterAttributes.Contravariant => "in ",
            _ => "",
        } + parameter.Name;

    string Constraints(Type[] parameters)
    {
        var clauses = new List<string>();
        foreach (Type parameter in parameters.Where(p => p.IsGenericParameter))
        {
            GenericParameterAttributes attributes = parameter.GenericParameterAttributes;
            var constraints = new List<string>();
            bool isStruct = attributes.HasFlag(GenericParameterAttributes.NotNullableValueTypeConstraint);
            if (isStruct) constraints.Add("struct");
            else if (attributes.HasFlag(GenericParameterAttributes.ReferenceTypeConstraint)) constraints.Add("class");
            constraints.AddRange(parameter.GetGenericParameterConstraints().Where(c => !(isStruct && c == typeof(ValueType))).Select(c => Type(c)));
            if (attributes.HasFlag(GenericParameterAttributes.DefaultConstructorConstraint) && !isStruct) constraints.Add("new()");
            if (constraints.Count > 0) clauses.Add($"where {parameter.Name} : {string.Join(", ", constraints)}");
        }

        return clauses.Count == 0 ? "" : "\n    " + string.Join("\n    ", clauses);
    }

    /// <summary>
    /// The interfaces that a type implements itself, without those of its base type and those that other interfaces of
    /// it extend.
    /// </summary>
    static IEnumerable<Type> DirectInterfaces(Type type)
    {
        Type[] all = type.GetInterfaces();
        Type[] inherited = type.BaseType?.GetInterfaces() ?? [];
        return all
            .Where(i => !inherited.Contains(i) && !all.Any(other => other != i && other.GetInterfaces().Contains(i)))
            .Where(i => !(IsRecord(type) && i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IEquatable<>)))
            .OrderBy(i => i.Name, StringComparer.Ordinal);
    }

    string Literal(object? value, Type type)
    {
        if (type.IsByRef) type = type.GetElementType()!;
        Type target = Nullable.GetUnderlyingType(type) ?? type;

        return value switch
        {
            null or DBNull or Missing => type.IsValueType && Nullable.GetUnderlyingType(type) is null ? "default" : "null",
            string s => "\"" + s.Replace("\\", @"\\").Replace("\"", "\\\"") + "\"",
            bool b => b ? "true" : "false",
            char c => $"'{c}'",
            _ when target.IsEnum => Enum.GetName(target, value) is { } name ? $"{Type(target)}.{name}" : $"({Type(target)}){value}",
            IFormattable number => number.ToString(null, CultureInfo.InvariantCulture),
            _ => value.ToString() ?? "null",
        };
    }
}
