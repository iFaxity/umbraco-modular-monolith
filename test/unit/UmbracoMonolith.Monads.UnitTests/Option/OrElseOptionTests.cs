namespace UmbracoMonolith.Monads.UnitTests;

public class OrElseOptionTests
{
    [Fact]
    public void OrElse_ShouldReturnSelf_WhenSome()
    {
        // Arrange
        IOption<int> option = Option.Some(42);
        var factoryCalled = false;

        // Act
        var result = option.OrElse(() =>
        {
            factoryCalled = true;
            return Option.None<int>();
        });

        // Assert
        var value = result is ISome<int> s ? s.Value : (int?)null;
        value.Should().Be(42);
        factoryCalled.Should().BeFalse();
    }

    [Fact]
    public void OrElse_ShouldCallFactory_WhenNone()
    {
        // Arrange
        IOption<int> option = Option.None<int>();
        IOption<int> fallback = Option.Some(99);

        // Act
        var result = option.OrElse(() => fallback);

        // Assert
        var value = result is ISome<int> s ? s.Value : (int?)null;
        value.Should().Be(99);
    }

    [Fact]
    public async Task OrElse_WithAsyncFactory_ShouldReturnSelf_WhenSome()
    {
        // Arrange
        IOption<int> option = Option.Some(1);

        // Act
        var result = await option.OrElse(() => Task.FromResult<IOption<int>>(Option.None<int>()));

        // Assert
        var value = result is ISome<int> s ? s.Value : (int?)null;
        value.Should().Be(1);
    }

    [Fact]
    public async Task OrElse_WithAsyncFactory_ShouldCallFactory_WhenNone()
    {
        // Arrange
        IOption<int> option = Option.None<int>();

        // Act
        var result = await option.OrElse(() => Task.FromResult<IOption<int>>(Option.Some<int>(7)));

        // Assert
        var value = result is ISome<int> s ? s.Value : (int?)null;
        value.Should().Be(7);
    }

    [Fact]
    public async Task OrElse_WithValueTaskFactory_ShouldReturnSelf_WhenSome()
    {
        IOption<int> option = Option.Some(1);
        var result = await option.OrElse(() =>
            ValueTask.FromResult<IOption<int>>(Option.None<int>())
        );
        var value = result is ISome<int> s ? s.Value : (int?)null;
        value.Should().Be(1);
    }

    [Fact]
    public async Task OrElse_WithValueTaskFactory_ShouldCallFactory_WhenNone()
    {
        IOption<int> option = Option.None<int>();
        var result = await option.OrElse(() =>
            ValueTask.FromResult<IOption<int>>(Option.Some<int>(11))
        );
        var value = result is ISome<int> s ? s.Value : (int?)null;
        value.Should().Be(11);
    }

    [Fact]
    public async Task OrElse_OnTaskOption_WithSyncFactory_ShouldReturnSelf_WhenSome()
    {
        var optionTask = Task.FromResult(Option.Some(42));
        var called = false;
        var result = await optionTask.OrElse(() =>
        {
            called = true;
            return Option.None<int>();
        });
        var value = result is ISome<int> s ? s.Value : (int?)null;
        value.Should().Be(42);
        called.Should().BeFalse();
    }

    [Fact]
    public async Task OrElse_OnTaskOption_WithSyncFactory_ShouldCallFactory_WhenNone()
    {
        var optionTask = Task.FromResult<IOption<int>>(Option.None<int>());
        var result = await optionTask.OrElse(() => (IOption<int>)Option.Some<int>(55));
        var value = result is ISome<int> s ? s.Value : (int?)null;
        value.Should().Be(55);
    }

    [Fact]
    public async Task OrElse_OnTaskOption_WithTaskFactory_ShouldReturnSelf_WhenSome()
    {
        var optionTask = Task.FromResult(Option.Some(42));
        var called = false;
        var result = await optionTask.OrElse(() =>
        {
            called = true;
            return Task.FromResult<IOption<int>>(Option.None<int>());
        });
        var value = result is ISome<int> s ? s.Value : (int?)null;
        value.Should().Be(42);
        called.Should().BeFalse();
    }

