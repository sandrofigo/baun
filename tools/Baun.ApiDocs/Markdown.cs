using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace Baun.ApiDocs;

/// <summary>
/// Turns the content of an XML doc comment, such as a <c>summary</c>, into Markdown. <paramref name="link"/> writes
/// a <c>cref</c> with an optional text as a link.
/// </summary>
sealed partial class Markdown(Func<string, string?, string> link)
{
    public string Render(XElement? element)
    {
        if (element is null) return "";

        var builder = new Builder();
        Render(element, builder);
        return builder.Build();
    }

    void Render(XElement element, Builder builder)
    {
        foreach (XNode node in element.Nodes())
        {
            if (node is XText text)
            {
                builder.Inline(Escape(text.Value));
                continue;
            }

            if (node is not XElement child) continue;

            switch (child.Name.LocalName)
            {
                case "c":
                    builder.Inline(Code(child.Value));
                    break;
                case "code":
                    builder.Block(CodeBlock(child));
                    break;
                case "para":
                    builder.Break();
                    Render(child, builder);
                    builder.Break();
                    break;
                case "list":
                    builder.Block(List(child));
                    break;
                case "paramref" or "typeparamref":
                    builder.Inline(Code(child.Attribute("name")?.Value ?? ""));
                    break;
                case "see":
                    builder.Inline(See(child));
                    break;
                case "seealso":
                    break;
                case "br":
                    builder.Break();
                    break;
                case "b" or "strong":
                    builder.Inline("**" + Render(child) + "**");
                    break;
                case "i" or "em":
                    builder.Inline("_" + Render(child) + "_");
                    break;
                default:
                    Render(child, builder);
                    break;
            }
        }
    }

    string See(XElement see)
    {
        string text = Regex.Replace(see.Value, @"\s+", " ").Trim();

        if (see.Attribute("langword")?.Value is { } langword) return Code(langword);
        if (see.Attribute("href")?.Value is { } href) return $"[{(text.Length > 0 ? Escape(text) : href)}]({href})";
        if (see.Attribute("cref")?.Value is { } cref) return link(cref, text.Length > 0 ? text : null);
        return Escape(text);
    }

    string List(XElement list)
    {
        bool numbered = list.Attribute("type")?.Value == "number";
        var items = new List<string>();

        foreach (XElement item in list.Elements("item"))
        {
            XElement? term = item.Element("term");
            XElement? description = item.Element("description");
            string text = term is not null || description is not null
                ? string.Join(": ", new[] { Render(term), Render(description) }.Where(s => s.Length > 0))
                : Render(item);
            items.Add((numbered ? $"{items.Count + 1}. " : "- ") + text.Replace("\n\n", " "));
        }

        return string.Join("\n", items);
    }

    static string CodeBlock(XElement code)
    {
        List<string> lines = code.Value.Replace("\r", "").Split('\n').ToList();
        while (lines.Count > 0 && string.IsNullOrWhiteSpace(lines[0])) lines.RemoveAt(0);
        while (lines.Count > 0 && string.IsNullOrWhiteSpace(lines[^1])) lines.RemoveAt(lines.Count - 1);

        int indent = lines.Where(l => l.Trim().Length > 0).Select(l => l.Length - l.TrimStart().Length).DefaultIfEmpty(0).Min();
        string body = string.Join("\n", lines.Select(l => l.Length >= indent ? l[indent..].TrimEnd() : l.Trim()));
        string language = code.Attribute("language")?.Value ?? code.Attribute("lang")?.Value ?? "csharp";
        return $"```{language}\n{body}\n```";
    }

    public static string Code(string code)
    {
        code = Regex.Replace(code, @"\s+", " ").Trim();
        return code.Contains('`') ? $"`` {code} ``" : $"`{code}`";
    }

    /// <summary>
    /// Escapes the characters that Markdown would read as formatting or HTML.
    /// </summary>
    public static string Escape(string text) => EscapedCharacters().Replace(text, @"\$0");

    /// <summary>
    /// The first sentence of Markdown as plain text, for the description of a page.
    /// </summary>
    public static string FirstSentence(string markdown)
    {
        string paragraph = markdown.Split("\n\n")[0];
        string plain = Unescape().Replace(MarkdownLink().Replace(paragraph, "$1").Replace("`", ""), "$1");
        Match sentence = Sentence().Match(plain);
        return sentence.Success ? sentence.Groups[1].Value : plain;
    }

    [GeneratedRegex(@"[\\`*\[\]<]")]
    private static partial Regex EscapedCharacters();

    [GeneratedRegex(@"\\(.)")]
    private static partial Regex Unescape();

    [GeneratedRegex(@"\[(.+?)\]\([^)]*\)")]
    private static partial Regex MarkdownLink();

    [GeneratedRegex(@"^(.*?[.!?])(?=\s|$)")]
    private static partial Regex Sentence();

    /// <summary>
    /// Collects Markdown in blocks, such as paragraphs and code blocks, and joins the text of a paragraph into one line.
    /// </summary>
    sealed class Builder
    {
        readonly List<string> blocks = [];
        readonly StringBuilder inline = new();

        public void Inline(string text) => inline.Append(text);

        public void Break()
        {
            string text = Regex.Replace(inline.ToString(), @"\s+", " ").Trim();
            if (text.Length > 0) blocks.Add(text);
            inline.Clear();
        }

        public void Block(string block)
        {
            Break();
            blocks.Add(block);
        }

        public string Build()
        {
            Break();
            return string.Join("\n\n", blocks);
        }
    }
}
