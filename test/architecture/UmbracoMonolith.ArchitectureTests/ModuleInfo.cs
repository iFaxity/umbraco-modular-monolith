using System.Reflection;

namespace UmbracoMonolith.ArchitectureTests;

public class ModuleInfo
{
    public string NamespacePrefix { get; }
    public string Name { get; }
    public Assembly ImplAssembly { get; }
    public Assembly? PublicApiAssembly { get; }

    private ModuleInfo(
        string name,
        string namespacePrefix,
        Assembly implAssembly,
        Assembly? publicApiAssembly
    )
    {
        Name = name;
        NamespacePrefix = namespacePrefix;
        ImplAssembly = implAssembly;
        PublicApiAssembly = publicApiAssembly;
    }

    public static IReadOnlyList<ModuleInfo> Discover()
    {
        var modulesDir = Path.Combine(
            AppContext.BaseDirectory,
            "..",
            "..",
            "..",
            "..",
            "..",
            "..",
            "..",
            "src",
            "modules"
        );

        var dir = new DirectoryInfo(modulesDir);
        if (!dir.Exists)
            return [];

        var loaded = AppDomain
            .CurrentDomain.GetAssemblies()
            .ToDictionary(a => a.GetName().Name ?? "");

        return dir.EnumerateDirectories()
            .Select(d => TryLoad(d.Name, loaded))
            .Where(m => m is not null)
            .Cast<ModuleInfo>()
            .ToList();
    }

    private static ModuleInfo? TryLoad(string name, Dictionary<string, Assembly> loaded)
    {
        loaded.TryGetValue(name, out var implAssembly);
        loaded.TryGetValue($"{name}.PublicAPI", out var publicApiAssembly);

        if (implAssembly is null)
            return null;

        var namespacePrefix = name switch
        {
            "Content" => "UmbracoMonolith.Modules.Content",
            _ => $"UmbracoMonolith.Modules.{name}",
        };

        return new ModuleInfo(name, namespacePrefix, implAssembly, publicApiAssembly);
    }
}
