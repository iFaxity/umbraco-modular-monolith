using System.Reflection;
using AwesomeAssertions;
using NetArchTest.Rules;

namespace UmbracoMonolith.ArchitectureTests;

public class SanityTests
{
    private static readonly Assembly SharedKernelAssembly =
        typeof(SharedKernel.Application.IResult).Assembly;
    private static readonly Assembly ContentAssembly = typeof(Content.AssemblyReference).Assembly;
    private static readonly Assembly ContentPublicApiAssembly =
        typeof(Content.PublicAPI.AssemblyReference).Assembly;
    private static readonly Assembly WebAssembly = typeof(Program).Assembly;

    [Fact]
    public void Solution_Should_Not_Have_Circular_References()
    {
        var result = Types
            .InAssemblies(
                new[]
                {
                    SharedKernelAssembly,
                    ContentAssembly,
                    ContentPublicApiAssembly,
                    WebAssembly,
                }
            )
            .Should()
            .NotHaveDependencyOn("UmbracoMonolith.Web")
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }
}
