using System.ComponentModel;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace Baun.ApiDocs;

/// <summary>
/// Writes a page for every public type of an assembly, an overview page and the sidebar entries of the pages.
/// </summary>
sealed partial class Generator
{
    const BindingFlags Declared = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

    readonly Dictionary<string, XElement> xml;
    readonly CSharp csharp = new();
    readonly List<Page> pages;
    readonly Dictionary<string, Target> targets = new(StringComparer.Ordinal);

    public Generator(Assembly assembly, XDocument documentation)
    {
        xml = documentation.Descendants("member")
            .GroupBy(member => member.Attribute("name")!.Value)
            .ToDictionary(group => group.Key, group => group.First(), StringComparer.Ordinal);

        pages = assembly.GetExportedTypes()
            .Where(type => !IsHidden(type))
            .Select(type => new Page(type))
            .OrderBy(page => page.Namespace, StringComparer.Ordinal)
            .ThenBy(page => page.Title, StringComparer.OrdinalIgnoreCase)
            .ToList();

        foreach (Page page in pages) targets[DocIds.Of(page.Type)] = new Target(page, null, page.Title, page.Title);
        foreach (Page page in pages) AddSections(page);
    }

    public int Count => pages.Count;

    public void Write(string apiDirectory, string sidebarFile)
    {
        if (Directory.Exists(apiDirectory)) Directory.Delete(apiDirectory, recursive: true);

        foreach (Page page in pages) WriteFile(Path.Combine(apiDirectory, page.Folder, page.Slug + ".md"), RenderPage(page));
        WriteFile(Path.Combine(apiDirectory, "index.md"), RenderIndex());

        var sidebar = new List<object> { new { label = "Overview", slug = "api" } };
        sidebar.AddRange(pages.GroupBy(page => page.Namespace).Select(group => new
        {
            label = group.Key,
            collapsed = true,
            items = group.Select(page => $"api/{page.Folder}/{page.Slug}").ToList(),
        }));
        WriteFile(sidebarFile, JsonSerializer.Serialize(sidebar, new JsonSerializerOptions { WriteIndented = true, IndentCharacter = '\t', IndentSize = 1, NewLine = "\n" }));
    }

    void AddSections(Page page)
    {
        Type type = page.Type;
        if (CSharp.IsDelegate(type)) return;

        if (type.IsEnum)
        {
            List<Member> values = type.GetFields(BindingFlags.Public | BindingFlags.Static)
                .OrderBy(field => field.MetadataToken)
                .Select(field => new Member(field, field.Name, null, Documentation(field).Doc))
                .ToList();
            foreach (Member value in values) targets[DocIds.Of(value.Info)] = new Target(page, null, $"{page.Title}.{value.Heading}", value.Heading);
            page.Slugger.Slug("Values");
            page.Sections.Add(new Section("Values", values));
            return;
        }

        bool inheritable = !type.IsSealed && !type.IsValueType;
        bool Visible(MethodBase? method) => method is not null && (method.IsPublic || inheritable && (method.IsFamily || method.IsFamilyOrAssembly));
        bool Show(MethodBase? method) => Visible(method) && !IsHidden(method!);

        AddSection(page, "Constructors", type.GetConstructors(Declared).Where(c => !c.IsStatic && Show(c)));
        AddSection(page, "Properties", type.GetProperties(Declared).Where(p => (Visible(p.GetMethod) || Visible(p.SetMethod)) && !IsHidden(p)));
        AddSection(page, "Methods", type.GetMethods(Declared).Where(m => Show(m) && !m.IsSpecialName));
        AddSection(page, "Operators", type.GetMethods(Declared).Where(m => Show(m) && m.IsSpecialName && m.Name.StartsWith("op_", StringComparison.Ordinal)));
        AddSection(page, "Fields", type.GetFields(Declared).Where(f => (f.IsPublic || inheritable && (f.IsFamily || f.IsFamilyOrAssembly)) && !f.IsSpecialName && !IsHidden(f)));
        AddSection(page, "Events", type.GetEvents(Declared).Where(e => Visible(e.AddMethod) && !IsHidden(e)));
    }

