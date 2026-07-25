namespace UmbracoMonolith.Monads.UnitTests;

public class AndThenOptionTests
{
    [Fact]
    public void AndThen_ShouldApplyFunctor_WhenSomeAndFunctorReturnsSome()
    {
        // Arrange
        IOption<int> option = Option.Some(5);

        // Act
        var result = option.AndThen(x => (IOption<string>)Option.Some<string>(x.ToString()));

        // Assert
        var value = result is ISome<string> s ? s.Value : null;
        value.Should().Be("5");
    }

    [Fact]
    public void AndThen_ShouldReturnNone_WhenSomeAndFunctorReturnsNone()
    {
        // Arrange
        IOption<int> option = Option.Some(5);

        // Act
        var result = option.AndThen(_ => Option.None<string>());

        // Assert
        (result is INone)
            .Should()
            .BeTrue();
    }

    [Fact]
    public void AndThen_ShouldNotCallFunctor_WhenNone()
    {
        // Arrange
        IOption<int> option = Option.None<int>();
        var functorCalled = false;

        // Act
        option.AndThen(x =>
        {
            functorCalled = true;
            return (IOption<string>)Option.Some<string>(x.ToString());
        });

        // Assert
        functorCalled.Should().BeFalse();
    }

    [Fact]
    public async Task AndThen_WithAsyncFunctor_ShouldApplyFunctor_WhenSome()
    {
        // Arrange
        IOption<int> option = Option.Some(3);

        // Act
        var result = await option.AndThen(x =>
            Task.FromResult<IOption<string>>(Option.Some<string>(x.ToString()))
        );

        // Assert
        var value = result is ISome<string> s ? s.Value : null;
        value.Should().Be("3");
    }

    [Fact]
    public async Task AndThen_WithAsyncFunctor_ShouldReturnNone_WhenNone()
    {
        IOption<int> option = Option.None<int>();
        var result = await option.AndThen(x =>
            Task.FromResult<IOption<string>>(Option.Some<string>(x.ToString()))
        );
        (result is INone).Should().BeTrue();
    }

    [Fact]
    public async Task AndThen_WithValueTaskFunctor_ShouldApplyFunctor_WhenSome()
    {
        IOption<int> option = Option.Some(3);
        var result = await option.AndThen(x =>
            ValueTask.FromResult<IOption<string>>(Option.Some<string>(x.ToString()))
        );
        var value = result is ISome<string> s ? s.Value : null;
        value.Should().Be("3");
    }

    [Fact]
    public async Task AndThen_WithValueTaskFunctor_ShouldReturnNone_WhenNone()
    {
        IOption<int> option = Option.None<int>();
        var result = await option.AndThen(_ =>
            ValueTask.FromResult<IOption<string>>(Option.Some<string>("x"))
        );
        (result is INone).Should().BeTrue();
    }

    [Fact]
    public async Task AndThen_OnTaskOption_WithSyncFunctor_ShouldApplyFunctor_WhenSome()
    {
        var optionTask = Task.FromResult(Option.Some(5));
        var result = await optionTask.AndThen(x =>
            (IOption<string>)Option.Some<string>(x.ToString())
        );
        var value = result is ISome<string> s ? s.Value : null;
        value.Should().Be("5");
    }

    [Fact]
    public async Task AndThen_OnTaskOption_WithSyncFunctor_ShouldReturnNone_WhenNone()
    {
        var optionTask = Task.FromResult<IOption<int>>(Option.None<int>());
        var result = await optionTask.AndThen(x =>
            (IOption<string>)Option.Some<string>(x.ToString())
        );
        (result is INone).Should().BeTrue();
    }

    [Fact]
    public async Task AndThen_OnTaskOption_WithTaskFunctor_ShouldApplyFunctor_WhenSome()
    {
        var optionTask = Task.FromResult(Option.Some(7));
        var result = await optionTask.AndThen(x =>
            Task.FromResult<IOption<string>>(Option.Some<string>(x.ToString()))
        );
        var value = result is ISome<string> s ? s.Value : null;
        value.Should().Be("7");
    }

