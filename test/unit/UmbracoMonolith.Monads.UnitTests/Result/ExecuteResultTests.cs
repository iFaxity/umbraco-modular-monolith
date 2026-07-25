namespace UmbracoMonolith.Monads.UnitTests;

public class ExecuteResultTests
{
    // --- Result.Execute(Action) ---

    [Fact]
    public void Execute_ShouldReturnSuccess_WhenActionDoesNotThrow()
    {
        // Act
        IResult result = Result.Execute(() => { });

        // Assert
        (result is ISuccess)
            .Should()
            .BeTrue();
    }

    [Fact]
    public void Execute_ShouldReturnRuntimeErrorFailure_WhenActionThrows()
    {
        // Arrange
        var exception = new InvalidOperationException("Boom");

        // Act
        IResult result = Result.Execute((Action)(() => throw exception));

        // Assert
        var runtimeError = result is IFailure f ? f.Error as RuntimeError : null;
        runtimeError.Should().NotBeNull();
        runtimeError!.Exception.Should().Be(exception);
    }

    [Fact]
    public void Execute_Static_Sync_ReturnsFailure_WhenNonCancellationExceptionThrown()
    {
        IResult result = Result.Execute(
            (Action)(() => throw new InvalidOperationException("sync boom"))
        );

        var error = result is IFailure f ? f.Error as RuntimeError : null;
        error.Should().NotBeNull();
        error!.Exception.Message.Should().Be("sync boom");
    }

    [Fact]
    public void Execute_Static_Sync_PropagatesCancellation()
    {
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        Action act = () => Result.Execute(cts.Token.ThrowIfCancellationRequested);

        act.Should().Throw<OperationCanceledException>();
    }

    // --- Result.Execute(Func<Task>) ---

    [Fact]
    public async Task Execute_ShouldReturnSuccess_WhenAsyncActionDoesNotThrow()
    {
        // Act
        var result = await Result.Execute((Func<Task>)(() => Task.CompletedTask));

        // Assert
        (result is ISuccess)
            .Should()
            .BeTrue();
    }

    [Fact]
    public async Task Execute_ShouldReturnRuntimeErrorFailure_WhenAsyncActionThrows()
    {
        // Arrange
        var exception = new InvalidOperationException("Async boom");

        // Act
        var result = await Result.Execute((Func<Task>)(() => Task.FromException(exception)));

        // Assert
        var runtimeError = result is IFailure f ? f.Error as RuntimeError : null;
        runtimeError.Should().NotBeNull();
        runtimeError!.Exception.Should().Be(exception);
    }

    [Fact]
    public async Task Execute_Static_Async_ReturnsSuccess_WhenNoException()
    {
        var called = false;

        var result = await Result.Execute(async () =>
        {
            called = true;
            await Task.CompletedTask;
        });

        called.Should().BeTrue();
        (result is ISuccess).Should().BeTrue();
    }

    [Fact]
    public async Task Execute_Static_Async_ReturnsFailure_WhenExceptionThrown()
    {
        var result = await Result.Execute(() =>
            Task.FromException(new InvalidOperationException("boom"))
        );

        var error = result is IFailure f ? f.Error as RuntimeError : null;
        error.Should().NotBeNull();
        error!.Exception.Message.Should().Be("boom");
    }

    [Fact]
    public async Task Execute_Static_Async_PropagatesCancellation()
    {
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        Func<Task> act = () => Result.Execute(() => Task.FromCanceled(cts.Token));

        await act.Should().ThrowAsync<OperationCanceledException>();
    }

    // --- Result.Execute(Func<CancellationToken, Task>, CancellationToken) ---

    [Fact]
    public async Task Execute_Static_WithCancellationToken_PassesTokenToAction()
    {
        CancellationToken passedToken = default;
        using var cts = new CancellationTokenSource();

        var result = await Result.Execute(
            async ct =>
            {
                passedToken = ct;
                await Task.CompletedTask;
            },
            cts.Token
        );

        passedToken.Should().Be(cts.Token);
        (result is ISuccess).Should().BeTrue();
    }

