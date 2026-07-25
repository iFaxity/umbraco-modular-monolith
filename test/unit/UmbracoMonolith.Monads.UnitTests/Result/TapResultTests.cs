namespace UmbracoMonolith.Monads.UnitTests;

public class TapResultTests
{
    private static readonly DomainError Error = new("ERR", "fail");

    // --- Result.Tap ---

    [Fact]
    public void Tap_OnResult_WithParameterlessAction_ShouldCallAction_WhenSuccess()
    {
        // Arrange
        IResult result = Result.Success();
        var called = false;

        // Act
        var returned = result.Tap(() =>
        {
            called = true;
        });

        // Assert
        called.Should().BeTrue();
        (returned is ISuccess).Should().BeTrue();
    }

    [Fact]
    public void Tap_OnResult_WithParameterlessAction_ShouldCallAction_WhenFailure()
    {
        // Arrange
        IResult result = Result.Failure(Error);
        var called = false;

        // Act
        var returned = result.Tap(() =>
        {
            called = true;
        });

        // Assert
        called.Should().BeTrue();
        (returned is IFailure).Should().BeTrue();
    }

    [Fact]
    public void Tap_OnResult_WithResultAction_ShouldReceiveResult_WhenSuccess()
    {
        // Arrange
        IResult result = Result.Success();
        IResult? captured = null;

        // Act
        var returned = result.Tap(r =>
        {
            captured = r;
        });

        // Assert
        (captured is ISuccess)
            .Should()
            .BeTrue();
        (returned is ISuccess).Should().BeTrue();
    }

    [Fact]
    public void Tap_OnResult_WithResultAction_ShouldReceiveResult_WhenFailure()
    {
        // Arrange
        IResult result = Result.Failure(Error);
        IResult? captured = null;

        // Act
        result.Tap(r =>
        {
            captured = r;
        });

        // Assert
        (captured is IFailure)
            .Should()
            .BeTrue();
    }

