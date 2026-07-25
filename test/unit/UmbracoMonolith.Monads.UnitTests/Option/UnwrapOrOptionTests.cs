namespace UmbracoMonolith.Monads.UnitTests;

public class UnwrapOrOptionTests
{
    [Fact]
    public void UnwrapOr_ShouldReturnValue_WhenSome()
    {
        // Arrange
        IOption<int> option = Option.Some(42);

        // Act
        var result = option.UnwrapOr(0);

        // Assert
        result.Should().Be(42);
    }

    [Fact]
    public void UnwrapOr_ShouldReturnDefault_WhenNone()
    {
        // Arrange
        IOption<int> option = Option.None<int>();

        // Act
        var result = option.UnwrapOr(99);

        // Assert
        result.Should().Be(99);
    }

    [Fact]
    public void UnwrapOr_ShouldReturnNull_WhenNoneAndDefaultIsNull()
    {
        // Arrange
        IOption<string> option = Option.None<string>();

        // Act
        var result = option.UnwrapOr(null);

        // Assert
        result.Should().BeNull();
    }

    // --- Task<IOption<T>> wrapper ---

    [Fact]
    public async Task UnwrapOr_OnTaskOption_ShouldReturnValue_WhenSome()
    {
        var optionTask = Task.FromResult<IOption<int>>(Option.Some<int>(42));
        var result = await optionTask.UnwrapOr(0);
        result.Should().Be(42);
    }

    [Fact]
    public async Task UnwrapOr_OnValueTaskOption_ShouldReturnValue_WhenSome()
    {
        var optionTask = ValueTask.FromResult<IOption<int>>(Option.Some<int>(77));
        var result = await optionTask.UnwrapOr(0);
        result.Should().Be(77);
    }

    [Fact]
    public async Task UnwrapOr_OnValueTaskOption_ShouldReturnDefault_WhenNone()
    {
        var optionTask = ValueTask.FromResult<IOption<int>>(Option.None<int>());
        var result = await optionTask.UnwrapOr(99);
        result.Should().Be(99);
    }
}
