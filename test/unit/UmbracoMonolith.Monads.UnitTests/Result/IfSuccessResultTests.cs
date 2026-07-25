namespace UmbracoMonolith.Monads.UnitTests;

public class IfSuccessResultTests
{
    private static readonly DomainError Error = new("ERR", "fail");

    // --- Result.IfSuccess ---

    [Fact]
    public void IfSuccess_ShouldCallAction_WhenSuccess()
    {
        // Arrange
        IResult result = Result.Success();
        var called = false;

        // Act
        var returned = result.IfSuccess(() =>
        {
            called = true;
        });

        // Assert
        called.Should().BeTrue();
        (returned is ISuccess).Should().BeTrue();
    }

    [Fact]
    public void IfSuccess_ShouldNotCallAction_WhenFailure()
    {
        // Arrange
        IResult result = Result.Failure(Error);
        var called = false;

        // Act
        result.IfSuccess(() =>
        {
            called = true;
        });

        // Assert
        called.Should().BeFalse();
    }

    // --- IResult<T>.IfSuccess ---

    [Fact]
    public void IfSuccess_OnResultOfT_ShouldCallAction_WhenSuccess()
    {
        // Arrange
        IResult<int> result = Result.Success(42);
        var called = false;

        // Act
        var returned = result.IfSuccess(
            (Action)(
                () =>
                {
                    called = true;
                }
            )
        );

        // Assert
        called.Should().BeTrue();
        var value = returned is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(42);
    }

    [Fact]
    public void IfSuccess_OnResultOfT_ShouldCallActionWithValue_WhenSuccess()
    {
        // Arrange
        IResult<int> result = Result.Success(42);
        int? capturedValue = null;

        // Act
        var returned = result.IfSuccess(
            (Action<int>)(
                x =>
                {
                    capturedValue = x;
                }
            )
        );

        // Assert
        capturedValue.Should().Be(42);
        var value = returned is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(42);
    }

    [Fact]
    public void IfSuccess_OnResultOfT_ShouldNotCallActionOnly_WhenFailure()
    {
        // Arrange
        IResult<int> result = Result.Failure<int>(Error);
        var called = false;

        // Act
        var returned = result.IfSuccess(
            (Action)(
                () =>
                {
                    called = true;
                }
            )
        );

        // Assert
        called.Should().BeFalse();
        (returned is IFailure).Should().BeTrue();
    }

    [Fact]
    public void IfSuccess_OnResultOfT_ShouldNotCallActionWithValue_WhenFailure()
    {
        // Arrange
        IResult<int> result = Result.Failure<int>(Error);
        var called = false;

        // Act
        result.IfSuccess(
            (Action<int>)(
                _ =>
                {
                    called = true;
                }
            )
        );

        // Assert
        called.Should().BeFalse();
    }

    [Fact]
    public async Task IfSuccess_OnResultOfT_WithAsyncAction_ShouldNotCallAction_WhenFailure()
    {
        // Arrange
        IResult<int> result = Result.Failure<int>(Error);
        var called = false;

        // Act
        var returned = await result.IfSuccess(
            (Func<Task>)(
                async () =>
                {
                    called = true;
                    await Task.CompletedTask;
                }
            )
        );

        // Assert
        called.Should().BeFalse();
        (returned is IFailure).Should().BeTrue();
    }

    [Fact]
    public async Task IfSuccess_OnResultOfT_WithAsyncValueAction_ShouldNotCallAction_WhenFailure()
    {
        // Arrange
        IResult<int> result = Result.Failure<int>(Error);
        var called = false;

        // Act
        var returned = await result.IfSuccess(
            (Func<int, Task>)(
                async _ =>
                {
                    called = true;
                    await Task.CompletedTask;
                }
            )
        );

        // Assert
        called.Should().BeFalse();
        (returned is IFailure).Should().BeTrue();
    }