    [Fact]
    public async Task OrElse_OnTaskOption_WithTaskFactory_ShouldCallFactory_WhenNone()
    {
        var optionTask = Task.FromResult<IOption<int>>(Option.None<int>());
        var result = await optionTask.OrElse(() =>
            Task.FromResult<IOption<int>>(Option.Some<int>(66))
        );
        var value = result is ISome<int> s ? s.Value : (int?)null;
        value.Should().Be(66);
    }

    [Fact]
    public async Task OrElse_OnTaskOption_WithValueTaskFactory_ShouldReturnSelf_WhenSome()
    {
        var optionTask = Task.FromResult(Option.Some(42));
        var called = false;
        var result = await optionTask.OrElse(() =>
        {
            called = true;
            return ValueTask.FromResult<IOption<int>>(Option.None<int>());
        });
        var value = result is ISome<int> s ? s.Value : (int?)null;
        value.Should().Be(42);
        called.Should().BeFalse();
    }

    [Fact]
    public async Task OrElse_OnTaskOption_WithValueTaskFactory_ShouldCallFactory_WhenNone()
    {
        var optionTask = Task.FromResult<IOption<int>>(Option.None<int>());
        var result = await optionTask.OrElse(() =>
            ValueTask.FromResult<IOption<int>>(Option.Some<int>(77))
        );
        var value = result is ISome<int> s ? s.Value : (int?)null;
        value.Should().Be(77);
    }

    [Fact]
    public async Task OrElse_OnValueTaskOption_WithSyncFactory_ShouldReturnSelf_WhenSome()
    {
        var optionTask = ValueTask.FromResult(Option.Some(42));
        var result = await optionTask.OrElse(() => Option.None<int>());
        var value = result is ISome<int> s ? s.Value : (int?)null;
        value.Should().Be(42);
    }

    [Fact]
    public async Task OrElse_OnValueTaskOption_WithSyncFactory_ShouldCallFactory_WhenNone()
    {
        var optionTask = ValueTask.FromResult<IOption<int>>(Option.None<int>());
        var result = await optionTask.OrElse(() => (IOption<int>)Option.Some<int>(55));
        var value = result is ISome<int> s ? s.Value : (int?)null;
        value.Should().Be(55);
    }

    [Fact]
    public async Task OrElse_OnValueTaskOption_WithTaskFactory_ShouldCallFactory_WhenNone()
    {
        var optionTask = ValueTask.FromResult<IOption<int>>(Option.None<int>());
        var result = await optionTask.OrElse(() =>
            Task.FromResult<IOption<int>>(Option.Some<int>(66))
        );
        var value = result is ISome<int> s ? s.Value : (int?)null;
        value.Should().Be(66);
    }

    [Fact]
    public async Task OrElse_OnValueTaskOption_WithTaskFactory_ShouldReturnSelf_WhenSome()
    {
        var optionTask = ValueTask.FromResult(Option.Some(42));
        var called = false;
        var result = await optionTask.OrElse(() =>
        {
            called = true;
            return Task.FromResult<IOption<int>>(Option.None<int>());
        });
        var value = result is ISome<int> s ? s.Value : (int?)null;
        value.Should().Be(42);
        called.Should().BeFalse();
    }

    [Fact]
    public async Task OrElse_OnValueTaskOption_WithValueTaskFactory_ShouldCallFactory_WhenNone()
    {
        var optionTask = ValueTask.FromResult<IOption<int>>(Option.None<int>());
        var result = await optionTask.OrElse(() =>
            ValueTask.FromResult<IOption<int>>(Option.Some<int>(77))
        );
        var value = result is ISome<int> s ? s.Value : (int?)null;
        value.Should().Be(77);
    }

    [Fact]
    public async Task OrElse_OnValueTaskOption_WithValueTaskFactory_ShouldReturnSelf_WhenSome()
    {
        var optionTask = ValueTask.FromResult(Option.Some(42));
        var called = false;
        var result = await optionTask.OrElse(() =>
        {
            called = true;
            return ValueTask.FromResult<IOption<int>>(Option.None<int>());
        });
        var value = result is ISome<int> s ? s.Value : (int?)null;
        value.Should().Be(42);
        called.Should().BeFalse();
    }
}
