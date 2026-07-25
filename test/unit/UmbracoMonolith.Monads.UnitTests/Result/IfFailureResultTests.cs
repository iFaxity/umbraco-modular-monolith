namespace UmbracoMonolith.Monads.UnitTests;

public class IfFailureResultTests
{
    private static readonly DomainError Error = new("ERR", "fail");

    // --- Result.IfFailure ---

    [Fact]
    public void IfFailure_ShouldCallAction_WhenFailure()
    {
        // Arrange
        IResult result = Result.Failure(Error);
        var called = false;

        // Act
        var returned = result.IfFailure(() =>
        {
            called = true;
        });

        // Assert
        called.Should().BeTrue();
        (returned is IFailure).Should().BeTrue();
    }

    [Fact]
    public void IfFailure_ShouldNotCallAction_WhenSuccess()
    {
        // Arrange
        IResult result = Result.Success();
        var called = false;

        // Act
        result.IfFailure(() =>
        {
            called = true;
        });

        // Assert
        called.Should().BeFalse();
    }

    [Fact]
    public void IfFailure_WithErrorAction_ShouldReceiveError_WhenFailure()
    {
        // Arrange
        IResult result = Result.Failure(Error);
        IError? receivedError = null;

        // Act
        result.IfFailure(
            (Action<IError>)(
                e =>
                {
                    receivedError = e;
                }
            )
        );

        // Assert
        receivedError.Should().Be(Error);
    }

    // --- IResult<T>.IfFailure ---

    [Fact]
    public void IfFailure_OnResultOfT_ShouldCallAction_WhenFailure()
    {
        // Arrange
        IResult<int> result = Result.Failure<int>(Error);
        var called = false;

        // Act
        var returned = result.IfFailure(() =>
        {
            called = true;
        });

        // Assert
        called.Should().BeTrue();
        (returned is IFailure).Should().BeTrue();
    }

    [Fact]
    public void IfFailure_OnResultOfT_ShouldNotCallAction_WhenSuccess()
    {
        // Arrange
        IResult<int> result = Result.Success(42);
        var called = false;

        // Act
        result.IfFailure(() =>
        {
            called = true;
        });

        // Assert
        called.Should().BeFalse();
    }

    [Fact]
    public void IfFailure_OnResultOfT_WithErrorAction_ShouldReceiveError_WhenFailure()
    {
        // Arrange
        IResult<int> result = Result.Failure<int>(Error);
        IError? receivedError = null;

        // Act
        result.IfFailure(
            (Action<IError>)(
                e =>
                {
                    receivedError = e;
                }
            )
        );

        // Assert
        receivedError.Should().Be(Error);
    }