    void AddSection(Page page, string title, IEnumerable<MemberInfo> candidates)
    {
        var members = candidates
            .Select(member => (Info: member, Documentation: Documentation(member)))
            .Where(member => !member.Documentation.Skip)
            .OrderBy(member => member.Info.Name, StringComparer.Ordinal)
            .ThenBy(member => csharp.Declaration(member.Info), StringComparer.Ordinal)
            .ToList();
        if (members.Count == 0) return;

        page.Slugger.Slug(title);
        var overloaded = members.GroupBy(member => member.Info.Name).Where(group => group.Count() > 1).Select(group => group.Key).ToHashSet();
        var section = new Section(title, []);

        foreach ((MemberInfo info, (XElement? doc, _)) in members)
        {
            string heading = csharp.Heading(info, overloaded.Contains(info.Name));
            string anchor = page.Slugger.Slug(heading);
            string name = info switch
            {
                ConstructorInfo => page.Title,
                MethodInfo { IsSpecialName: true } => heading,
                _ => info.Name,
            };
            targets[DocIds.Of(info)] = new Target(page, anchor, info is ConstructorInfo ? name : $"{page.Title}.{name}", name);
            section.Members.Add(new Member(info, heading, anchor, doc));
        }

        page.Sections.Add(section);
    }

    string RenderPage(Page page)
    {
        Type type = page.Type;
        var markdown = new Markdown((cref, text) => Link(cref, text, page));
        XElement? doc = Documentation(type).Doc;
        var builder = new StringBuilder();

        builder.Append("---\n");
        builder.Append($"title: {Yaml(page.Title)}\n");
        string description = Markdown.FirstSentence(markdown.Render(doc?.Element("summary")));
        if (description.Length > 0) builder.Append($"description: {Yaml(description)}\n");
        builder.Append("editUrl: false\n");
        builder.Append("---\n\n");

        var facts = new List<string> { $"Namespace: `{type.Namespace}`" };
        if (type.BaseType is { } baseType && targets.TryGetValue(DocIds.Of(baseType.IsGenericType ? baseType.GetGenericTypeDefinition() : baseType), out Target? baseTarget))
            facts.Add($"Inherits from [{Markdown.Code(csharp.Type(baseType))}]({Href(baseTarget, page)})");
        builder.Append(string.Join(" · ", facts)).Append("\n\n");

        builder.Append("```csharp\n").Append(csharp.Declaration(type)).Append("\n```\n\n");
        AppendDocumentation(builder, markdown, doc, CSharp.IsDelegate(type));

        foreach (Section section in page.Sections)
        {
            builder.Append($"## {section.Title}\n\n");

            if (section.Anchorless)
            {
                foreach (Member value in section.Members)
                {
                    string summary = markdown.Render(value.Doc?.Element("summary")).Replace("\n\n", " ");
                    builder.Append($"- {Markdown.Code(value.Heading)}{(summary.Length > 0 ? ": " + summary : "")}\n");
                }

                builder.Append('\n');
                continue;
            }

            foreach (Member member in section.Members)
            {
                builder.Append($"### {Markdown.Escape(member.Heading)}\n\n");
                builder.Append("```csharp\n").Append(csharp.Declaration(member.Info)).Append("\n```\n\n");
                AppendDocumentation(builder, markdown, member.Doc, parameters: true);
            }
        }

        return builder.ToString().TrimEnd() + "\n";
    }

    static void AppendDocumentation(StringBuilder builder, Markdown markdown, XElement? doc, bool parameters)
    {
        if (doc is null) return;

        foreach (string tag in new[] { "summary", "value", "remarks", "example" })
            Paragraph(builder, markdown.Render(doc.Element(tag)));

        List(builder, "Type parameters:", doc.Elements("typeparam").Select(p => $"{Markdown.Code(p.Attribute("name")?.Value ?? "")}: {markdown.Render(p)}"));
        if (parameters) List(builder, "Parameters:", doc.Elements("param").Select(p => $"{Markdown.Code(p.Attribute("name")?.Value ?? "")}: {markdown.Render(p)}"));

        string returns = markdown.Render(doc.Element("returns"));
        if (returns.Length > 0) Paragraph(builder, "Returns: " + returns);

        List(builder, "Exceptions:", doc.Elements("exception").Select(e =>
            $"{markdown.Render(new XElement("exception", new XElement("see", e.Attribute("cref"))))}: {markdown.Render(e)}"));
    }

    static void Paragraph(StringBuilder builder, string text)
    {
        if (text.Length > 0) builder.Append(text).Append("\n\n");
    }

    static void List(StringBuilder builder, string title, IEnumerable<string> items)
    {
        List<string> list = items.Select(item => "- " + item.TrimEnd(' ', ':').Replace("\n\n", " ")).ToList();
        if (list.Count > 0) builder.Append(title).Append("\n\n").Append(string.Join("\n", list)).Append("\n\n");
    }

