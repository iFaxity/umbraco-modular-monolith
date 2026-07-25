namespace UmbracoMonolith.Monads.UnitTests;

public class IfNoneOptionTests
{
    [Fact]
    public void IfNone_ShouldCallAction_WhenNone()
    {
        IOption<int> option = Option.None<int>();
        var actionCalled = false;

        option.IfNone(() => actionCalled = true);

        actionCalled.Should().BeTrue();
    }

    [Fact]
    public void IfNone_ShouldNotCallAction_WhenSome()
    {
        IOption<int> option = Option.Some(42);
        var actionCalled = false;

        option.IfNone(() => actionCalled = true);

        actionCalled.Should().BeFalse();
    }

    [Fact]
    public void IfNone_ShouldReturnOptionUnchanged_WhenNone()
    {
        IOption<int> option = Option.None<int>();

        var result = option.IfNone(() => { });

        (result is INone).Should().BeTrue();
    }

    [Fact]
    public void IfNone_ShouldReturnOptionUnchanged_WhenSome()
    {
        IOption<int> option = Option.Some(7);

        var result = option.IfNone(() => { });

        var value = result is ISome<int> s ? s.Value : (int?)null;
        value.Should().Be(7);
    }

    [Fact]
    public async Task IfNone_WithAsyncAction_ShouldCallAction_WhenNone()
    {
        IOption<int> option = Option.None<int>();
        var actionCalled = false;

        await option.IfNone(() =>
        {
            actionCalled = true;
            return Task.CompletedTask;
        });

        actionCalled.Should().BeTrue();
    }

    [Fact]
    public async Task IfNone_WithAsyncAction_ShouldNotCallAction_WhenSome()
    {
        IOption<int> option = Option.Some(1);
        var actionCalled = false;

        await option.IfNone(() =>
        {
            actionCalled = true;
            return Task.CompletedTask;
        });

        actionCalled.Should().BeFalse();
    }

    [Fact]
    public async Task IfNone_OnTaskOption_ShouldCallAction_WhenNone()
    {
        var optionTask = Task.FromResult<IOption<int>>(Option.None<int>());
        var called = false;
        await optionTask.IfNone((Action)(() => called = true));
        called.Should().BeTrue();
    }

    [Fact]
    public async Task IfNone_OnTaskOption_WithAsyncAction_ShouldCallAction_WhenNone()
    {
        var optionTask = Task.FromResult<IOption<int>>(Option.None<int>());
        var called = false;
        await optionTask.IfNone(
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
    public async Task IfNone_WithValueTaskAction_ShouldCallAction_WhenNone()
    {
        IOption<int> option = Option.None<int>();
        var called = false;
        await option.IfNone(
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
    public async Task IfNone_WithValueTaskAction_ShouldNotCallAction_WhenSome()
    {
        IOption<int> option = Option.Some(5);
        var called = false;
        await option.IfNone(
            (Func<ValueTask>)(
                () =>
                {
                    called = true;
                    return ValueTask.CompletedTask;
                }
            )
        );
        called.Should().BeFalse();
    }

    [Fact]
    public async Task IfNone_OnTaskOption_WithValueTaskAction_ShouldCallAction_WhenNone()
    {
        var optionTask = Task.FromResult<IOption<int>>(Option.None<int>());
        var called = false;
        await optionTask.IfNone(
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
    public async Task IfNone_OnValueTaskOption_WithSyncAction_ShouldCallAction_WhenNone()
    {
        var optionTask = ValueTask.FromResult<IOption<int>>(Option.None<int>());
        var called = false;
        await optionTask.IfNone((Action)(() => called = true));
        called.Should().BeTrue();
    }

    [Fact]
    public async Task IfNone_OnValueTaskOption_WithTaskAction_ShouldCallAction_WhenNone()
    {
        var optionTask = ValueTask.FromResult<IOption<int>>(Option.None<int>());
        var called = false;
        await optionTask.IfNone(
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
    public async Task IfNone_OnValueTaskOption_WithValueTaskAction_ShouldCallAction_WhenNone()
    {
        var optionTask = ValueTask.FromResult<IOption<int>>(Option.None<int>());
        var called = false;
        await optionTask.IfNone(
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
