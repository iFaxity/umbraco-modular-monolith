namespace UmbracoMonolith.Monads.UnitTests;

public class IfSomeOptionTests
{
    [Fact]
    public void IfSome_ShouldCallActionWithValue_WhenSome()
    {
        IOption<int> option = Option.Some(42);
        int? captured = null;

        option.IfSome(x => captured = x);

        captured.Should().Be(42);
    }

    [Fact]
    public void IfSome_ShouldNotCallAction_WhenNone()
    {
        IOption<int> option = Option.None<int>();
        var actionCalled = false;

        option.IfSome(_ => actionCalled = true);

        actionCalled.Should().BeFalse();
    }

    [Fact]
    public void IfSome_ShouldReturnOptionUnchanged_WhenSome()
    {
        IOption<int> option = Option.Some(5);

        var result = option.IfSome(_ => { });

        var value = result is ISome<int> s ? s.Value : (int?)null;
        value.Should().Be(5);
    }

    [Fact]
    public void IfSome_ShouldReturnOptionUnchanged_WhenNone()
    {
        IOption<int> option = Option.None<int>();

        var result = option.IfSome(_ => { });

        (result is INone).Should().BeTrue();
    }

    [Fact]
    public async Task IfSome_WithAsyncAction_ShouldCallAction_WhenSome()
    {
        IOption<int> option = Option.Some(3);
        int? captured = null;

        await option.IfSome(x =>
        {
            captured = x;
            return Task.CompletedTask;
        });

        captured.Should().Be(3);
    }

    [Fact]
    public async Task IfSome_WithAsyncAction_ShouldNotCallAction_WhenNone()
    {
        IOption<int> option = Option.None<int>();
        var actionCalled = false;

        await option.IfSome(_ =>
        {
            actionCalled = true;
            return Task.CompletedTask;
        });

        actionCalled.Should().BeFalse();
    }

    [Fact]
    public void IfSome_WithParamlessAction_ShouldCallAction_WhenSome()
    {
        IOption<int> option = Option.Some(7);
        var called = false;
        option.IfSome((Action)(() => called = true));
        called.Should().BeTrue();
    }

    [Fact]
    public void IfSome_WithParamlessAction_ShouldNotCallAction_WhenNone()
    {
        IOption<int> option = Option.None<int>();
        var called = false;
        option.IfSome((Action)(() => called = true));
        called.Should().BeFalse();
    }

