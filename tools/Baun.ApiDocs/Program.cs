using System.Reflection;
using System.Xml.Linq;
using Baun;
using Baun.ApiDocs;

if (args.Length != 1)
{
    Console.Error.WriteLine("Usage: Baun.ApiDocs <docs directory>");
    return 1;
}

string docsDirectory = Path.GetFullPath(args[0]);
Assembly assembly = typeof(AbsolutePath).Assembly;
XDocument documentation = XDocument.Load(Path.ChangeExtension(assembly.Location, ".xml"), LoadOptions.PreserveWhitespace);

var generator = new Generator(assembly, documentation);
string apiDirectory = Path.Combine(docsDirectory, "src", "content", "docs", "api");
generator.Write(apiDirectory, Path.Combine(docsDirectory, "src", "api-sidebar.json"));

Console.WriteLine($"Wrote {generator.Count} API pages to {apiDirectory}");
return 0;