    [Fact]
    public async Task IfSuccess_OnResultOfT_WithAsyncAction_ShouldCallAction_WhenSuccess()
    {
        // Arrange
        IResult<int> result = Result.Success(5);
        var called = false;

        // Act
        var returned = await result.IfSuccess(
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
    public async Task IfSuccess_OnResultOfT_WithAsyncValueAction_ShouldCallAction_WhenSuccess()
    {
        // Arrange
        IResult<int> result = Result.Success(8);
        int? capturedValue = null;

        // Act
        var returned = await result.IfSuccess(
            (Func<int, Task>)(
                async x =>
                {
                    capturedValue = x;
                    await Task.CompletedTask;
                }
            )
        );

        // Assert
        capturedValue.Should().Be(8);
        var value = returned is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(8);
    }

    // --- Task<IResult> wrappers ---

    [Fact]
    public async Task IfSuccess_OnTaskResult_ShouldCallAction_WhenSuccess()
    {
        var resultTask = Task.FromResult<IResult>(Result.Success());
        var called = false;
        await resultTask.IfSuccess((Action)(() => called = true));
        called.Should().BeTrue();
    }

    [Fact]
    public async Task IfSuccess_OnTaskResult_ShouldNotCallAction_WhenFailure()
    {
        var resultTask = Task.FromResult<IResult>(Result.Failure(Error));
        var called = false;
        await resultTask.IfSuccess((Action)(() => called = true));
        called.Should().BeFalse();
    }

    [Fact]
    public async Task IfSuccess_OnTaskResult_WithAsyncAction_ShouldCallAction_WhenSuccess()
    {
        var resultTask = Task.FromResult<IResult>(Result.Success());
        var called = false;
        await resultTask.IfSuccess(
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

    // --- Task<IResult<T>> wrappers ---

    [Fact]
    public async Task IfSuccess_OnTaskResultOfT_WithAction_ShouldCallAction_WhenSuccess()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Success<int>(9));
        var called = false;
        await resultTask.IfSuccess((Action)(() => called = true));
        called.Should().BeTrue();
    }

    [Fact]
    public async Task IfSuccess_OnTaskResultOfT_WithValueAction_ShouldCallAction_WhenSuccess()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Success<int>(10));
        int? captured = null;
        await resultTask.IfSuccess((Action<int>)(x => captured = x));
        captured.Should().Be(10);
    }

