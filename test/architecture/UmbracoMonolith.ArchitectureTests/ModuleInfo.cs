using System.Reflection;

namespace UmbracoMonolith.ArchitectureTests;

public class ModuleInfo
{
    public string Name { get; }
    public Assembly ImplAssembly { get; }
    public Assembly? PublicApiAssembly { get; }

    private ModuleInfo(string name, Assembly implAssembly, Assembly? publicApiAssembly)
    {
        Name = name;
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

        return new ModuleInfo(name, implAssembly, publicApiAssembly);
    }
}
