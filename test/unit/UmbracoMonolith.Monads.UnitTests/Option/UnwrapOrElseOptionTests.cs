namespace UmbracoMonolith.Monads.UnitTests;

public class UnwrapOrElseOptionTests
{
    [Fact]
    public void UnwrapOrElse_ReturnsValue_WhenSome()
    {
        IOption<int> option = Option.Some(42);

        var value = option.UnwrapOrElse(() => 0);

        value.Should().Be(42);
    }

    [Fact]
    public void UnwrapOrElse_InvokesFactory_WhenNone()
    {
        IOption<int> option = Option.None<int>();
        var invoked = false;

        var value = option.UnwrapOrElse(() =>
        {
            invoked = true;
            return 99;
        });

        invoked.Should().BeTrue();
        value.Should().Be(99);
    }

    [Fact]
    public async Task UnwrapOrElse_Task_ReturnsValue_WhenSome()
    {
        var task = Task.FromResult(Option.Some(7));

        var value = await task.UnwrapOrElse(() => 0);

        value.Should().Be(7);
    }

    [Fact]
    public async Task UnwrapOrElse_Task_InvokesFactory_WhenNone()
    {
        var task = Task.FromResult<IOption<int>>(Option.None<int>());

        var value = await task.UnwrapOrElse(() => 55);

        value.Should().Be(55);
    }

    [Fact]
    public async Task UnwrapOrElse_Task_AsyncFactory_ReturnsValue_WhenSome()
    {
        var task = Task.FromResult(Option.Some(3));

        var value = await task.UnwrapOrElse(() => ValueTask.FromResult(0));

        value.Should().Be(3);
    }

    [Fact]
    public async Task UnwrapOrElse_Task_AsyncFactory_InvokesFactory_WhenNone()
    {
        var task = Task.FromResult<IOption<int>>(Option.None<int>());

        var value = await task.UnwrapOrElse(() => ValueTask.FromResult(77));

        value.Should().Be(77);
    }

    [Fact]
    public async Task UnwrapOrElse_ValueTask_ReturnsValue_WhenSome()
    {
        var task = ValueTask.FromResult(Option.Some(9));

        var value = await task.UnwrapOrElse(() => 0);

        value.Should().Be(9);
    }

    [Fact]
    public async Task UnwrapOrElse_ValueTask_InvokesFactory_WhenNone()
    {
        var task = ValueTask.FromResult<IOption<int>>(Option.None<int>());

        var value = await task.UnwrapOrElse(() => 88);

        value.Should().Be(88);
    }

    [Fact]
    public async Task UnwrapOrElse_ValueTask_AsyncFactory_ReturnsValue_WhenSome()
    {
        var task = ValueTask.FromResult(Option.Some(5));

        var value = await task.UnwrapOrElse(() => ValueTask.FromResult(0));

        value.Should().Be(5);
    }

    [Fact]
    public async Task UnwrapOrElse_ValueTask_AsyncFactory_InvokesFactory_WhenNone()
    {
        var task = ValueTask.FromResult<IOption<int>>(Option.None<int>());

        var value = await task.UnwrapOrElse(() => ValueTask.FromResult(66));

        value.Should().Be(66);
    }
}
