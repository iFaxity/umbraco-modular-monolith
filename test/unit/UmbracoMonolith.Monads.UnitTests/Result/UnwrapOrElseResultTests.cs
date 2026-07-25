namespace UmbracoMonolith.Monads.UnitTests;

public class UnwrapOrElseResultTests
{
    private static readonly DomainError Error = new("ERR", "fail");

    [Fact]
    public void UnwrapOrElse_Factory_ReturnsValue_WhenSuccess()
    {
        IResult<int> result = Result.Success<int>(42);

        var value = result.UnwrapOrElse(() => 0);

        value.Should().Be(42);
    }

    [Fact]
    public void UnwrapOrElse_Factory_InvokesFactory_WhenFailure()
    {
        IResult<int> result = Result.Failure<int>(Error);
        var invoked = false;

        var value = result.UnwrapOrElse(() =>
        {
            invoked = true;
            return 99;
        });

        invoked.Should().BeTrue();
        value.Should().Be(99);
    }

    [Fact]
    public void UnwrapOrElse_ErrorFactory_ReturnsValue_WhenSuccess()
    {
        IResult<int> result = Result.Success<int>(5);

        var value = result.UnwrapOrElse(_ => -1);

        value.Should().Be(5);
    }

    [Fact]
    public void UnwrapOrElse_ErrorFactory_ReceivesError_WhenFailure()
    {
        IResult<int> result = Result.Failure<int>(Error);
        IError? captured = null;

        var value = result.UnwrapOrElse(e =>
        {
            captured = e;
            return 7;
        });

        captured.Should().BeSameAs(Error);
        value.Should().Be(7);
    }

    [Fact]
    public async Task UnwrapOrElse_Task_Factory_ReturnsValue_WhenSuccess()
    {
        var task = Task.FromResult<IResult<int>>(Result.Success<int>(3));

        var value = await task.UnwrapOrElse(() => 0);

        value.Should().Be(3);
    }

    [Fact]
    public async Task UnwrapOrElse_Task_Factory_InvokesFactory_WhenFailure()
    {
        var task = Task.FromResult<IResult<int>>(Result.Failure<int>(Error));

        var value = await task.UnwrapOrElse(() => 88);

        value.Should().Be(88);
    }

    [Fact]
    public async Task UnwrapOrElse_Task_ErrorFactory_ReceivesError_WhenFailure()
    {
        var task = Task.FromResult<IResult<int>>(Result.Failure<int>(Error));
        IError? captured = null;

        var value = await task.UnwrapOrElse(e =>
        {
            captured = e;
            return 55;
        });

        captured.Should().BeSameAs(Error);
        value.Should().Be(55);
    }

    [Fact]
    public async Task UnwrapOrElse_Task_AsyncFactory_ReturnsValue_WhenSuccess()
    {
        var task = Task.FromResult<IResult<int>>(Result.Success<int>(11));

        var value = await task.UnwrapOrElse(() => ValueTask.FromResult(0));

        value.Should().Be(11);
    }

    [Fact]
    public async Task UnwrapOrElse_Task_AsyncFactory_InvokesFactory_WhenFailure()
    {
        var task = Task.FromResult<IResult<int>>(Result.Failure<int>(Error));

        var value = await task.UnwrapOrElse(() => ValueTask.FromResult(77));

        value.Should().Be(77);
    }

    [Fact]
    public async Task UnwrapOrElse_Task_AsyncErrorFactory_ReceivesError_WhenFailure()
    {
        var task = Task.FromResult<IResult<int>>(Result.Failure<int>(Error));
        IError? captured = null;

        var value = await task.UnwrapOrElse(e =>
        {
            captured = e;
            return ValueTask.FromResult(33);
        });

        captured.Should().BeSameAs(Error);
        value.Should().Be(33);
    }

    [Fact]
    public async Task UnwrapOrElse_Task_AsyncErrorFactory_ReturnsValue_WhenSuccess()
    {
        var task = Task.FromResult<IResult<int>>(Result.Success<int>(11));
        var called = false;

        var value = await task.UnwrapOrElse(_ =>
        {
            called = true;
            return ValueTask.FromResult(0);
        });

        called.Should().BeFalse();
        value.Should().Be(11);
    }

    [Fact]
    public async Task UnwrapOrElse_ValueTask_AsyncFactory_ReturnsValue_WhenSuccess()
    {
        var task = ValueTask.FromResult<IResult<int>>(Result.Success<int>(9));

        var value = await task.UnwrapOrElse(() => ValueTask.FromResult(0));

        value.Should().Be(9);
    }

    [Fact]
    public async Task UnwrapOrElse_ValueTask_AsyncErrorFactory_ReturnsValue_WhenSuccess()
    {
        var task = ValueTask.FromResult<IResult<int>>(Result.Success<int>(7));
        var called = false;

        var value = await task.UnwrapOrElse(_ =>
        {
            called = true;
            return ValueTask.FromResult(0);
        });

        called.Should().BeFalse();
        value.Should().Be(7);
    }

    [Fact]
    public async Task UnwrapOrElse_ValueTask_Factory_ReturnsValue_WhenSuccess()
    {
        var task = ValueTask.FromResult<IResult<int>>(Result.Success<int>(9));

        var value = await task.UnwrapOrElse(() => 0);

        value.Should().Be(9);
    }

    [Fact]
    public async Task UnwrapOrElse_ValueTask_ErrorFactory_ReceivesError_WhenFailure()
    {
        var task = ValueTask.FromResult<IResult<int>>(Result.Failure<int>(Error));
        IError? captured = null;

        var value = await task.UnwrapOrElse(e =>
        {
            captured = e;
            return 44;
        });

        captured.Should().BeSameAs(Error);
        value.Should().Be(44);
    }

    [Fact]
    public async Task UnwrapOrElse_ValueTask_AsyncFactory_InvokesFactory_WhenFailure()
    {
        var task = ValueTask.FromResult<IResult<int>>(Result.Failure<int>(Error));

        var value = await task.UnwrapOrElse(() => ValueTask.FromResult(66));

        value.Should().Be(66);
    }

    [Fact]
    public async Task UnwrapOrElse_ValueTask_AsyncErrorFactory_ReceivesError_WhenFailure()
    {
        var task = ValueTask.FromResult<IResult<int>>(Result.Failure<int>(Error));
        IError? captured = null;

        var value = await task.UnwrapOrElse(e =>
        {
            captured = e;
            return ValueTask.FromResult(22);
        });

        captured.Should().BeSameAs(Error);
        value.Should().Be(22);
    }
}