    [Fact]
    public async Task Tap_OnResult_WithAsyncParameterlessAction_ShouldCallAction()
    {
        // Arrange
        IResult result = Result.Success();
        var called = false;

        // Act
        var returned = await result.Tap(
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
        (returned is ISuccess).Should().BeTrue();
    }

    [Fact]
    public async Task Tap_OnResult_WithAsyncResultAction_ShouldReceiveResult()
    {
        // Arrange
        IResult result = Result.Success();
        IResult? captured = null;

        // Act
        var returned = await result.Tap(
            (Func<IResult, Task>)(
                async r =>
                {
                    captured = r;
                    await Task.CompletedTask;
                }
            )
        );

        // Assert
        (captured is ISuccess)
            .Should()
            .BeTrue();
        (returned is ISuccess).Should().BeTrue();
    }

    // --- IResult<T>.Tap ---

    [Fact]
    public void Tap_OnResultOfT_WithParameterlessAction_ShouldCallAction_WhenSuccess()
    {
        // Arrange
        IResult<int> result = Result.Success(42);
        var called = false;

        // Act
        var returned = result.Tap(() =>
        {
            called = true;
        });

        // Assert
        called.Should().BeTrue();
        var value = returned is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(42);
    }

    [Fact]
    public void Tap_OnResultOfT_WithParameterlessAction_ShouldCallAction_WhenFailure()
    {
        // Arrange
        IResult<int> result = Result.Failure<int>(Error);
        var called = false;

        // Act
        result.Tap(() =>
        {
            called = true;
        });

        // Assert
        called.Should().BeTrue();
    }

    [Fact]
    public void Tap_OnResultOfT_WithResultAction_ShouldReceiveResult()
    {
        // Arrange
        IResult<int> result = Result.Success(7);
        IResult<int>? captured = null;

        // Act
        var returned = result.Tap(r =>
        {
            captured = r;
        });

        // Assert
        (captured is ISuccess<int>)
            .Should()
            .BeTrue();
        var value = returned is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(7);
    }

    [Fact]
    public async Task Tap_OnResultOfT_WithAsyncParameterlessAction_ShouldCallAction()
    {
        // Arrange
        IResult<int> result = Result.Success(5);
        var called = false;

        // Act
        var returned = await result.Tap(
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
        var value = returned is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(5);
    }

    [Fact]
    public async Task Tap_OnResultOfT_WithAsyncResultAction_ShouldReceiveResult()
    {
        // Arrange
        IResult<int> result = Result.Success(9);
        IResult<int>? captured = null;

        // Act
        var returned = await result.Tap(
            (Func<IResult<int>, Task>)(
                async r =>
                {
                    captured = r;
                    await Task.CompletedTask;
                }
            )
        );

        // Assert
        (captured is ISuccess<int>)
            .Should()
            .BeTrue();
        var value = returned is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(9);
    }

    // --- Task<IResult>.Tap ---

    [Fact]
    public async Task Tap_OnTaskResult_WithParameterlessAction_ShouldCallAction()
    {
        // Arrange
        var resultTask = Task.FromResult<IResult>(Result.Success());
        var called = false;

        // Act
        var returned = await resultTask.Tap(() =>
        {
            called = true;
        });

        // Assert
        called.Should().BeTrue();
        (returned is ISuccess).Should().BeTrue();
    }

    [Fact]
    public async Task Tap_OnTaskResult_WithResultAction_ShouldReceiveResult()
    {
        // Arrange
        var resultTask = Task.FromResult<IResult>(Result.Failure(Error));
        IResult? captured = null;

        // Act
        await resultTask.Tap(r =>
        {
            captured = r;
        });

        // Assert
        (captured is IFailure)
            .Should()
            .BeTrue();
    }

    [Fact]
    public async Task Tap_OnTaskResult_WithAsyncParameterlessAction_ShouldCallAction()
    {
        // Arrange
        var resultTask = Task.FromResult<IResult>(Result.Success());
        var called = false;

        // Act
        var returned = await resultTask.Tap(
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
        (returned is ISuccess).Should().BeTrue();
    }

    [Fact]
    public async Task Tap_OnTaskResult_WithAsyncResultAction_ShouldReceiveResult()
    {
        // Arrange
        var resultTask = Task.FromResult<IResult>(Result.Success());
        IResult? captured = null;

        // Act
        await resultTask.Tap(
            (Func<IResult, Task>)(
                async r =>
                {
                    captured = r;
                    await Task.CompletedTask;
                }
            )
        );

        // Assert
        (captured is ISuccess)
            .Should()
            .BeTrue();
    }

    // --- Task<IResult<T>>.Tap ---

    [Fact]
    public async Task Tap_OnTaskResultOfT_WithParameterlessAction_ShouldCallAction()
    {
        // Arrange
        var resultTask = Task.FromResult<IResult<int>>(Result.Success<int>(3));
        var called = false;

        // Act
        var returned = await resultTask.Tap(() =>
        {
            called = true;
        });

        // Assert
        called.Should().BeTrue();
        var value = returned is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(3);
    }

    [Fact]
    public async Task Tap_OnTaskResultOfT_WithResultAction_ShouldReceiveResult()
    {
        // Arrange
        var resultTask = Task.FromResult<IResult<int>>(Result.Success<int>(8));
        IResult<int>? captured = null;

        // Act
        await resultTask.Tap(r =>
        {
            captured = r;
        });

        // Assert
        (captured is ISuccess<int>)
            .Should()
            .BeTrue();
    }

    // --- Missing: IResult and IResult<T> with IResult-receiving ValueTask actions (sync receiver) ---

    [Fact]
    public async Task Tap_OnResult_WithValueTaskAction_ShouldCallAction()
    {
        IResult result = Result.Success();
        var called = false;
        await result.Tap(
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
    public async Task Tap_OnResult_WithResultValueTaskAction_ShouldReceiveResult()
    {
        IResult result = Result.Success();
        IResult? captured = null;
        await result.Tap(
            (Func<IResult, ValueTask>)(
                r =>
                {
                    captured = r;
                    return ValueTask.CompletedTask;
                }
            )
        );
        (captured is ISuccess).Should().BeTrue();
    }

    [Fact]
    public async Task Tap_OnResultOfT_WithValueTaskAction_ShouldCallAction()
    {
        IResult<int> result = Result.Success<int>(42);
        var called = false;
        await result.Tap(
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
    public async Task Tap_OnResultOfT_WithResultValueTaskAction_ShouldReceiveResult()
    {
        IResult<int> result = Result.Success<int>(42);
        IResult<int>? captured = null;
        await result.Tap(
            (Func<IResult<int>, ValueTask>)(
                r =>
                {
                    captured = r;
                    return ValueTask.CompletedTask;
                }
            )
        );
        (captured is ISuccess<int>).Should().BeTrue();
    }

    // --- Missing: Task<IResult> with ValueTask and IResult+ValueTask actions ---

    [Fact]
    public async Task Tap_OnTaskResult_WithValueTaskAction_ShouldCallAction()
    {
        var resultTask = Task.FromResult<IResult>(Result.Success());
        var called = false;
        await resultTask.Tap(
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
    public async Task Tap_OnTaskResult_WithResultValueTaskAction_ShouldReceiveResult()
    {
        var resultTask = Task.FromResult<IResult>(Result.Success());
        IResult? captured = null;
        await resultTask.Tap(
            (Func<IResult, ValueTask>)(
                r =>
                {
                    captured = r;
                    return ValueTask.CompletedTask;
                }
            )
        );
        (captured is ISuccess).Should().BeTrue();
    }

    // --- Missing: Task<IResult<T>> with all 4 action types ---

    [Fact]
    public async Task Tap_OnTaskResultOfT_WithSyncAction_ShouldCallAction()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Success<int>(3));
        var called = false;
        await resultTask.Tap((Action)(() => called = true));
        called.Should().BeTrue();
    }

    [Fact]
    public async Task Tap_OnTaskResultOfT_WithResultSyncAction_ShouldReceiveResult()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Success<int>(4));
        IResult<int>? captured = null;
        await resultTask.Tap((Action<IResult<int>>)(r => captured = r));
        (captured is ISuccess<int>).Should().BeTrue();
    }

    [Fact]
    public async Task Tap_OnTaskResultOfT_WithTaskAction_ShouldCallAction()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Success<int>(5));
        var called = false;
        await resultTask.Tap(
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
    public async Task Tap_OnTaskResultOfT_WithResultTaskAction_ShouldReceiveResult()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Success<int>(6));
        IResult<int>? captured = null;
        await resultTask.Tap(
            (Func<IResult<int>, Task>)(
                r =>
                {
                    captured = r;
                    return Task.CompletedTask;
                }
            )
        );
        (captured is ISuccess<int>).Should().BeTrue();
    }

    [Fact]
    public async Task Tap_OnTaskResultOfT_WithValueTaskAction_ShouldCallAction()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Success<int>(5));
        var called = false;
        await resultTask.Tap(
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
    public async Task Tap_OnTaskResultOfT_WithResultValueTaskAction_ShouldReceiveResult()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Success<int>(6));
        IResult<int>? captured = null;
        await resultTask.Tap(
            (Func<IResult<int>, ValueTask>)(
                r =>
                {
                    captured = r;
                    return ValueTask.CompletedTask;
                }
            )
        );
        (captured is ISuccess<int>).Should().BeTrue();
    }

    // --- ValueTask<IResult> receiver ---

    [Fact]
    public async Task Tap_OnValueTaskResult_WithSyncAction_ShouldCallAction()
    {
        var resultTask = ValueTask.FromResult<IResult>(Result.Success());
        var called = false;
        await resultTask.Tap((Action)(() => called = true));
        called.Should().BeTrue();
    }

    [Fact]
    public async Task Tap_OnValueTaskResult_WithResultAction_ShouldReceiveResult()
    {
        var resultTask = ValueTask.FromResult<IResult>(Result.Success());
        IResult? captured = null;
        await resultTask.Tap((Action<IResult>)(r => captured = r));
        (captured is ISuccess).Should().BeTrue();
    }

    [Fact]
    public async Task Tap_OnValueTaskResult_WithTaskAction_ShouldCallAction()
    {
        var resultTask = ValueTask.FromResult<IResult>(Result.Success());
        var called = false;
        await resultTask.Tap(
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
    public async Task Tap_OnValueTaskResult_WithResultTaskAction_ShouldReceiveResult()
    {
        var resultTask = ValueTask.FromResult<IResult>(Result.Success());
        IResult? captured = null;
        await resultTask.Tap(
            (Func<IResult, Task>)(
                r =>
                {
                    captured = r;
                    return Task.CompletedTask;
                }
            )
        );
        (captured is ISuccess).Should().BeTrue();
    }

    [Fact]
    public async Task Tap_OnValueTaskResult_WithValueTaskAction_ShouldCallAction()
    {
        var resultTask = ValueTask.FromResult<IResult>(Result.Success());
        var called = false;
        await resultTask.Tap(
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
    public async Task Tap_OnValueTaskResult_WithResultValueTaskAction_ShouldReceiveResult()
    {
        var resultTask = ValueTask.FromResult<IResult>(Result.Success());
        IResult? captured = null;
        await resultTask.Tap(
            (Func<IResult, ValueTask>)(
                r =>
                {
                    captured = r;
                    return ValueTask.CompletedTask;
                }
            )
        );
        (captured is ISuccess).Should().BeTrue();
    }

    // --- ValueTask<IResult<T>> receiver ---

    [Fact]
    public async Task Tap_OnValueTaskResultOfT_WithSyncAction_ShouldCallAction()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Success<int>(5));
        var called = false;
        await resultTask.Tap((Action)(() => called = true));
        called.Should().BeTrue();
    }

    [Fact]
    public async Task Tap_OnValueTaskResultOfT_WithResultAction_ShouldReceiveResult()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Success<int>(6));
        IResult<int>? captured = null;
        await resultTask.Tap((Action<IResult<int>>)(r => captured = r));
        (captured is ISuccess<int>).Should().BeTrue();
    }

    [Fact]
    public async Task Tap_OnValueTaskResultOfT_WithTaskAction_ShouldCallAction()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Success<int>(7));
        var called = false;
        await resultTask.Tap(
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
    public async Task Tap_OnValueTaskResultOfT_WithResultTaskAction_ShouldReceiveResult()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Success<int>(7));
        IResult<int>? captured = null;
        await resultTask.Tap(
            (Func<IResult<int>, Task>)(
                r =>
                {
                    captured = r;
                    return Task.CompletedTask;
                }
            )
        );
        (captured is ISuccess<int>).Should().BeTrue();
    }

    [Fact]
    public async Task Tap_OnValueTaskResultOfT_WithValueTaskAction_ShouldCallAction()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Success<int>(8));
        var called = false;
        await resultTask.Tap(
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
    public async Task Tap_OnValueTaskResultOfT_WithResultValueTaskAction_ShouldReceiveResult()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Success<int>(9));
        IResult<int>? captured = null;
        await resultTask.Tap(
            (Func<IResult<int>, ValueTask>)(
                r =>
                {
                    captured = r;
                    return ValueTask.CompletedTask;
                }
            )
        );
        (captured is ISuccess<int>).Should().BeTrue();
    }
}
