using System.Reflection;
using NetArchTest.Rules;

namespace UmbracoMonolith.ArchitectureTests;

public class SanityTests
{
    private static readonly Assembly SharedKernelAssembly =
        typeof(UmbracoMonolith.Monads.IResult).Assembly;
    private static readonly Assembly ContentPublicApiAssembly =
        typeof(UmbracoMonolith.Modules.Content.PublicAPI.AssemblyReference).Assembly;
    private static readonly Assembly WebAssembly = typeof(Program).Assembly;

    [Fact]
    public void Solution_Should_Not_Have_Circular_References()
    {
        var result = Types
            .InAssemblies([SharedKernelAssembly, ContentPublicApiAssembly, WebAssembly])
            .Should()
            .NotHaveDependencyOn("UmbracoMonolith.Web")
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }
}
