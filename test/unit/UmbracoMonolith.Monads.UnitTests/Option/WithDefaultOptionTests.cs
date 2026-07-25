namespace UmbracoMonolith.Monads.UnitTests;

public class WithDefaultOptionTests
{
    [Fact]
    public void WithDefault_WithValue_ShouldReturnSelf_WhenSome()
    {
        // Arrange
        IOption<int> option = Option.Some(42);

        // Act
        var result = option.WithDefault(99);

        // Assert
        var value = result is ISome<int> s ? s.Value : (int?)null;
        value.Should().Be(42);
    }

    [Fact]
    public void WithDefault_WithValue_ShouldReturnWrappedDefault_WhenNone()
    {
        // Arrange
        IOption<int> option = Option.None<int>();

        // Act
        var result = option.WithDefault(99);

        // Assert
        var value = result is ISome<int> s ? s.Value : (int?)null;
        value.Should().Be(99);
    }

    [Fact]
    public void WithDefault_WithSelector_ShouldReturnSelf_WhenSome()
    {
        // Arrange
        IOption<string> option = Option.Some<string>("hello");
        var selectorCalled = false;

        // Act
        var result = option.WithDefault(() =>
        {
            selectorCalled = true;
            return "default";
        });

        // Assert
        var value = result is ISome<string> s ? s.Value : null;
        value.Should().Be("hello");
        selectorCalled.Should().BeFalse();
    }

    [Fact]
    public void WithDefault_WithSelector_ShouldCallSelector_WhenNone()
    {
        // Arrange
        IOption<string> option = Option.None<string>();

        // Act
        var result = option.WithDefault(() => "fallback");

        // Assert
        var value = result is ISome<string> s ? s.Value : null;
        value.Should().Be("fallback");
    }

    [Fact]
    public async Task WithDefault_WithAsyncSelector_ShouldCallSelector_WhenNone()
    {
        // Arrange
        IOption<string> option = Option.None<string>();

        // Act
        var result = await option.WithDefault(() => Task.FromResult("async-fallback"));

        // Assert
        var value = result is ISome<string> s ? s.Value : null;
        value.Should().Be("async-fallback");
    }

    [Fact]
    public async Task WithDefault_WithAsyncSelector_ShouldReturnSelf_WhenSome()
    {
        IOption<string> option = Option.Some<string>("hello");
        var called = false;
        var result = await option.WithDefault(() =>
        {
            called = true;
            return Task.FromResult("other");
        });
        var value = result is ISome<string> s ? s.Value : null;
        value.Should().Be("hello");
        called.Should().BeFalse();
    }

    // --- Task<IOption<T>> wrappers ---

    [Fact]
    public async Task WithDefault_OnTaskOption_WithValue_ShouldReturnSelf_WhenSome()
    {
        var optionTask = Task.FromResult<IOption<int>>(Option.Some<int>(42));
        var result = await optionTask.WithDefault(99);
        var value = result is ISome<int> s ? s.Value : (int?)null;
        value.Should().Be(42);
    }

    [Fact]
    public async Task WithDefault_OnTaskOption_WithValue_ShouldReturnDefault_WhenNone()
    {
        var optionTask = Task.FromResult<IOption<int>>(Option.None<int>());
        var result = await optionTask.WithDefault(99);
        var value = result is ISome<int> s ? s.Value : (int?)null;
        value.Should().Be(99);
    }

    [Fact]
    public async Task WithDefault_OnTaskOption_WithSelector_ShouldCallSelector_WhenNone()
    {
        var optionTask = Task.FromResult<IOption<string>>(Option.None<string>());
        var result = await optionTask.WithDefault(() => "fallback");
        var value = result is ISome<string> s ? s.Value : null;
        value.Should().Be("fallback");
    }

    [Fact]
    public async Task WithDefault_OnTaskOption_WithAsyncSelector_ShouldCallSelector_WhenNone()
    {
        var optionTask = Task.FromResult<IOption<string>>(Option.None<string>());
        var result = await optionTask.WithDefault(() => Task.FromResult("async-fallback"));
        var value = result is ISome<string> s ? s.Value : null;
        value.Should().Be("async-fallback");
    }

    [Fact]
    public async Task WithDefault_WithValueTaskSelector_ShouldCallSelector_WhenNone()
    {
        IOption<string> option = Option.None<string>();
        var result = await option.WithDefault(() => ValueTask.FromResult("vt-fallback"));
        var value = result is ISome<string> s ? s.Value : null;
        value.Should().Be("vt-fallback");
    }

    [Fact]
    public async Task WithDefault_WithValueTaskSelector_ShouldReturnSelf_WhenSome()
    {
        IOption<string> option = Option.Some<string>("hello");
        var called = false;
        var result = await option.WithDefault(() =>
        {
            called = true;
            return ValueTask.FromResult("other");
        });
        var value = result is ISome<string> s ? s.Value : null;
        value.Should().Be("hello");
        called.Should().BeFalse();
    }

    [Fact]
    public async Task WithDefault_OnTaskOption_WithValueTaskSelector_ShouldCallSelector_WhenNone()
    {
        var optionTask = Task.FromResult<IOption<string>>(Option.None<string>());
        var result = await optionTask.WithDefault(() => ValueTask.FromResult("vt2-fallback"));
        var value = result is ISome<string> s ? s.Value : null;
        value.Should().Be("vt2-fallback");
    }

    [Fact]
    public async Task WithDefault_OnValueTaskOption_WithSyncValue_ShouldReturnSelf_WhenSome()
    {
        var optionTask = ValueTask.FromResult<IOption<string>>(Option.Some<string>("existing"));
        var result = await optionTask.WithDefault("fallback");
        var value = result is ISome<string> s ? s.Value : null;
        value.Should().Be("existing");
    }

    [Fact]
    public async Task WithDefault_OnValueTaskOption_WithSyncValue_ShouldUseFallback_WhenNone()
    {
        var optionTask = ValueTask.FromResult<IOption<string>>(Option.None<string>());
        var result = await optionTask.WithDefault("vt-val");
        var value = result is ISome<string> s ? s.Value : null;
        value.Should().Be("vt-val");
    }

    [Fact]
    public async Task WithDefault_OnValueTaskOption_WithSyncSelector_ShouldCallSelector_WhenNone()
    {
        var optionTask = ValueTask.FromResult<IOption<string>>(Option.None<string>());
        var result = await optionTask.WithDefault(() => "vt-sel");
        var value = result is ISome<string> s ? s.Value : null;
        value.Should().Be("vt-sel");
    }

    [Fact]
    public async Task WithDefault_OnValueTaskOption_WithTaskSelector_ShouldCallSelector_WhenNone()
    {
        var optionTask = ValueTask.FromResult<IOption<string>>(Option.None<string>());
        var result = await optionTask.WithDefault(() => Task.FromResult("vt-task-sel"));
        var value = result is ISome<string> s ? s.Value : null;
        value.Should().Be("vt-task-sel");
    }

    [Fact]
    public async Task WithDefault_OnValueTaskOption_WithValueTaskSelector_ShouldCallSelector_WhenNone()
    {
        var optionTask = ValueTask.FromResult<IOption<string>>(Option.None<string>());
        var result = await optionTask.WithDefault(() => ValueTask.FromResult("vt-vt-sel"));
        var value = result is ISome<string> s ? s.Value : null;
        value.Should().Be("vt-vt-sel");
    }
}
