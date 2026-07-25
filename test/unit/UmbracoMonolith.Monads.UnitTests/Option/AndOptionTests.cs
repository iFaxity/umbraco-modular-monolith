namespace UmbracoMonolith.Monads.UnitTests;

public class AndOptionTests
{
    [Fact]
    public void And_ShouldReturnOther_WhenSome()
    {
        // Arrange
        IOption<int> option = Option.Some(5);
        IOption<string> other = Option.Some<string>("hello");

        // Act
        var result = option.And(other);

        // Assert
        var value = result is ISome<string> s ? s.Value : null;
        value.Should().Be("hello");
    }

    [Fact]
    public void And_ShouldReturnNone_WhenNone()
    {
        // Arrange
        IOption<int> option = Option.None<int>();
        IOption<string> other = Option.Some<string>("hello");

        // Act
        var result = option.And(other);

        // Assert
        (result is INone)
            .Should()
            .BeTrue();
    }

    [Fact]
    public void And_ShouldReturnOtherNone_WhenSomeAndOtherIsNone()
    {
        // Arrange
        IOption<int> option = Option.Some(5);
        IOption<string> other = Option.None<string>();

        // Act
        var result = option.And(other);

        // Assert
        (result is INone)
            .Should()
            .BeTrue();
    }

    [Fact]
    public async Task And_WithAsyncOption_ShouldReturnOther_WhenSome()
    {
        // Arrange
        var optionTask = Task.FromResult<IOption<int>>(Option.Some<int>(5));
        IOption<string> other = Option.Some<string>("hello");

        // Act
        var result = await optionTask.And(other);

        // Assert
        var value = result is ISome<string> s ? s.Value : null;
        value.Should().Be("hello");
    }

    [Fact]
    public async Task And_WithAsyncOption_ShouldReturnNone_WhenNone()
    {
        // Arrange
        var optionTask = Task.FromResult<IOption<int>>(Option.None<int>());
        IOption<string> other = Option.Some<string>("hello");

        // Act
        var result = await optionTask.And(other);

        // Assert
        (result is INone)
            .Should()
            .BeTrue();
    }

    [Fact]
    public async Task And_OnValueTaskOption_ShouldReturnOther_WhenSome()
    {
        var optionTask = ValueTask.FromResult(Option.Some(1));
        IOption<string> other = Option.Some<string>("vt");
        var result = await optionTask.And(other);
        var value = result is ISome<string> s ? s.Value : null;
        value.Should().Be("vt");
    }

    [Fact]
    public async Task And_OnValueTaskOption_ShouldReturnNone_WhenNone()
    {
        var optionTask = ValueTask.FromResult<IOption<int>>(Option.None<int>());
        IOption<string> other = Option.Some<string>("vt");
        var result = await optionTask.And(other);
        (result is INone).Should().BeTrue();
    }
}