    string RenderIndex()
    {
        var builder = new StringBuilder();
        builder.Append("---\n");
        builder.Append("title: API Reference\n");
        builder.Append("description: Every public type of the Baun package with its members, generated from the XML documentation of the code.\n");
        builder.Append("editUrl: false\n");
        builder.Append("---\n\n");
        builder.Append("The public types of the [Baun](https://www.nuget.org/packages/Baun) package by namespace. The [guides](../guides/concept/) show how they fit together in a build.\n");

        foreach (IGrouping<string, Page> group in pages.GroupBy(page => page.Namespace))
        {
            builder.Append($"\n## {group.Key}\n\n");
            foreach (Page page in group)
            {
                var markdown = new Markdown((cref, text) => Link(cref, text, page));
                string description = Markdown.FirstSentence(markdown.Render(Documentation(page.Type).Doc?.Element("summary")));
                builder.Append($"- [{Markdown.Code(page.Title)}]({page.Folder}/{page.Slug}/){(description.Length > 0 ? ": " + Markdown.Escape(description) : "")}\n");
            }
        }

        return builder.ToString();
    }

    /// <summary>
    /// A <c>cref</c> as a link to its page when it's part of the public API, otherwise as its name.
    /// </summary>
    string Link(string cref, string? text, Page page)
    {
        if (!targets.TryGetValue(cref, out Target? target) && targets.TryGetValue("T:" + TypeOfMember(cref), out Target? type))
            target = type with { Anchor = null };

        if (target is null)
        {
            string name = text ?? DisplayName(cref);
            return text is null ? Markdown.Code(name) : Markdown.Escape(name);
        }

        string display = text is not null ? Markdown.Escape(text) : Markdown.Code(target.Page == page ? target.ShortText : target.Text);
        if (target.Page == page && target.Anchor is null) return display;
        return $"[{display}]({Href(target, page)})";
    }

    static string Href(Target target, Page from) =>
        (target.Page == from ? "" : $"../../{target.Page.Folder}/{target.Page.Slug}/") + (target.Anchor is null ? "" : "#" + target.Anchor);

    static string TypeOfMember(string cref)
    {
        string id = cref[(cref.IndexOf(':') + 1)..];
        int parenthesis = id.IndexOf('(');
        if (parenthesis >= 0) id = id[..parenthesis];
        int dot = id.LastIndexOf('.');
        return dot < 0 ? id : id[..dot];
    }

    /// <summary>
    /// The name of a type or member outside the public API of the assembly, such as <c>string</c> for
    /// <c>T:System.String</c> or <c>File.Exists</c> for <c>M:System.IO.File.Exists(System.String)</c>.
    /// </summary>
    static string DisplayName(string cref)
    {
        bool isType = !(cref.Length > 1 && cref[1] == ':') || cref[0] is 'T' or '!';
        string id = cref[(cref.IndexOf(':') + 1)..];
        int end = id.IndexOfAny(['(', '~']);
        if (end >= 0) id = id[..end];

        if (isType && CSharp.Keyword(id) is { } keyword) return keyword;

        string[] parts = Arity().Replace(id, "").Split('.');
        if (isType || parts.Length < 2) return parts[^1];
        return parts[^1] is "#ctor" ? parts[^2] : $"{parts[^2]}.{parts[^1]}";
    }

    (XElement? Doc, bool Skip) Documentation(MemberInfo member)
    {
        if (!xml.TryGetValue(DocIds.Of(member), out XElement? own))
        {
            // A positional record documents its properties with the parameters of the type.
            if (member is PropertyInfo property && xml.TryGetValue(DocIds.Of(property.DeclaringType!), out XElement? typeDoc) &&
                typeDoc.Elements("param").FirstOrDefault(p => p.Attribute("name")?.Value == property.Name) is { } parameter)
                return (new XElement("member", new XElement("summary", parameter.Nodes())), false);

            return (null, member is MethodInfo method && method.GetBaseDefinition().DeclaringType == typeof(object));
        }

        XElement? resolved = Resolve(own, member, 0);
        return (resolved, resolved is null);
    }

