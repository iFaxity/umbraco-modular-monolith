namespace UmbracoMonolith.Monads.UnitTests;

public class MapOptionTests
{
    // --- Map(Func<T, TResult?> map) ---

    [Fact]
    public void Map_WithFunction_ShouldReturnMappedSome_WhenSome()
    {
        // Arrange
        IOption<int> option = Option.Some(5);

        // Act
        var result = option.Map(x => x.ToString());

        // Assert
        var value = result is ISome<string> s ? s.Value : null;
        value.Should().Be("5");
    }

    [Fact]
    public void Map_WithFunction_ShouldReturnNone_WhenNone()
    {
        // Arrange
        IOption<int> option = Option.None<int>();

        // Act
        var result = option.Map(x => x.ToString());

        // Assert
        (result is INone)
            .Should()
            .BeTrue();
    }

    [Fact]
    public void Map_WithFunction_ShouldNotCallMapper_WhenNone()
    {
        // Arrange
        IOption<int> option = Option.None<int>();
        var mapperCalled = false;

        // Act
        option.Map(x =>
        {
            mapperCalled = true;
            return x.ToString();
        });

        // Assert
        mapperCalled.Should().BeFalse();
    }

    // --- Map(Func<T, Task<TResult?>> map) async ---

    [Fact]
    public async Task Map_WithAsyncFunction_ShouldReturnMappedSome_WhenSome()
    {
        // Arrange
        IOption<int> option = Option.Some(7);

        // Act
        var result = await option.Map(x => Task.FromResult<string?>(x.ToString()));

        // Assert
        var value = result is ISome<string> s ? s.Value : null;
        value.Should().Be("7");
    }

    [Fact]
    public async Task Map_WithAsyncFunction_ShouldReturnNone_WhenNone()
    {
        // Arrange
        IOption<int> option = Option.None<int>();

        // Act
        var result = await option.Map(x => Task.FromResult<string?>(x.ToString()));

        // Assert
        (result is INone)
            .Should()
            .BeTrue();
    }

    [Fact]
    public async Task Map_WithValueTaskFunction_ShouldReturnMappedSome_WhenSome()
    {
        IOption<int> option = Option.Some(4);
        var result = await option.Map(x => ValueTask.FromResult<string?>(x.ToString()));
        var value = result is ISome<string> s ? s.Value : null;
        value.Should().Be("4");
    }

    [Fact]
    public async Task Map_WithValueTaskFunction_ShouldReturnNone_WhenNone()
    {
        IOption<int> option = Option.None<int>();
        var result = await option.Map(x => ValueTask.FromResult<string?>(x.ToString()));
        (result is INone).Should().BeTrue();
    }

    [Fact]
    public async Task Map_OnTaskOption_WithSyncFunction_ShouldReturnMappedSome_WhenSome()
    {
        var optionTask = Task.FromResult(Option.Some(5));
        var result = await optionTask.Map(x => (string?)x.ToString());
        var value = result is ISome<string> s ? s.Value : null;
        value.Should().Be("5");
    }

    [Fact]
    public async Task Map_OnTaskOption_WithSyncFunction_ShouldReturnNone_WhenNone()
    {
        var optionTask = Task.FromResult<IOption<int>>(Option.None<int>());
        var result = await optionTask.Map(x => (string?)x.ToString());
        (result is INone).Should().BeTrue();
    }

    [Fact]
    public async Task Map_OnTaskOption_WithTaskFunction_ShouldReturnMappedSome_WhenSome()
    {
        var optionTask = Task.FromResult(Option.Some(7));
        var result = await optionTask.Map(x => Task.FromResult<string?>(x.ToString()));
        var value = result is ISome<string> s ? s.Value : null;
        value.Should().Be("7");
    }

    [Fact]
    public async Task Map_OnTaskOption_WithTaskFunction_ShouldReturnNone_WhenNone()
    {
        var optionTask = Task.FromResult<IOption<int>>(Option.None<int>());
        var result = await optionTask.Map(x => Task.FromResult<string?>(x.ToString()));
        (result is INone).Should().BeTrue();
    }

    [Fact]
    public async Task Map_OnTaskOption_WithValueTaskFunction_ShouldReturnMappedSome_WhenSome()
    {
        var optionTask = Task.FromResult(Option.Some(8));
        var result = await optionTask.Map(x => ValueTask.FromResult<string?>(x.ToString()));
        var value = result is ISome<string> s ? s.Value : null;
        value.Should().Be("8");
    }

    [Fact]
    public async Task Map_OnTaskOption_WithValueTaskFunction_ShouldReturnNone_WhenNone()
    {
        var optionTask = Task.FromResult<IOption<int>>(Option.None<int>());
        var result = await optionTask.Map(x => ValueTask.FromResult<string?>(x.ToString()));
        (result is INone).Should().BeTrue();
    }

    [Fact]
    public async Task Map_OnValueTaskOption_WithSyncFunction_ShouldReturnMappedSome_WhenSome()
    {
        var optionTask = ValueTask.FromResult(Option.Some(3));
        var result = await optionTask.Map(x => (string?)x.ToString());
        var value = result is ISome<string> s ? s.Value : null;
        value.Should().Be("3");
    }

    [Fact]
    public async Task Map_OnValueTaskOption_WithSyncFunction_ShouldReturnNone_WhenNone()
    {
        var optionTask = ValueTask.FromResult<IOption<int>>(Option.None<int>());
        var result = await optionTask.Map(x => (string?)x.ToString());
        (result is INone).Should().BeTrue();
    }

    [Fact]
    public async Task Map_OnValueTaskOption_WithTaskFunction_ShouldReturnMappedSome_WhenSome()
    {
        var optionTask = ValueTask.FromResult(Option.Some(5));
        var result = await optionTask.Map(x => Task.FromResult<string?>(x.ToString()));
        var value = result is ISome<string> s ? s.Value : null;
        value.Should().Be("5");
    }

    [Fact]
    public async Task Map_OnValueTaskOption_WithTaskFunction_ShouldReturnNone_WhenNone()
    {
        var optionTask = ValueTask.FromResult<IOption<int>>(Option.None<int>());
        var result = await optionTask.Map(x => Task.FromResult<string?>(x.ToString()));
        (result is INone).Should().BeTrue();
    }

    [Fact]
    public async Task Map_OnValueTaskOption_WithValueTaskFunction_ShouldReturnMappedSome_WhenSome()
    {
        var optionTask = ValueTask.FromResult(Option.Some(6));
        var result = await optionTask.Map(x => ValueTask.FromResult<string?>(x.ToString()));
        var value = result is ISome<string> s ? s.Value : null;
        value.Should().Be("6");
    }

    [Fact]
    public async Task Map_OnValueTaskOption_WithValueTaskFunction_ShouldReturnNone_WhenNone()
    {
        var optionTask = ValueTask.FromResult<IOption<int>>(Option.None<int>());
        var result = await optionTask.Map(x => ValueTask.FromResult<string?>(x.ToString()));
        (result is INone).Should().BeTrue();
    }
}
