namespace UmbracoMonolith.Monads.UnitTests;

public class OrOptionTests
{
    [Fact]
    public void Or_ShouldReturnSelf_WhenSome()
    {
        // Arrange
        IOption<int> option = Option.Some(42);
        IOption<int> fallback = Option.Some(99);

        // Act
        var result = option.Or(fallback);

        // Assert
        var value = result is ISome<int> s ? s.Value : (int?)null;
        value.Should().Be(42);
    }

    [Fact]
    public void Or_ShouldReturnFallback_WhenNone()
    {
        // Arrange
        IOption<int> option = Option.None<int>();
        IOption<int> fallback = Option.Some(99);

        // Act
        var result = option.Or(fallback);

        // Assert
        var value = result is ISome<int> s ? s.Value : (int?)null;
        value.Should().Be(99);
    }

    // --- Task<IOption<T>> wrapper ---

    [Fact]
    public async Task Or_OnTaskOption_ShouldReturnFallback_WhenNone()
    {
        var optionTask = Task.FromResult<IOption<int>>(Option.None<int>());
        var result = await optionTask.Or(Option.Some<int>(99));
        var value = result is ISome<int> s ? s.Value : (int?)null;
        value.Should().Be(99);
    }

    [Fact]
    public async Task Or_OnValueTaskOption_ShouldReturnSelf_WhenSome()
    {
        var optionTask = ValueTask.FromResult(Option.Some(42));
        var result = await optionTask.Or(Option.Some<int>(99));
        var value = result is ISome<int> s ? s.Value : (int?)null;
        value.Should().Be(42);
    }

    [Fact]
    public async Task Or_OnValueTaskOption_ShouldReturnFallback_WhenNone()
    {
        var optionTask = ValueTask.FromResult<IOption<int>>(Option.None<int>());
        var result = await optionTask.Or(Option.Some<int>(99));
        var value = result is ISome<int> s ? s.Value : (int?)null;
        value.Should().Be(99);
    }
}