    [Fact]
    public async Task IfSome_WithParamlessAsyncAction_ShouldCallAction_WhenSome()
    {
        IOption<int> option = Option.Some(7);
        var called = false;
        await option.IfSome(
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
    public async Task IfSome_WithParamlessAsyncAction_ShouldNotCallAction_WhenNone()
    {
        IOption<int> option = Option.None<int>();
        var called = false;
        await option.IfSome(
            (Func<Task>)(
                () =>
                {
                    called = true;
                    return Task.CompletedTask;
                }
            )
        );
        called.Should().BeFalse();
    }

    [Fact]
    public async Task IfSome_OnTaskOption_WithValueAction_ShouldCallAction_WhenSome()
    {
        var optionTask = Task.FromResult<IOption<int>>(Option.Some<int>(4));
        int? captured = null;
        await optionTask.IfSome((Action<int>)(x => captured = x));
        captured.Should().Be(4);
    }

    [Fact]
    public async Task IfSome_OnTaskOption_WithAsyncValueAction_ShouldCallAction_WhenSome()
    {
        var optionTask = Task.FromResult<IOption<int>>(Option.Some<int>(5));
        int? captured = null;
        await optionTask.IfSome(
            (Func<int, Task>)(
                x =>
                {
                    captured = x;
                    return Task.CompletedTask;
                }
            )
        );
        captured.Should().Be(5);
    }

    [Fact]
    public async Task IfSome_OnTaskOption_WithParamlessAction_ShouldCallAction_WhenSome()
    {
        var optionTask = Task.FromResult<IOption<int>>(Option.Some<int>(6));
        var called = false;
        await optionTask.IfSome((Action)(() => called = true));
        called.Should().BeTrue();
    }

    [Fact]
    public async Task IfSome_OnTaskOption_WithParamlessAsyncAction_ShouldCallAction_WhenSome()
    {
        var optionTask = Task.FromResult<IOption<int>>(Option.Some<int>(6));
        var called = false;
        await optionTask.IfSome(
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
    public async Task IfSome_WithValueTaskAction_ShouldCallAction_WhenSome()
    {
        IOption<int> option = Option.Some(8);
        int? captured = null;
        await option.IfSome(
            (Func<int, ValueTask>)(
                x =>
                {
                    captured = x;
                    return ValueTask.CompletedTask;
                }
            )
        );
        captured.Should().Be(8);
    }

    [Fact]
    public async Task IfSome_WithParamlessValueTaskAction_ShouldCallAction_WhenSome()
    {
        IOption<int> option = Option.Some(9);
        var called = false;
        await option.IfSome(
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
    public async Task IfSome_OnTaskOption_WithValueTaskAction_ShouldCallAction_WhenSome()
    {
        var optionTask = Task.FromResult<IOption<int>>(Option.Some<int>(10));
        int? captured = null;
        await optionTask.IfSome(
            (Func<int, ValueTask>)(
                x =>
                {
                    captured = x;
                    return ValueTask.CompletedTask;
                }
            )
        );
        captured.Should().Be(10);
    }

    [Fact]
    public async Task IfSome_OnTaskOption_WithParamlessValueTaskAction_ShouldCallAction_WhenSome()
    {
        var optionTask = Task.FromResult<IOption<int>>(Option.Some<int>(11));
        var called = false;
        await optionTask.IfSome(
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
    public async Task IfSome_OnValueTaskOption_WithValueAction_ShouldCallAction_WhenSome()
    {
        var optionTask = ValueTask.FromResult<IOption<int>>(Option.Some<int>(4));
        int? captured = null;
        await optionTask.IfSome((Action<int>)(x => captured = x));
        captured.Should().Be(4);
    }

    [Fact]
    public async Task IfSome_OnValueTaskOption_WithParamlessAction_ShouldCallAction_WhenSome()
    {
        var optionTask = ValueTask.FromResult<IOption<int>>(Option.Some<int>(5));
        var called = false;
        await optionTask.IfSome((Action)(() => called = true));
        called.Should().BeTrue();
    }

    [Fact]
    public async Task IfSome_OnValueTaskOption_WithTaskValueAction_ShouldCallAction_WhenSome()
    {
        var optionTask = ValueTask.FromResult<IOption<int>>(Option.Some<int>(6));
        int? captured = null;
        await optionTask.IfSome(
            (Func<int, Task>)(
                x =>
                {
                    captured = x;
                    return Task.CompletedTask;
                }
            )
        );
        captured.Should().Be(6);
    }

    [Fact]
    public async Task IfSome_OnValueTaskOption_WithParamlessTaskAction_ShouldCallAction_WhenSome()
    {
        var optionTask = ValueTask.FromResult<IOption<int>>(Option.Some<int>(7));
        var called = false;
        await optionTask.IfSome(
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
    public async Task IfSome_OnValueTaskOption_WithValueTaskValueAction_ShouldCallAction_WhenSome()
    {
        var optionTask = ValueTask.FromResult<IOption<int>>(Option.Some<int>(8));
        int? captured = null;
        await optionTask.IfSome(
            (Func<int, ValueTask>)(
                x =>
                {
                    captured = x;
                    return ValueTask.CompletedTask;
                }
            )
        );
        captured.Should().Be(8);
    }

    [Fact]
    public async Task IfSome_OnValueTaskOption_WithParamlessValueTaskAction_ShouldCallAction_WhenSome()
    {
        var optionTask = ValueTask.FromResult<IOption<int>>(Option.Some<int>(9));
        var called = false;
        await optionTask.IfSome(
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
}