    [Fact]
    public async Task IfSuccess_OnTaskResultOfT_WithAsyncAction_ShouldCallAction_WhenSuccess()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Success<int>(11));
        var called = false;
        await resultTask.IfSuccess(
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
    public async Task IfSuccess_OnTaskResultOfT_WithAsyncValueAction_ShouldCallAction_WhenSuccess()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Success<int>(12));
        int? captured = null;
        await resultTask.IfSuccess(
            (Func<int, Task>)(
                x =>
                {
                    captured = x;
                    return Task.CompletedTask;
                }
            )
        );
        captured.Should().Be(12);
    }

    // --- IEnumerable<IResult> ---

    [Fact]
    public void IfSuccess_OnEnumerableResult_ShouldCallActionForEachSuccess()
    {
        IResult[] results = [Result.Success(), Result.Failure(Error), Result.Success()];
        var count = 0;
        results.IfSuccess((Action)(() => count++));
        count.Should().Be(2);
    }

    // --- IEnumerable<IResult<T>> ---

    [Fact]
    public void IfSuccess_OnEnumerableResultOfT_WithAction_ShouldCallActionForEachSuccess()
    {
        IResult<int>[] results =
        [
            Result.Success<int>(1),
            Result.Failure<int>(Error),
            Result.Success<int>(3),
        ];
        var count = 0;
        results.IfSuccess((Action)(() => count++));
        count.Should().Be(2);
    }

    [Fact]
    public void IfSuccess_OnEnumerableResultOfT_WithValueAction_ShouldReceiveEachValue()
    {
        IResult<int>[] results =
        [
            Result.Success<int>(1),
            Result.Failure<int>(Error),
            Result.Success<int>(3),
        ];
        var captured = new List<int>();
        results.IfSuccess((Action<int>)(x => captured.Add(x)));
        captured.Should().BeEquivalentTo([1, 3]);
    }

    // --- Task<IEnumerable<IResult>> ---

    [Fact]
    public async Task IfSuccess_OnTaskEnumerableResult_ShouldCallActionForEachSuccess()
    {
        var resultsTask = Task.FromResult<IEnumerable<IResult>>([
            Result.Success(),
            Result.Failure(Error),
            Result.Success(),
        ]);
        var count = 0;
        await resultsTask.IfSuccess((Action)(() => count++));
        count.Should().Be(2);
    }

    // --- Task<IEnumerable<IResult<T>>> ---

    [Fact]
    public async Task IfSuccess_OnTaskEnumerableResultOfT_WithAction_ShouldCallActionForEachSuccess()
    {
        var resultsTask = Task.FromResult<IEnumerable<IResult<int>>>([
            Result.Success<int>(1),
            Result.Failure<int>(Error),
            Result.Success<int>(3),
        ]);
        var count = 0;
        await resultsTask.IfSuccess((Action)(() => count++));
        count.Should().Be(2);
    }

    [Fact]
    public async Task IfSuccess_OnTaskEnumerableResultOfT_WithValueAction_ShouldReceiveEachValue()
    {
        var resultsTask = Task.FromResult<IEnumerable<IResult<int>>>([
            Result.Success<int>(1),
            Result.Failure<int>(Error),
            Result.Success<int>(3),
        ]);
        var captured = new List<int>();
        await resultsTask.IfSuccess((Action<int>)(x => captured.Add(x)));
        captured.Should().BeEquivalentTo([1, 3]);
    }

    // --- ValueTask<IResult> receiver ---

    [Fact]
    public async Task IfSuccess_OnValueTaskResult_WithSyncAction_ShouldCallAction_WhenSuccess()
    {
        var resultTask = ValueTask.FromResult<IResult>(Result.Success());
        var called = false;
        await resultTask.IfSuccess((Action)(() => called = true));
        called.Should().BeTrue();
    }

    [Fact]
    public async Task IfSuccess_OnValueTaskResult_WithSyncAction_ShouldNotCall_WhenFailure()
    {
        var resultTask = ValueTask.FromResult<IResult>(Result.Failure(Error));
        var called = false;
        await resultTask.IfSuccess((Action)(() => called = true));
        called.Should().BeFalse();
    }

    [Fact]
    public async Task IfSuccess_OnValueTaskResult_WithTaskAction_ShouldCallAction_WhenSuccess()
    {
        var resultTask = ValueTask.FromResult<IResult>(Result.Success());
        var called = false;
        await resultTask.IfSuccess(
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
    public async Task IfSuccess_OnValueTaskResult_WithValueTaskAction_ShouldCallAction_WhenSuccess()
    {
        var resultTask = ValueTask.FromResult<IResult>(Result.Success());
        var called = false;
        await resultTask.IfSuccess(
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

    // --- ValueTask<IResult<T>> receiver ---

    [Fact]
    public async Task IfSuccess_OnValueTaskResultOfT_WithSyncAction_ShouldCallAction_WhenSuccess()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Success<int>(5));
        var called = false;
        await resultTask.IfSuccess((Action)(() => called = true));
        called.Should().BeTrue();
    }

    [Fact]
    public async Task IfSuccess_OnValueTaskResultOfT_WithValueAction_ShouldReceiveValue_WhenSuccess()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Success<int>(7));
        var captured = 0;
        await resultTask.IfSuccess((Action<int>)(x => captured = x));
        captured.Should().Be(7);
    }

    [Fact]
    public async Task IfSuccess_OnValueTaskResultOfT_WithTaskAction_ShouldCallAction_WhenSuccess()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Success<int>(9));
        var called = false;
        await resultTask.IfSuccess(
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
    public async Task IfSuccess_OnValueTaskResultOfT_WithValueTaskAction_ShouldCallAction_WhenSuccess()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Success<int>(11));
        var called = false;
        await resultTask.IfSuccess(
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
    public async Task IfSuccess_OnValueTaskResultOfT_WithTaskValueAction_ShouldReceiveValue_WhenSuccess()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Success<int>(13));
        var captured = 0;
        await resultTask.IfSuccess(
            (Func<int, Task>)(
                x =>
                {
                    captured = x;
                    return Task.CompletedTask;
                }
            )
        );
        captured.Should().Be(13);
    }

    [Fact]
    public async Task IfSuccess_OnValueTaskResultOfT_WithValueTaskValueAction_ShouldReceiveValue_WhenSuccess()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Success<int>(15));
        var captured = 0;
        await resultTask.IfSuccess(
            (Func<int, ValueTask>)(
                x =>
                {
                    captured = x;
                    return ValueTask.CompletedTask;
                }
            )
        );
        captured.Should().Be(15);
    }

    // --- Missing: ValueTask actions on sync IResult and IResult<T> ---

    [Fact]
    public async Task IfSuccess_OnResult_WithValueTaskAction_ShouldCallAction_WhenSuccess()
    {
        IResult result = Result.Success();
        var called = false;
        await result.IfSuccess(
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
    public async Task IfSuccess_OnResultOfT_WithValueTaskAction_ShouldCallAction_WhenSuccess()
    {
        IResult<int> result = Result.Success<int>(1);
        var called = false;
        await result.IfSuccess(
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
    public async Task IfSuccess_OnResultOfT_WithValueTaskValueAction_ShouldReceiveValue_WhenSuccess()
    {
        IResult<int> result = Result.Success<int>(7);
        var captured = 0;
        await result.IfSuccess(
            (Func<int, ValueTask>)(
                x =>
                {
                    captured = x;
                    return ValueTask.CompletedTask;
                }
            )
        );
        captured.Should().Be(7);
    }

    // --- Missing: ValueTask actions on Task<IResult> and Task<IResult<T>> receivers ---

    [Fact]
    public async Task IfSuccess_OnTaskResult_WithValueTaskAction_ShouldCallAction_WhenSuccess()
    {
        var resultTask = Task.FromResult<IResult>(Result.Success());
        var called = false;
        await resultTask.IfSuccess(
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
    public async Task IfSuccess_OnTaskResultOfT_WithValueTaskAction_ShouldCallAction_WhenSuccess()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Success<int>(3));
        var called = false;
        await resultTask.IfSuccess(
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
    public async Task IfSuccess_OnTaskResultOfT_WithValueTaskValueAction_ShouldReceiveValue_WhenSuccess()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Success<int>(9));
        var captured = 0;
        await resultTask.IfSuccess(
            (Func<int, ValueTask>)(
                x =>
                {
                    captured = x;
                    return ValueTask.CompletedTask;
                }
            )
        );
        captured.Should().Be(9);
    }

    // --- ValueTask<IEnumerable<IResult>> and ValueTask<IEnumerable<IResult<T>>> receivers ---

    [Fact]
    public async Task IfSuccess_OnValueTaskEnumerableResult_WithAction_ShouldCallForEachSuccess()
    {
        var resultsTask = ValueTask.FromResult<IEnumerable<IResult>>([
            Result.Success(),
            Result.Failure(Error),
            Result.Success(),
        ]);
        var count = 0;
        await resultsTask.IfSuccess((Action)(() => count++));
        count.Should().Be(2);
    }

    [Fact]
    public async Task IfSuccess_OnValueTaskEnumerableResultOfT_WithAction_ShouldCallForEachSuccess()
    {
        var resultsTask = ValueTask.FromResult<IEnumerable<IResult<int>>>([
            Result.Success<int>(1),
            Result.Failure<int>(Error),
            Result.Success<int>(3),
        ]);
        var count = 0;
        await resultsTask.IfSuccess((Action)(() => count++));
        count.Should().Be(2);
    }

    [Fact]
    public async Task IfSuccess_OnValueTaskEnumerableResultOfT_WithValueAction_ShouldReceiveEachValue()
    {
        var resultsTask = ValueTask.FromResult<IEnumerable<IResult<int>>>([
            Result.Success<int>(1),
            Result.Failure<int>(Error),
            Result.Success<int>(3),
        ]);
        var captured = new List<int>();
        await resultsTask.IfSuccess((Action<int>)(x => captured.Add(x)));
        captured.Should().BeEquivalentTo([1, 3]);
    }
}