    [Fact]
    public async Task AndThen_OnTaskOption_WithTaskFunctor_ShouldReturnNone_WhenNone()
    {
        var optionTask = Task.FromResult<IOption<int>>(Option.None<int>());
        var result = await optionTask.AndThen(x =>
            Task.FromResult<IOption<string>>(Option.Some<string>(x.ToString()))
        );
        (result is INone).Should().BeTrue();
    }

    [Fact]
    public async Task AndThen_OnTaskOption_WithValueTaskFunctor_ShouldApplyFunctor_WhenSome()
    {
        var optionTask = Task.FromResult(Option.Some(9));
        var result = await optionTask.AndThen(x =>
            ValueTask.FromResult<IOption<string>>(Option.Some<string>(x.ToString()))
        );
        var value = result is ISome<string> s ? s.Value : null;
        value.Should().Be("9");
    }

    [Fact]
    public async Task AndThen_OnTaskOption_WithValueTaskFunctor_ShouldReturnNone_WhenNone()
    {
        var optionTask = Task.FromResult<IOption<int>>(Option.None<int>());
        var result = await optionTask.AndThen(_ =>
            ValueTask.FromResult<IOption<string>>(Option.Some<string>("x"))
        );
        (result is INone).Should().BeTrue();
    }

    [Fact]
    public async Task AndThen_OnValueTaskOption_WithSyncFunctor_ShouldApplyFunctor_WhenSome()
    {
        var optionTask = ValueTask.FromResult(Option.Some(5));
        var result = await optionTask.AndThen(x =>
            (IOption<string>)Option.Some<string>(x.ToString())
        );
        var value = result is ISome<string> s ? s.Value : null;
        value.Should().Be("5");
    }

    [Fact]
    public async Task AndThen_OnValueTaskOption_WithSyncFunctor_ShouldReturnNone_WhenNone()
    {
        var optionTask = ValueTask.FromResult<IOption<int>>(Option.None<int>());
        var result = await optionTask.AndThen(x =>
            (IOption<string>)Option.Some<string>(x.ToString())
        );
        (result is INone).Should().BeTrue();
    }

    [Fact]
    public async Task AndThen_OnValueTaskOption_WithTaskFunctor_ShouldApplyFunctor_WhenSome()
    {
        var optionTask = ValueTask.FromResult(Option.Some(7));
        var result = await optionTask.AndThen(x =>
            Task.FromResult<IOption<string>>(Option.Some<string>(x.ToString()))
        );
        var value = result is ISome<string> s ? s.Value : null;
        value.Should().Be("7");
    }

    [Fact]
    public async Task AndThen_OnValueTaskOption_WithTaskFunctor_ShouldReturnNone_WhenNone()
    {
        var optionTask = ValueTask.FromResult<IOption<int>>(Option.None<int>());
        var result = await optionTask.AndThen(x =>
            Task.FromResult<IOption<string>>(Option.Some<string>(x.ToString()))
        );
        (result is INone).Should().BeTrue();
    }

    [Fact]
    public async Task AndThen_OnValueTaskOption_WithValueTaskFunctor_ShouldApplyFunctor_WhenSome()
    {
        var optionTask = ValueTask.FromResult(Option.Some(9));
        var result = await optionTask.AndThen(x =>
            ValueTask.FromResult<IOption<string>>(Option.Some<string>(x.ToString()))
        );
        var value = result is ISome<string> s ? s.Value : null;
        value.Should().Be("9");
    }

    [Fact]
    public async Task AndThen_OnValueTaskOption_WithValueTaskFunctor_ShouldReturnNone_WhenNone()
    {
        var optionTask = ValueTask.FromResult<IOption<int>>(Option.None<int>());
        var result = await optionTask.AndThen(_ =>
            ValueTask.FromResult<IOption<string>>(Option.Some<string>("x"))
        );
        (result is INone).Should().BeTrue();
    }
}
