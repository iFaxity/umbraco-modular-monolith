using System.Reflection;
using AwesomeAssertions;
using NetArchTest.Rules;

namespace UmbracoMonolith.ArchitectureTests;

public class ModuleBoundaryTests
{
    private static readonly Assembly ContentAssembly = typeof(Content.AssemblyReference).Assembly;
    private static readonly Assembly ContentPublicApiAssembly =
        typeof(Content.PublicAPI.AssemblyReference).Assembly;
    private static readonly Assembly WebAssembly = typeof(Program).Assembly;

    private static readonly string[] ModuleImplNamespaces = ["Content"];
    private static readonly string[] ModulePublicApiNamespaces = ["Content.PublicAPI"];

    [Fact]
    public void ModuleImpl_Should_Not_Depend_On_Other_Module_Impl()
    {
        var result = Types
            .InAssemblies(new[] { ContentAssembly })
            .That()
            .ResideInNamespace("Content")
            .Should()
            .NotHaveDependencyOnAny(
                ModuleImplNamespaces.Where(ns => ns != "Content").Select(ns => ns + ".").ToArray()
            )
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void ModuleImpl_May_Depend_On_Other_Module_PublicAPI()
    {
        var result = Types
            .InAssemblies(new[] { ContentAssembly })
            .That()
            .ResideInNamespace("Content")
            .Should()
            .NotHaveDependencyOn("Content.PublicAPI")
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void WebHost_May_Reference_Module_Impl()
    {
        var result = Types
            .InAssemblies(new[] { WebAssembly })
            .That()
            .ResideInNamespace("UmbracoMonolith.Web")
            .Should()
            .NotHaveDependencyOn("Content")
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void ModuleImpl_Should_Not_Reference_WebHost()
    {
        var result = Types
            .InAssemblies(new[] { ContentAssembly })
            .That()
            .ResideInNamespace("Content")
            .Should()
            .NotHaveDependencyOn("UmbracoMonolith.Web")
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void ModuleImpl_Should_Reference_Its_Own_PublicAPI()
    {
        var result = Types
            .InAssemblies(new[] { ContentAssembly })
            .That()
            .ResideInNamespace("Content")
            .Should()
            .HaveDependencyOn("Content.PublicAPI")
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }
}