    [Fact]
    public async Task IfFailure_OnResultOfT_WithAsyncAction_ShouldCallAction_WhenFailure()
    {
        // Arrange
        IResult<int> result = Result.Failure<int>(Error);
        var called = false;

        // Act
        var returned = await result.IfFailure(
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
        (returned is IFailure).Should().BeTrue();
    }

    // --- Result.IfFailure async overloads ---

    [Fact]
    public async Task IfFailure_WithAsyncAction_ShouldCallAction_WhenFailure()
    {
        IResult result = Result.Failure(Error);
        var called = false;
        await result.IfFailure(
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
    public async Task IfFailure_WithAsyncErrorAction_ShouldReceiveError_WhenFailure()
    {
        IResult result = Result.Failure(Error);
        IError? received = null;
        await result.IfFailure(
            (Func<IError, Task>)(
                e =>
                {
                    received = e;
                    return Task.CompletedTask;
                }
            )
        );
        received.Should().Be(Error);
    }

    // --- IResult<T>.IfFailure async overloads ---

    [Fact]
    public async Task IfFailure_OnResultOfT_WithAsyncErrorAction_ShouldReceiveError_WhenFailure()
    {
        IResult<int> result = Result.Failure<int>(Error);
        IError? received = null;
        await result.IfFailure(
            (Func<IError, Task>)(
                e =>
                {
                    received = e;
                    return Task.CompletedTask;
                }
            )
        );
        received.Should().Be(Error);
    }

    // --- Task<IResult> wrappers ---

    [Fact]
    public async Task IfFailure_OnTaskResult_ShouldCallAction_WhenFailure()
    {
        var resultTask = Task.FromResult<IResult>(Result.Failure(Error));
        var called = false;
        await resultTask.IfFailure((Action)(() => called = true));
        called.Should().BeTrue();
    }

    [Fact]
    public async Task IfFailure_OnTaskResult_WithErrorAction_ShouldReceiveError_WhenFailure()
    {
        var resultTask = Task.FromResult<IResult>(Result.Failure(Error));
        IError? received = null;
        await resultTask.IfFailure((Action<IError>)(e => received = e));
        received.Should().Be(Error);
    }

    [Fact]
    public async Task IfFailure_OnTaskResult_WithAsyncAction_ShouldCallAction_WhenFailure()
    {
        var resultTask = Task.FromResult<IResult>(Result.Failure(Error));
        var called = false;
        await resultTask.IfFailure(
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
    public async Task IfFailure_OnTaskResult_WithAsyncErrorAction_ShouldReceiveError_WhenFailure()
    {
        var resultTask = Task.FromResult<IResult>(Result.Failure(Error));
        IError? received = null;
        await resultTask.IfFailure(
            (Func<IError, Task>)(
                e =>
                {
                    received = e;
                    return Task.CompletedTask;
                }
            )
        );
        received.Should().Be(Error);
    }

    // --- Task<IResult<T>> wrappers ---

    [Fact]
    public async Task IfFailure_OnTaskResultOfT_ShouldCallAction_WhenFailure()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Failure<int>(Error));
        var called = false;
        await resultTask.IfFailure((Action)(() => called = true));
        called.Should().BeTrue();
    }

    [Fact]
    public async Task IfFailure_OnTaskResultOfT_WithErrorAction_ShouldReceiveError_WhenFailure()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Failure<int>(Error));
        IError? received = null;
        await resultTask.IfFailure((Action<IError>)(e => received = e));
        received.Should().Be(Error);
    }

    [Fact]
    public async Task IfFailure_OnTaskResultOfT_WithAsyncAction_ShouldCallAction_WhenFailure()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Failure<int>(Error));
        var called = false;
        await resultTask.IfFailure(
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
    public async Task IfFailure_OnTaskResultOfT_WithAsyncErrorAction_ShouldReceiveError_WhenFailure()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Failure<int>(Error));
        IError? received = null;
        await resultTask.IfFailure(
            (Func<IError, Task>)(
                e =>
                {
                    received = e;
                    return Task.CompletedTask;
                }
            )
        );
        received.Should().Be(Error);
    }

    // --- IEnumerable<IResult> ---

    [Fact]
    public void IfFailure_OnEnumerableResult_ShouldCallActionForEachFailure()
    {
        IResult[] results = [Result.Success(), Result.Failure(Error), Result.Failure(Error)];
        var count = 0;
        results.IfFailure((Action)(() => count++));
        count.Should().Be(2);
    }

    [Fact]
    public void IfFailure_OnEnumerableResult_WithErrorAction_ShouldReceiveErrorsForFailures()
    {
        IResult[] results = [Result.Success(), Result.Failure(Error)];
        var errors = new List<IError>();
        results.IfFailure((Action<IError>)(e => errors.Add(e)));
        errors.Should().ContainSingle().Which.Should().Be(Error);
    }

    // --- IEnumerable<IResult<T>> ---

    [Fact]
    public void IfFailure_OnEnumerableResultOfT_ShouldCallActionForEachFailure()
    {
        IResult<int>[] results =
        [
            Result.Success<int>(1),
            Result.Failure<int>(Error),
            Result.Failure<int>(Error),
        ];
        var count = 0;
        results.IfFailure((Action)(() => count++));
        count.Should().Be(2);
    }

    [Fact]
    public void IfFailure_OnEnumerableResultOfT_WithErrorAction_ShouldReceiveErrorsForFailures()
    {
        IResult<int>[] results = [Result.Success<int>(1), Result.Failure<int>(Error)];
        var errors = new List<IError>();
        results.IfFailure((Action<IError>)(e => errors.Add(e)));
        errors.Should().ContainSingle().Which.Should().Be(Error);
    }

    // --- Task<IEnumerable<IResult>> ---

    [Fact]
    public async Task IfFailure_OnTaskEnumerableResult_ShouldCallActionForEachFailure()
    {
        var resultsTask = Task.FromResult<IEnumerable<IResult>>([
            Result.Success(),
            Result.Failure(Error),
            Result.Failure(Error),
        ]);
        var count = 0;
        await resultsTask.IfFailure((Action)(() => count++));
        count.Should().Be(2);
    }

    [Fact]
    public async Task IfFailure_OnTaskEnumerableResult_WithErrorAction_ShouldReceiveErrors()
    {
        var resultsTask = Task.FromResult<IEnumerable<IResult>>([
            Result.Success(),
            Result.Failure(Error),
        ]);
        var errors = new List<IError>();
        await resultsTask.IfFailure((Action<IError>)(e => errors.Add(e)));
        errors.Should().ContainSingle().Which.Should().Be(Error);
    }

    // --- Task<IEnumerable<IResult<T>>> ---

    [Fact]
    public async Task IfFailure_OnTaskEnumerableResultOfT_ShouldCallActionForEachFailure()
    {
        var resultsTask = Task.FromResult<IEnumerable<IResult<int>>>([
            Result.Success<int>(1),
            Result.Failure<int>(Error),
            Result.Failure<int>(Error),
        ]);
        var count = 0;
        await resultsTask.IfFailure((Action)(() => count++));
        count.Should().Be(2);
    }

    [Fact]
    public async Task IfFailure_OnTaskEnumerableResultOfT_WithErrorAction_ShouldReceiveErrors()
    {
        var resultsTask = Task.FromResult<IEnumerable<IResult<int>>>([
            Result.Success<int>(1),
            Result.Failure<int>(Error),
        ]);
        var errors = new List<IError>();
        await resultsTask.IfFailure((Action<IError>)(e => errors.Add(e)));
        errors.Should().ContainSingle().Which.Should().Be(Error);
    }

    // --- One-shot generator (materialisation) ---

    [Fact]
    public void IfFailure_OnGeneratorEnumerable_ReturnedSequenceIsReEnumerable()
    {
        // Arrange — a one-shot generator that would be exhausted if not materialised
        static IEnumerable<IResult> Generator()
        {
            yield return Result.Success();
            yield return Result.Failure(Error);
        }

        // Act
        var returned = Generator().IfFailure((Action)(() => { }));

        // Assert — the returned sequence can be enumerated a second time
        returned.Should().HaveCount(2);
        returned.Should().HaveCount(2);
    }

    [Fact]
    public void IfFailure_OnGeneratorEnumerableOfT_ReturnedSequenceIsReEnumerable()
    {
        // Arrange
        static IEnumerable<IResult<int>> Generator()
        {
            yield return Result.Success<int>(1);
            yield return Result.Failure<int>(Error);
        }

        // Act
        var returned = Generator().IfFailure((Action)(() => { }));

        // Assert
        returned.Should().HaveCount(2);
        returned.Should().HaveCount(2);
    }

    // --- ValueTask<IResult> receiver ---

    [Fact]
    public async Task IfFailure_OnValueTaskResult_WithSyncAction_ShouldCallAction_WhenFailure()
    {
        var resultTask = ValueTask.FromResult<IResult>(Result.Failure(Error));
        var called = false;
        await resultTask.IfFailure((Action)(() => called = true));
        called.Should().BeTrue();
    }

    [Fact]
    public async Task IfFailure_OnValueTaskResult_WithSyncAction_ShouldNotCall_WhenSuccess()
    {
        var resultTask = ValueTask.FromResult<IResult>(Result.Success());
        var called = false;
        await resultTask.IfFailure((Action)(() => called = true));
        called.Should().BeFalse();
    }

    [Fact]
    public async Task IfFailure_OnValueTaskResult_WithSyncErrorAction_ShouldReceiveError_WhenFailure()
    {
        var resultTask = ValueTask.FromResult<IResult>(Result.Failure(Error));
        IError? received = null;
        await resultTask.IfFailure((Action<IError>)(e => received = e));
        received.Should().Be(Error);
    }

    [Fact]
    public async Task IfFailure_OnValueTaskResult_WithTaskAction_ShouldCallAction_WhenFailure()
    {
        var resultTask = ValueTask.FromResult<IResult>(Result.Failure(Error));
        var called = false;
        await resultTask.IfFailure(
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
    public async Task IfFailure_OnValueTaskResult_WithValueTaskAction_ShouldCallAction_WhenFailure()
    {
        var resultTask = ValueTask.FromResult<IResult>(Result.Failure(Error));
        var called = false;
        await resultTask.IfFailure(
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
    public async Task IfFailure_OnValueTaskResultOfT_WithSyncAction_ShouldCallAction_WhenFailure()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Failure<int>(Error));
        var called = false;
        await resultTask.IfFailure((Action)(() => called = true));
        called.Should().BeTrue();
    }

    [Fact]
    public async Task IfFailure_OnValueTaskResultOfT_WithSyncErrorAction_ShouldReceiveError_WhenFailure()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Failure<int>(Error));
        IError? received = null;
        await resultTask.IfFailure((Action<IError>)(e => received = e));
        received.Should().Be(Error);
    }

    [Fact]
    public async Task IfFailure_OnValueTaskResultOfT_WithTaskAction_ShouldCallAction_WhenFailure()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Failure<int>(Error));
        var called = false;
        await resultTask.IfFailure(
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
    public async Task IfFailure_OnValueTaskResultOfT_WithValueTaskAction_ShouldCallAction_WhenFailure()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Failure<int>(Error));
        var called = false;
        await resultTask.IfFailure(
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

    // --- Missing: ValueTask error-receiving actions on ValueTask receivers ---

    [Fact]
    public async Task IfFailure_OnValueTaskResult_WithErrorTaskAction_ShouldReceiveError_WhenFailure()
    {
        var resultTask = ValueTask.FromResult<IResult>(Result.Failure(Error));
        IError? received = null;
        await resultTask.IfFailure(
            (Func<IError, Task>)(
                e =>
                {
                    received = e;
                    return Task.CompletedTask;
                }
            )
        );
        received.Should().Be(Error);
    }

    [Fact]
    public async Task IfFailure_OnValueTaskResult_WithErrorValueTaskAction_ShouldReceiveError_WhenFailure()
    {
        var resultTask = ValueTask.FromResult<IResult>(Result.Failure(Error));
        IError? received = null;
        await resultTask.IfFailure(
            (Func<IError, ValueTask>)(
                e =>
                {
                    received = e;
                    return ValueTask.CompletedTask;
                }
            )
        );
        received.Should().Be(Error);
    }

    [Fact]
    public async Task IfFailure_OnValueTaskResultOfT_WithErrorTaskAction_ShouldReceiveError_WhenFailure()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Failure<int>(Error));
        IError? received = null;
        await resultTask.IfFailure(
            (Func<IError, Task>)(
                e =>
                {
                    received = e;
                    return Task.CompletedTask;
                }
            )
        );
        received.Should().Be(Error);
    }

    [Fact]
    public async Task IfFailure_OnValueTaskResultOfT_WithErrorValueTaskAction_ShouldReceiveError_WhenFailure()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Failure<int>(Error));
        IError? received = null;
        await resultTask.IfFailure(
            (Func<IError, ValueTask>)(
                e =>
                {
                    received = e;
                    return ValueTask.CompletedTask;
                }
            )
        );
        received.Should().Be(Error);
    }

    // --- Missing: ValueTask actions on sync IResult and IResult<T> ---

    [Fact]
    public async Task IfFailure_OnResult_WithValueTaskAction_ShouldCallAction_WhenFailure()
    {
        IResult result = Result.Failure(Error);
        var called = false;
        await result.IfFailure(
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
    public async Task IfFailure_OnResult_WithValueTaskErrorAction_ShouldReceiveError_WhenFailure()
    {
        IResult result = Result.Failure(Error);
        IError? received = null;
        await result.IfFailure(
            (Func<IError, ValueTask>)(
                e =>
                {
                    received = e;
                    return ValueTask.CompletedTask;
                }
            )
        );
        received.Should().Be(Error);
    }

    [Fact]
    public async Task IfFailure_OnResultOfT_WithValueTaskAction_ShouldCallAction_WhenFailure()
    {
        IResult<int> result = Result.Failure<int>(Error);
        var called = false;
        await result.IfFailure(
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
    public async Task IfFailure_OnResultOfT_WithValueTaskErrorAction_ShouldReceiveError_WhenFailure()
    {
        IResult<int> result = Result.Failure<int>(Error);
        IError? received = null;
        await result.IfFailure(
            (Func<IError, ValueTask>)(
                e =>
                {
                    received = e;
                    return ValueTask.CompletedTask;
                }
            )
        );
        received.Should().Be(Error);
    }

    // --- Missing: ValueTask actions on Task<IResult> and Task<IResult<T>> receivers ---

    [Fact]
    public async Task IfFailure_OnTaskResult_WithValueTaskAction_ShouldCallAction_WhenFailure()
    {
        var resultTask = Task.FromResult<IResult>(Result.Failure(Error));
        var called = false;
        await resultTask.IfFailure(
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
    public async Task IfFailure_OnTaskResult_WithValueTaskErrorAction_ShouldReceiveError_WhenFailure()
    {
        var resultTask = Task.FromResult<IResult>(Result.Failure(Error));
        IError? received = null;
        await resultTask.IfFailure(
            (Func<IError, ValueTask>)(
                e =>
                {
                    received = e;
                    return ValueTask.CompletedTask;
                }
            )
        );
        received.Should().Be(Error);
    }

    [Fact]
    public async Task IfFailure_OnTaskResultOfT_WithValueTaskAction_ShouldCallAction_WhenFailure()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Failure<int>(Error));
        var called = false;
        await resultTask.IfFailure(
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
    public async Task IfFailure_OnTaskResultOfT_WithValueTaskErrorAction_ShouldReceiveError_WhenFailure()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Failure<int>(Error));
        IError? received = null;
        await resultTask.IfFailure(
            (Func<IError, ValueTask>)(
                e =>
                {
                    received = e;
                    return ValueTask.CompletedTask;
                }
            )
        );
        received.Should().Be(Error);
    }

    // --- ValueTask<IEnumerable<IResult>> and ValueTask<IEnumerable<IResult<T>>> receivers ---

    [Fact]
    public async Task IfFailure_OnValueTaskEnumerableResult_WithAction_ShouldCallForEachFailure()
    {
        var resultsTask = ValueTask.FromResult<IEnumerable<IResult>>([
            Result.Success(),
            Result.Failure(Error),
        ]);
        var count = 0;
        await resultsTask.IfFailure((Action)(() => count++));
        count.Should().Be(1);
    }

    [Fact]
    public async Task IfFailure_OnValueTaskEnumerableResult_WithErrorAction_ShouldReceiveErrors()
    {
        var resultsTask = ValueTask.FromResult<IEnumerable<IResult>>([
            Result.Success(),
            Result.Failure(Error),
        ]);
        var errors = new List<IError>();
        await resultsTask.IfFailure((Action<IError>)(e => errors.Add(e)));
        errors.Should().ContainSingle().Which.Should().Be(Error);
    }

    [Fact]
    public async Task IfFailure_OnValueTaskEnumerableResultOfT_WithAction_ShouldCallForEachFailure()
    {
        var resultsTask = ValueTask.FromResult<IEnumerable<IResult<int>>>([
            Result.Success<int>(1),
            Result.Failure<int>(Error),
        ]);
        var count = 0;
        await resultsTask.IfFailure((Action)(() => count++));
        count.Should().Be(1);
    }

    [Fact]
    public async Task IfFailure_OnValueTaskEnumerableResultOfT_WithErrorAction_ShouldReceiveErrors()
    {
        var resultsTask = ValueTask.FromResult<IEnumerable<IResult<int>>>([
            Result.Success<int>(1),
            Result.Failure<int>(Error),
        ]);
        var errors = new List<IError>();
        await resultsTask.IfFailure((Action<IError>)(e => errors.Add(e)));
        errors.Should().ContainSingle().Which.Should().Be(Error);
    }
}
