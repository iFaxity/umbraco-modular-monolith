namespace UmbracoMonolith.Monads.UnitTests;

public class TapOptionTests
{
    [Fact]
    public void Tap_WithParameterlessAction_ShouldCallAction_WhenSome()
    {
        // Arrange
        IOption<int> option = Option.Some(42);
        var called = false;

        // Act
        var returned = option.Tap(() =>
        {
            called = true;
        });

        // Assert
        called.Should().BeTrue();
        var value = returned is ISome<int> s ? s.Value : (int?)null;
        value.Should().Be(42);
    }

    [Fact]
    public void Tap_WithParameterlessAction_ShouldCallAction_WhenNone()
    {
        // Arrange
        IOption<int> option = Option.None<int>();
        var called = false;

        // Act
        var returned = option.Tap(() =>
        {
            called = true;
        });

        // Assert
        called.Should().BeTrue();
        (returned is INone).Should().BeTrue();
    }

    [Fact]
    public void Tap_WithOptionAction_ShouldReceiveOption_WhenSome()
    {
        // Arrange
        IOption<int> option = Option.Some(7);
        IOption<int>? captured = null;

        // Act
        var returned = option.Tap(o =>
        {
            captured = o;
        });

        // Assert
        (captured is ISome<int>)
            .Should()
            .BeTrue();
        var value = returned is ISome<int> s ? s.Value : (int?)null;
        value.Should().Be(7);
    }

    [Fact]
    public void Tap_WithOptionAction_ShouldReceiveNone_WhenNone()
    {
        // Arrange
        IOption<int> option = Option.None<int>();
        IOption<int>? captured = null;

        // Act
        var returned = option.Tap(o =>
        {
            captured = o;
        });

        // Assert
        (captured is INone)
            .Should()
            .BeTrue();
        (returned is INone).Should().BeTrue();
    }

    [Fact]
    public async Task Tap_WithAsyncParameterlessAction_ShouldCallAction()
    {
        // Arrange
        IOption<int> option = Option.Some(3);
        var called = false;

        // Act
        var returned = await option.Tap(
            (Func<Task>)(
                async () =>
                {
                    called = true;
                    await Task.CompletedTask;
                }
            )
        );

        // Assert
        called.Should().BeTrue();
        var value = returned is ISome<int> s ? s.Value : (int?)null;
        value.Should().Be(3);
    }

    [Fact]
    public async Task Tap_WithAsyncOptionAction_ShouldReceiveOption()
    {
        // Arrange
        IOption<int> option = Option.Some(9);
        IOption<int>? captured = null;

        // Act
        var returned = await option.Tap(
            (Func<IOption<int>, Task>)(
                async o =>
                {
                    captured = o;
                    await Task.CompletedTask;
                }
            )
        );

        // Assert
        (captured is ISome<int>)
            .Should()
            .BeTrue();
        var value = returned is ISome<int> s ? s.Value : (int?)null;
        value.Should().Be(9);
    }

    [Fact]
    public async Task Tap_WithValueTaskAction_ShouldCallAction_WhenSome()
    {
        IOption<int> option = Option.Some(11);
        var called = false;
        await option.Tap(
            (Func<ValueTask>)(
                () =>
                {
                    called = true;
                    return ValueTask.CompletedTask;
                }
            )
        );
        called.Should().BeTrue();
    }

    [Fact]
    public async Task Tap_WithOptionValueTaskAction_ShouldReceiveOption()
    {
        IOption<int> option = Option.Some(12);
        IOption<int>? captured = null;
        await option.Tap(
            (Func<IOption<int>, ValueTask>)(
                o =>
                {
                    captured = o;
                    return ValueTask.CompletedTask;
                }
            )
        );
        (captured is ISome<int>).Should().BeTrue();
    }

    [Fact]
    public async Task Tap_OnTaskOption_WithSyncAction_ShouldCallAction()
    {
        var optionTask = Task.FromResult<IOption<int>>(Option.Some<int>(13));
        var called = false;
        await optionTask.Tap((Action)(() => called = true));
        called.Should().BeTrue();
    }

    [Fact]
    public async Task Tap_OnTaskOption_WithOptionSyncAction_ShouldReceiveOption()
    {
        var optionTask = Task.FromResult<IOption<int>>(Option.Some<int>(14));
        IOption<int>? captured = null;
        await optionTask.Tap((Action<IOption<int>>)(o => captured = o));
        (captured is ISome<int>).Should().BeTrue();
    }

