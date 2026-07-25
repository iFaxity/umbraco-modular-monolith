using System.Reflection;
using NetArchTest.Rules;

namespace UmbracoMonolith.ArchitectureTests;

public class LayerBoundaryTests
{
    private static readonly Assembly SharedKernelAssembly =
        typeof(UmbracoMonolith.Monads.IResult).Assembly;

    private static readonly IReadOnlyList<ModuleInfo> Modules = ModuleInfo.Discover();

    public static IEnumerable<object[]> ModuleAssemblies()
    {
        yield return [SharedKernelAssembly, "UmbracoMonolith.SharedKernel"];
        foreach (var module in Modules)
            yield return [module.ImplAssembly, module.NamespacePrefix];
    }

    [Theory]
    [MemberData(nameof(ModuleAssemblies))]
    public void Domain_Should_Not_Depend_On_Application_Infrastructure_Or_Presentation(
        Assembly assembly,
        string modulePrefix
    )
    {
        var result = Types
            .InAssemblies([assembly])
            .That()
            .ResideInNamespace($"{modulePrefix}.Domain")
            .Should()
            .NotHaveDependencyOnAny(
                $"{modulePrefix}.Application",
                $"{modulePrefix}.Infrastructure",
                $"{modulePrefix}.Presentation"
            )
            .GetResult();

        result.IsSuccessful.Should().BeTrue($"{modulePrefix}.Domain depends on higher layers");
    }

    [Theory]
    [MemberData(nameof(ModuleAssemblies))]
    public void Application_Should_Not_Depend_On_Infrastructure_Or_Presentation(
        Assembly assembly,
        string modulePrefix
    )
    {
        var result = Types
            .InAssemblies([assembly])
            .That()
            .ResideInNamespace($"{modulePrefix}.Application")
            .Should()
            .NotHaveDependencyOnAny(
                $"{modulePrefix}.Infrastructure",
                $"{modulePrefix}.Presentation"
            )
            .GetResult();

        result
            .IsSuccessful.Should()
            .BeTrue($"{modulePrefix}.Application depends on Infrastructure or Presentation");
    }

    [Theory]
    [MemberData(nameof(ModuleAssemblies))]
    public void Infrastructure_Should_Not_Depend_On_Presentation(
        Assembly assembly,
        string modulePrefix
    )
    {
        var result = Types
            .InAssemblies([assembly])
            .That()
            .ResideInNamespace($"{modulePrefix}.Infrastructure")
            .Should()
            .NotHaveDependencyOn($"{modulePrefix}.Presentation")
            .GetResult();

        result
            .IsSuccessful.Should()
            .BeTrue($"{modulePrefix}.Infrastructure depends on Presentation");
    }
}
