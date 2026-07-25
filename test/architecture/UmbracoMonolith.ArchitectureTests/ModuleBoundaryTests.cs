using System.Reflection;
using NetArchTest.Rules;

namespace UmbracoMonolith.ArchitectureTests;

public class ModuleBoundaryTests
{
    private static readonly Assembly WebAssembly = typeof(Program).Assembly;

    private static readonly IReadOnlyList<ModuleInfo> Modules = ModuleInfo.Discover();

    [Fact]
    public void ModuleImpl_Should_Not_Depend_On_Other_Module_Impl()
    {
        foreach (var module in Modules)
        {
            var otherImplNamespaces = Modules
                .Where(m => m.Name != module.Name)
                .Select(m => m.NamespacePrefix + ".")
                .ToArray();

            var result = Types
                .InAssemblies([module.ImplAssembly])
                .That()
                .ResideInNamespace(module.NamespacePrefix)
                .Should()
                .NotHaveDependencyOnAny(otherImplNamespaces)
                .GetResult();

            result
                .IsSuccessful.Should()
                .BeTrue($"{module.Name} impl depends on another module's impl");
        }
    }

    [Fact]
    public void ModuleImpl_May_Depend_On_Other_Module_PublicAPI()
    {
        foreach (var module in Modules)
        {
            var otherPublicApiNamespaces = Modules
                .Where(m => m.Name != module.Name)
                .Select(m => $"{m.NamespacePrefix}.PublicAPI")
                .ToArray();

            var result = Types
                .InAssemblies([module.ImplAssembly])
                .That()
                .ResideInNamespace(module.NamespacePrefix)
                .Should()
                .NotHaveDependencyOnAny(otherPublicApiNamespaces)
                .GetResult();

            result
                .IsSuccessful.Should()
                .BeTrue($"{module.Name} impl depends on another module's PublicAPI");
        }
    }

    [Fact]
    public void WebHost_May_Reference_Module_Impl()
    {
        var result = Types
            .InAssemblies([WebAssembly])
            .That()
            .ResideInNamespace("UmbracoMonolith.Web")
            .Should()
            .NotHaveDependencyOnAny(Modules.Select(m => m.Name).ToArray())
            .GetResult();

        result.IsSuccessful.Should().BeTrue("Web host does not reference a module impl");
    }

    [Fact]
    public void ModuleImpl_Should_Not_Reference_WebHost()
    {
        foreach (var module in Modules)
        {
            var result = Types
                .InAssemblies([module.ImplAssembly])
                .That()
                .ResideInNamespace(module.NamespacePrefix)
                .Should()
                .NotHaveDependencyOn("UmbracoMonolith.Web")
                .GetResult();

            result.IsSuccessful.Should().BeTrue($"{module.Name} impl references the Web host");
        }
    }

    [Fact]
    public void ModuleImpl_Should_Reference_Its_Own_PublicAPI()
    {
        foreach (var module in Modules)
        {
            var result = Types
                .InAssemblies([module.ImplAssembly])
                .That()
                .ResideInNamespace(module.NamespacePrefix)
                .Should()
                .HaveDependencyOn($"{module.NamespacePrefix}.PublicAPI")
                .GetResult();

            result
                .IsSuccessful.Should()
                .BeTrue($"{module.Name} impl does not reference its own PublicAPI");
        }
    }
}