    /// <summary>
    /// Replaces <c>inheritdoc</c> with the documentation it refers to, or <see langword="null"/> when it inherits
    /// from outside the assembly, such as <c>object.ToString</c>.
    /// </summary>
    XElement? Resolve(XElement own, MemberInfo? member, int depth)
    {
        XElement? inheritdoc = own.Element("inheritdoc");
        if (inheritdoc is null) return own;

        XElement? inherited = null;
        if (depth < 8)
        {
            if (inheritdoc.Attribute("cref")?.Value is { } cref)
            {
                if (xml.TryGetValue(cref, out XElement? target)) inherited = Resolve(target, null, depth + 1);
            }
            else if (member is not null)
            {
                string? id = BaseIds(member).FirstOrDefault(xml.ContainsKey);
                if (id is not null) inherited = Resolve(xml[id], null, depth + 1);
            }
        }

        var result = new XElement("member", own.Elements().Where(e => e.Name != "inheritdoc"));
        foreach (XElement element in inherited?.Elements() ?? [])
        {
            if (!result.Elements().Any(e => e.Name == element.Name && e.Attribute("name")?.Value == element.Attribute("name")?.Value))
                result.Add(element);
        }

        return result.HasElements ? result : null;
    }

    /// <summary>
    /// The IDs of the members that a member overrides or implements.
    /// </summary>
    static IEnumerable<string> BaseIds(MemberInfo member)
    {
        MethodInfo? method = member switch
        {
            MethodInfo m => m,
            PropertyInfo p => p.GetMethod ?? p.SetMethod,
            _ => null,
        };
        if (method?.DeclaringType is not { } type) yield break;

        var bases = new List<MethodInfo>();
        MethodInfo baseDefinition = method.GetBaseDefinition();
        if (baseDefinition.DeclaringType != type) bases.Add(baseDefinition);

        if (!type.IsInterface)
        {
            foreach (Type @interface in type.GetInterfaces())
            {
                InterfaceMapping map;
                try { map = type.GetInterfaceMap(@interface); }
                catch (ArgumentException) { continue; }

                int index = Array.IndexOf(map.TargetMethods, method);
                if (index >= 0) bases.Add(map.InterfaceMethods[index]);
            }
        }

        foreach (MethodInfo @base in bases)
        {
            if (@base.Module.ResolveMethod(@base.MetadataToken) is not MethodInfo definition) continue;

            if (member is PropertyInfo property)
            {
                if (definition.DeclaringType!.GetProperty(property.Name, Declared) is { } baseProperty) yield return DocIds.Of(baseProperty);
            }
            else
            {
                yield return DocIds.Of(definition);
            }
        }
    }

    static bool IsHidden(MemberInfo member) =>
        member.IsDefined(typeof(CompilerGeneratedAttribute), false) ||
        member.GetCustomAttribute<EditorBrowsableAttribute>()?.State == EditorBrowsableState.Never;

    static string Yaml(string text) => "\"" + text.Replace("\\", @"\\").Replace("\"", "\\\"") + "\"";

    static void WriteFile(string path, string content)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, content.Replace("\r\n", "\n"), new UTF8Encoding(false));
    }

    [GeneratedRegex(@"`+\d+")]
    private static partial Regex Arity();

    sealed class Page(Type type)
    {
        public Type Type { get; } = type;
        public string Namespace { get; } = type.Namespace ?? "";
        public string Folder { get; } = (type.Namespace ?? "global").ToLowerInvariant().Replace('.', '-');

        public string Slug { get; } = (type.IsNested ? CSharp.Name(type.DeclaringType!) + "-" : "").ToLowerInvariant() + CSharp.Name(type).ToLowerInvariant() +
                                      (type.IsGenericTypeDefinition ? "-" + type.GetGenericArguments().Length : "");

        public string Title { get; } = CSharp.Title(type);
        public List<Section> Sections { get; } = [];
        public Slugger Slugger { get; } = new();
    }

    sealed record Section(string Title, List<Member> Members)
    {
        public bool Anchorless => Title == "Values";
    }

    sealed record Member(MemberInfo Info, string Heading, string? Anchor, XElement? Doc);

    sealed record Target(Page Page, string? Anchor, string Text, string ShortText);

    /// <summary>
    /// Gives headings the same IDs as the docs site does with github-slugger, so links to members find them.
    /// </summary>
    sealed partial class Slugger
    {
        readonly Dictionary<string, int> occurrences = new(StringComparer.Ordinal);

        public string Slug(string heading)
        {
            string slug = Removed().Replace(heading.ToLowerInvariant(), "").Replace(' ', '-');
            string result = slug;
            while (occurrences.ContainsKey(result))
            {
                occurrences[slug]++;
                result = $"{slug}-{occurrences[slug]}";
            }

            occurrences[result] = 0;
            return result;
        }

        [GeneratedRegex(@"[^\p{L}\p{M}\p{N}\p{Pc} -]")]
        private static partial Regex Removed();
    }
}
