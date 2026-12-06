using System.Reflection;

namespace Baun.ApiDocs;

/// <summary>
/// The IDs that the compiler gives types and members in the XML documentation file, such as
/// <c>M:Baun.AbsolutePath.WriteAllText(System.String)</c>.
/// </summary>
static class DocIds
{
    public static string Of(MemberInfo member) => member switch
    {
        Type type => "T:" + TypeName(type),
        ConstructorInfo constructor => "M:" + TypeName(constructor.DeclaringType!) + (constructor.IsStatic ? ".#cctor" : ".#ctor") + Parameters(constructor.GetParameters()),
        MethodInfo method => "M:" + TypeName(method.DeclaringType!) + "." + method.Name.Replace('.', '#') +
                             (method.IsGenericMethod ? "``" + method.GetGenericArguments().Length : "") +
                             Parameters(method.GetParameters()) +
                             (method.Name is "op_Implicit" or "op_Explicit" ? "~" + Parameter(method.ReturnType) : ""),
        PropertyInfo property => "P:" + TypeName(property.DeclaringType!) + "." + property.Name.Replace('.', '#') + Parameters(property.GetIndexParameters()),
        FieldInfo field => "F:" + TypeName(field.DeclaringType!) + "." + field.Name,
        EventInfo @event => "E:" + TypeName(@event.DeclaringType!) + "." + @event.Name,
        _ => throw new NotSupportedException(member.GetType().Name),
    };

    public static string TypeName(Type type) =>
        type.IsNested ? TypeName(type.DeclaringType!) + "." + type.Name : type.Namespace is null ? type.Name : type.Namespace + "." + type.Name;

    static string Parameters(ParameterInfo[] parameters) =>
        parameters.Length == 0 ? "" : "(" + string.Join(",", parameters.Select(parameter => Parameter(parameter.ParameterType))) + ")";

    static string Parameter(Type type)
    {
        if (type.IsByRef) return Parameter(type.GetElementType()!) + "@";
        if (type.IsPointer) return Parameter(type.GetElementType()!) + "*";
        if (type.IsArray)
        {
            int rank = type.GetArrayRank();
            return Parameter(type.GetElementType()!) + (rank == 1 ? "[]" : "[" + string.Join(",", Enumerable.Repeat("0:", rank)) + "]");
        }
        if (type.IsGenericParameter) return (type.DeclaringMethod is null ? "`" : "``") + type.GenericParameterPosition;
        if (type.IsGenericType)
        {
            string name = TypeName(type.GetGenericTypeDefinition());
            return name[..name.LastIndexOf('`')] + "{" + string.Join(",", type.GetGenericArguments().Select(Parameter)) + "}";
        }

        return TypeName(type);
    }
}
