using System.Text;
using System.Text.RegularExpressions;

var input = Get("--input");
var name = Get("--name");
var output = Get("--output");
var force = args.Contains("--force");

if (input is null || name is null || output is null ||
    !Regex.IsMatch(name, @"^[A-Za-z_]\w*$"))
{
    Console.WriteLine("Usage: --input <interface.cs> --name <Entity> --output <folder> [--force]");
    return 2;
}

if (!File.Exists(input))
{
    Console.Error.WriteLine($"Input file not found: {input}");
    return 3;
}

var source = await File.ReadAllTextAsync(input);

var propertyRegex = new Regex(
    @"(?:public\s+)?(?<type>[\w?<>]+)\s+(?<name>\w+)\s*\{\s*get\s*;\s*set\s*;\s*\}",
    RegexOptions.Multiline);

var properties = propertyRegex.Matches(source)
    .Select(m => (
        Name: m.Groups["name"].Value,
        Type: m.Groups["type"].Value.TrimEnd('?'),
        Nullable: m.Groups["type"].Value.EndsWith('?')))
    .ToList();

if (properties.Count == 0)
{
    Console.Error.WriteLine("No simple public auto-properties found.");
    return 4;
}

var files = new Dictionary<string, string>
{
    [$"{name}.Schema.sql"] = BuildSql(name, properties),
    [$"{name}Page.xaml"] = BuildXaml(name, properties),
    [$"{name}Page.xaml.cs"] = BuildCodeBehind(name)
};

var outputPath = Path.GetFullPath(output);
Directory.CreateDirectory(outputPath);

foreach (var file in files.Keys)
{
    var path = Path.Combine(outputPath, file);

    if (File.Exists(path) && !force)
    {
        Console.Error.WriteLine(
            $"Refusing to overwrite {path}. Use --force.");
        return 5;
    }
}

foreach (var file in files)
{
    var path = Path.Combine(outputPath, file.Key);

    await File.WriteAllTextAsync(
        path,
        file.Value,
        new UTF8Encoding(false));

    Console.WriteLine($"Generated: {path}");
}

return 0;

string? Get(string key)
{
    var index = Array.IndexOf(args, key);

    return index >= 0 && index + 1 < args.Length
        ? args[index + 1]
        : null;
}

static string BuildSql(
    string table,
    List<(string Name, string Type, bool Nullable)> props)
{
    var columns = props.Select(p =>
    {
        var sqlType = p.Type switch
        {
            "int" or "long" or "bool" => "INTEGER",
            "float" or "double" or "decimal" => "REAL",
            "byte[]" => "BLOB",
            _ => "TEXT"
        };

        var isId = p.Name.Equals(
            "Id",
            StringComparison.OrdinalIgnoreCase);

        var key = isId ? " PRIMARY KEY" : "";
        var auto = isId && p.Type == "int"
            ? " AUTOINCREMENT"
            : "";

        var notNull = p.Nullable || isId
            ? ""
            : " NOT NULL";

        return $"    \"{p.Name}\" {sqlType}{key}{auto}{notNull}";
    });

    return $"CREATE TABLE IF NOT EXISTS \"{table}\" " +
           $"(\n{string.Join(",\n", columns)}\n);\n";
}

static string BuildXaml(
    string name,
    List<(string Name, string Type, bool Nullable)> props)
{
    var controls = props
        .Where(p => !p.Name.Equals(
            "Id",
            StringComparison.OrdinalIgnoreCase))
        .Select(p => p.Type switch
        {
            "bool" =>
                $"        <Switch IsToggled=\"{{Binding {p.Name}}}\" />",

            "DateTime" =>
                $"        <DatePicker Date=\"{{Binding {p.Name}}}\" />",

            _ =>
                $"        <Entry Placeholder=\"{p.Name}\" Text=\"{{Binding {p.Name}}}\" />"
        });

    var lines = new List<string>
    {
        "<ContentPage xmlns=\"http://schemas.microsoft.com/dotnet/2021/maui\"",
        "             xmlns:x=\"http://schemas.microsoft.com/winfx/2009/xaml\"",
        $"             x:Class=\"GeneratedViews.{name}Page\"",
        $"             Title=\"{name}\">",
        "    <ScrollView>",
        "        <VerticalStackLayout Padding=\"20\" Spacing=\"12\">"
    };

    lines.AddRange(controls);

    lines.AddRange(new[]
    {
        "            <Button Text=\"Save\" Command=\"{Binding SaveCommand}\" />",
        "        </VerticalStackLayout>",
        "    </ScrollView>",
        "</ContentPage>"
    });

    return string.Join(Environment.NewLine, lines) +
           Environment.NewLine;
}

static string BuildCodeBehind(string name)
{
    var lines = new[]
    {
        "namespace GeneratedViews;",
        "",
        $"public partial class {name}Page : ContentPage",
        "{",
        $"    public {name}Page()",
        "    {",
        "        InitializeComponent();",
        "    }",
        "}"
    };

    return string.Join(Environment.NewLine, lines) +
           Environment.NewLine;
}
