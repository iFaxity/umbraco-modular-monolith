namespace UmbracoMonolith.Monads.UnitTests;

public class EnsureOptionTests
{
    [Fact]
    public void Ensure_ShouldKeepSome_WhenPredicatePasses()
    {
        // Arrange
        IOption<int> option = Option.Some(10);

        // Act
        var result = option.Ensure(x => x > 5);

        // Assert
        var value = result is ISome<int> s ? s.Value : (int?)null;
        value.Should().Be(10);
    }

    [Fact]
    public void Ensure_ShouldPropagateNone_WhenNone()
    {
        // Arrange
        IOption<int> option = Option.None<int>();
        var predicateCalled = false;

        // Act
        var result = option.Ensure(x =>
        {
            predicateCalled = true;
            return x > 5;
        });

        // Assert
        (result is INone)
            .Should()
            .BeTrue();
        predicateCalled.Should().BeFalse();
    }

    [Fact]
    public async Task Ensure_WithAsyncPredicate_ShouldKeepSome_WhenPredicatePasses()
    {
        // Arrange
        IOption<int> option = Option.Some(10);

        // Act
        var result = await option.Ensure(x => Task.FromResult(x > 5));

        // Assert
        var value = result is ISome<int> s ? s.Value : (int?)null;
        value.Should().Be(10);
    }

    [Fact]
    public void Ensure_ShouldReturnNone_WhenSomeAndPredicateFails()
    {
        IOption<int> option = Option.Some(3);
        var result = option.Ensure(x => x > 5);
        (result is INone).Should().BeTrue();
    }

    [Fact]
    public async Task Ensure_WithAsyncPredicate_ShouldReturnNone_WhenNone()
    {
        IOption<int> option = Option.None<int>();
        var result = await option.Ensure(x => Task.FromResult(x > 5));
        (result is INone).Should().BeTrue();
    }

    [Fact]
    public async Task Ensure_WithAsyncPredicate_ShouldReturnNone_WhenPredicateFails()
    {
        IOption<int> option = Option.Some(3);
        var result = await option.Ensure(x => Task.FromResult(x > 5));
        (result is INone).Should().BeTrue();
    }

    // --- Task<IOption<T>> wrappers ---

    [Fact]
    public async Task Ensure_OnTaskOption_WithSyncPredicate_ShouldKeepSome_WhenPredicatePasses()
    {
        var optionTask = Task.FromResult<IOption<int>>(Option.Some<int>(10));
        var result = await optionTask.Ensure(x => x > 5);
        var value = result is ISome<int> s ? s.Value : (int?)null;
        value.Should().Be(10);
    }

    [Fact]
    public async Task Ensure_OnTaskOption_WithAsyncPredicate_ShouldKeepSome_WhenPredicatePasses()
    {
        var optionTask = Task.FromResult<IOption<int>>(Option.Some<int>(10));
        var result = await optionTask.Ensure(x => Task.FromResult(x > 5));
        var value = result is ISome<int> s ? s.Value : (int?)null;
        value.Should().Be(10);
    }

    [Fact]
    public async Task Ensure_WithValueTaskPredicate_ShouldKeepSome_WhenPredicatePasses()
    {
        IOption<int> option = Option.Some(10);
        var result = await option.Ensure(x => ValueTask.FromResult(x > 5));
        var value = result is ISome<int> s ? s.Value : (int?)null;
        value.Should().Be(10);
    }

    [Fact]
    public async Task Ensure_WithValueTaskPredicate_ShouldReturnNone_WhenPredicateFails()
    {
        IOption<int> option = Option.Some(3);
        var result = await option.Ensure(x => ValueTask.FromResult(x > 5));
        (result is INone).Should().BeTrue();
    }

    [Fact]
    public async Task Ensure_WithValueTaskPredicate_ShouldReturnNone_WhenNone()
    {
        IOption<int> option = Option.None<int>();
        var called = false;
        var result = await option.Ensure(x =>
        {
            called = true;
            return ValueTask.FromResult(x > 5);
        });
        (result is INone).Should().BeTrue();
        called.Should().BeFalse();
    }

    [Fact]
    public async Task Ensure_OnTaskOption_WithValueTaskPredicate_ShouldKeepSome()
    {
        var optionTask = Task.FromResult<IOption<int>>(Option.Some<int>(10));
        var result = await optionTask.Ensure(x => ValueTask.FromResult(x > 5));
        var value = result is ISome<int> s ? s.Value : (int?)null;
        value.Should().Be(10);
    }

    [Fact]
    public async Task Ensure_OnValueTaskOption_WithSyncPredicate_ShouldKeepSome()
    {
        var optionTask = ValueTask.FromResult<IOption<int>>(Option.Some<int>(10));
        var result = await optionTask.Ensure(x => x > 5);
        var value = result is ISome<int> s ? s.Value : (int?)null;
        value.Should().Be(10);
    }

    [Fact]
    public async Task Ensure_OnValueTaskOption_WithSyncPredicate_ShouldReturnNone_WhenPredicateFails()
    {
        var optionTask = ValueTask.FromResult<IOption<int>>(Option.Some<int>(3));
        var result = await optionTask.Ensure(x => x > 5);
        (result is INone).Should().BeTrue();
    }

    [Fact]
    public async Task Ensure_OnValueTaskOption_WithTaskPredicate_ShouldKeepSome()
    {
        var optionTask = ValueTask.FromResult<IOption<int>>(Option.Some<int>(10));
        var result = await optionTask.Ensure(x => Task.FromResult(x > 5));
        var value = result is ISome<int> s ? s.Value : (int?)null;
        value.Should().Be(10);
    }

    [Fact]
    public async Task Ensure_OnValueTaskOption_WithValueTaskPredicate_ShouldKeepSome()
    {
        var optionTask = ValueTask.FromResult<IOption<int>>(Option.Some<int>(10));
        var result = await optionTask.Ensure(x => ValueTask.FromResult(x > 5));
        var value = result is ISome<int> s ? s.Value : (int?)null;
        value.Should().Be(10);
    }
}
