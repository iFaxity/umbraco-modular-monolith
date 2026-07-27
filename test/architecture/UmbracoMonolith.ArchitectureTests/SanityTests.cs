using System.Reflection;
using NetArchTest.Rules;

namespace UmbracoMonolith.ArchitectureTests;

public class SanityTests
{
    private static readonly Assembly SharedKernelAssembly =
        typeof(UmbracoMonolith.Monads.IResult).Assembly;
    private static readonly Assembly ContentAssembly =
        typeof(UmbracoMonolith.Modules.Content.AssemblyReference).Assembly;
    private static readonly Assembly WebAssembly = typeof(Program).Assembly;

    [Fact]
    public void Solution_Should_Not_Have_Circular_References()
    {
        var result = Types
            .InAssemblies([SharedKernelAssembly, ContentAssembly, WebAssembly])
            .Should()
            .NotHaveDependencyOn("UmbracoMonolith.Web")
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }
}