    [Fact]
    public async Task Execute_Static_WithCancellationToken_PropagatesCancellation()
    {
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        Func<Task> act = () => Result.Execute(ct => Task.FromCanceled(ct), cts.Token);

        await act.Should().ThrowAsync<OperationCanceledException>();
    }

    // --- Result.Execute<T>(Func<T>) ---

    [Fact]
    public void Execute_WithFunc_ShouldReturnSuccessWithValue_WhenFunctionDoesNotThrow()
    {
        // Act
        IResult<int> result = Result.Execute((Func<int>)(() => 42));

        // Assert
        var value = result is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(42);
    }

    [Fact]
    public void Execute_WithFunc_ShouldReturnRuntimeErrorFailure_WhenFunctionThrows()
    {
        // Arrange
        var exception = new ArgumentException("Bad arg");

        // Act
        IResult<int> result = Result.Execute((Func<int>)(() => throw exception));

        // Assert
        var runtimeError = result is IFailure f ? f.Error as RuntimeError : null;
        runtimeError.Should().NotBeNull();
        runtimeError!.Exception.Should().Be(exception);
    }

    [Fact]
    public void Execute_Static_Sync_OfT_ReturnsFailure_WhenNonCancellationExceptionThrown()
    {
        IResult<int> result = Result.Execute(
            (Func<int>)(() => throw new InvalidOperationException("sync boom"))
        );

        var error = result is IFailure f ? f.Error as RuntimeError : null;
        error.Should().NotBeNull();
        error!.Exception.Message.Should().Be("sync boom");
    }

    [Fact]
    public void Execute_Static_Sync_OfT_PropagatesCancellation()
    {
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        Action act = () =>
            Result.Execute((Func<int>)(() => throw new OperationCanceledException(cts.Token)));

        act.Should().Throw<OperationCanceledException>();
    }

    // --- Result.Execute<T>(Func<Task<T>>) ---

    [Fact]
    public async Task Execute_WithAsyncFunc_ShouldReturnSuccessWithValue_WhenFunctionDoesNotThrow()
    {
        // Act
        var result = await Result.Execute((Func<Task<string>>)(() => Task.FromResult("ok")));

        // Assert
        var value = result is ISuccess<string> s ? s.Value : null;
        value.Should().Be("ok");
    }

    [Fact]
    public async Task Execute_WithAsyncFunc_ShouldReturnRuntimeErrorFailure_WhenFunctionThrows()
    {
        // Arrange
        var exception = new Exception("Async func boom");

        // Act
        var result = await Result.Execute(
            (Func<Task<string>>)(() => Task.FromException<string>(exception))
        );

        // Assert
        var runtimeError = result is IFailure f ? f.Error as RuntimeError : null;
        runtimeError.Should().NotBeNull();
        runtimeError!.Exception.Should().Be(exception);
    }

    [Fact]
    public async Task Execute_Static_Async_OfT_PropagatesCancellation()
    {
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        Func<Task> act = () => Result.Execute(() => Task.FromCanceled<int>(cts.Token));

        await act.Should().ThrowAsync<OperationCanceledException>();
    }

    // --- Result.Execute<T>(Func<CancellationToken, Task<T>>, CancellationToken) ---

    [Fact]
    public async Task Execute_Static_OfT_WithCancellationToken_ReturnsValue()
    {
        using var cts = new CancellationTokenSource();

        var result = await Result.Execute(
            async ct =>
            {
                await Task.CompletedTask;
                return 42;
            },
            cts.Token
        );

        var value = result is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(42);
    }

    [Fact]
    public async Task Execute_Static_OfT_WithCancellationToken_PropagatesCancellation()
    {
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        Func<Task> act = () => Result.Execute(ct => Task.FromCanceled<int>(ct), cts.Token);

        await act.Should().ThrowAsync<OperationCanceledException>();
    }
}