    [Fact]
    public async Task Tap_OnTaskOption_WithTaskAction_ShouldCallAction()
    {
        var optionTask = Task.FromResult<IOption<int>>(Option.Some<int>(15));
        var called = false;
        await optionTask.Tap(
            (Func<Task>)(
                () =>
                {
                    called = true;
                    return Task.CompletedTask;
                }
            )
        );
        called.Should().BeTrue();
    }

    [Fact]
    public async Task Tap_OnTaskOption_WithOptionTaskAction_ShouldReceiveOption()
    {
        var optionTask = Task.FromResult<IOption<int>>(Option.Some<int>(16));
        IOption<int>? captured = null;
        await optionTask.Tap(
            (Func<IOption<int>, Task>)(
                o =>
                {
                    captured = o;
                    return Task.CompletedTask;
                }
            )
        );
        (captured is ISome<int>).Should().BeTrue();
    }

    [Fact]
    public async Task Tap_OnTaskOption_WithValueTaskAction_ShouldCallAction()
    {
        var optionTask = Task.FromResult<IOption<int>>(Option.Some<int>(13));
        var called = false;
        await optionTask.Tap(
            (Func<ValueTask>)(
                () =>
                {
                    called = true;
                    return ValueTask.CompletedTask;
                }
            )
        );
        called.Should().BeTrue();
    }

    [Fact]
    public async Task Tap_OnTaskOption_WithOptionValueTaskAction_ShouldReceiveOption()
    {
        var optionTask = Task.FromResult<IOption<int>>(Option.Some<int>(14));
        IOption<int>? captured = null;
        await optionTask.Tap(
            (Func<IOption<int>, ValueTask>)(
                o =>
                {
                    captured = o;
                    return ValueTask.CompletedTask;
                }
            )
        );
        (captured is ISome<int>).Should().BeTrue();
    }

    [Fact]
    public async Task Tap_OnValueTaskOption_WithSyncAction_ShouldCallAction()
    {
        var optionTask = ValueTask.FromResult<IOption<int>>(Option.Some<int>(15));
        var called = false;
        await optionTask.Tap((Action)(() => called = true));
        called.Should().BeTrue();
    }

    [Fact]
    public async Task Tap_OnValueTaskOption_WithOptionSyncAction_ShouldReceiveOption()
    {
        var optionTask = ValueTask.FromResult<IOption<int>>(Option.Some<int>(16));
        IOption<int>? captured = null;
        await optionTask.Tap((Action<IOption<int>>)(o => captured = o));
        (captured is ISome<int>).Should().BeTrue();
    }

    [Fact]
    public async Task Tap_OnValueTaskOption_WithTaskAction_ShouldCallAction()
    {
        var optionTask = ValueTask.FromResult<IOption<int>>(Option.Some<int>(17));
        var called = false;
        await optionTask.Tap(
            (Func<Task>)(
                () =>
                {
                    called = true;
                    return Task.CompletedTask;
                }
            )
        );
        called.Should().BeTrue();
    }

    [Fact]
    public async Task Tap_OnValueTaskOption_WithOptionTaskAction_ShouldReceiveOption()
    {
        var optionTask = ValueTask.FromResult<IOption<int>>(Option.Some<int>(18));
        IOption<int>? captured = null;
        await optionTask.Tap(
            (Func<IOption<int>, Task>)(
                o =>
                {
                    captured = o;
                    return Task.CompletedTask;
                }
            )
        );
        (captured is ISome<int>).Should().BeTrue();
    }

    [Fact]
    public async Task Tap_OnValueTaskOption_WithValueTaskAction_ShouldCallAction()
    {
        var optionTask = ValueTask.FromResult<IOption<int>>(Option.Some<int>(19));
        var called = false;
        await optionTask.Tap(
            (Func<ValueTask>)(
                () =>
                {
                    called = true;
                    return ValueTask.CompletedTask;
                }
            )
        );
        called.Should().BeTrue();
    }

    [Fact]
    public async Task Tap_OnValueTaskOption_WithOptionValueTaskAction_ShouldReceiveOption()
    {
        var optionTask = ValueTask.FromResult<IOption<int>>(Option.Some<int>(20));
        IOption<int>? captured = null;
        await optionTask.Tap(
            (Func<IOption<int>, ValueTask>)(
                o =>
                {
                    captured = o;
                    return ValueTask.CompletedTask;
                }
            )
        );
        (captured is ISome<int>).Should().BeTrue();
    }
}
