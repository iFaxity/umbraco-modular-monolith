namespace UmbracoMonolith.Monads.UnitTests;

public class CoreTypeTests
{
    [Fact]
    public void None_ToString_ReturnsNone()
    {
        Option.None<int>().ToString().Should().Be("None");
    }

    [Fact]
    public void Success_ToString_ReturnsSuccess()
    {
        Result.Success().ToString().Should().Be("Success");
    }

    [Fact]
    public void Some_ToString_ContainsValue()
    {
        Option.Some<int>(42).ToString().Should().Be("Some(42)");
    }

    [Fact]
    public void SuccessOfT_ToString_ContainsValue()
    {
        Result.Success<int>(7).ToString().Should().Be("Success(7)");
    }

    [Fact]
    public void SomeOfT_Constructor_ShouldThrow_WhenValueIsNull()
    {
        var act = () => Option.Some<string>((string)null!);
        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void SuccessOfT_Constructor_ShouldThrow_WhenValueIsNull()
    {
        var act = () => Result.Success<string>(null!);
        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void None_ToString_OnCaseType_ReturnsNone()
    {
        IOption<int> option = Option.None<int>();
        var none = option is INone n ? n : null;
        none!.ToString().Should().Be("None");
    }

    [Fact]
    public void Some_ToString_OnCaseType_ContainsValue()
    {
        IOption<int> option = Option.Some<int>(42);
        var some = option is ISome<int> s ? s : null;
        some!.ToString().Should().Be("Some(42)");
    }

    [Fact]
    public void SuccessOfT_ToString_OnCaseType_ContainsValue()
    {
        IResult<int> result = Result.Success<int>(7);
        var success = result is ISuccess<int> s ? s : null;
        success!.ToString().Should().Be("Success(7)");
    }
}
