namespace UmbracoMonolith.Monads.UnitTests;

public class OrElseResultTests
{
    private static readonly DomainError Error = new("ERR", "fail");

    // --- Result.OrElse ---

    [Fact]
    public void OrElse_ShouldNotCallFunctor_WhenSuccess()
    {
        // Arrange
        IResult result = Result.Success();
        var called = false;

        // Act
        var returned = result.OrElse(() =>
        {
            called = true;
            return Result.Failure(Error);
        });

        // Assert
        called.Should().BeFalse();
        (returned is ISuccess).Should().BeTrue();
    }

    [Fact]
    public void OrElse_ShouldCallFunctor_WhenFailure()
    {
        // Arrange
        IResult result = Result.Failure(Error);

        // Act
        var returned = result.OrElse(() => Result.Success());

        // Assert
        (returned is ISuccess)
            .Should()
            .BeTrue();
    }

    [Fact]
    public void OrElse_WithErrorFunctor_ShouldReceiveError_WhenFailure()
    {
        // Arrange
        IResult result = Result.Failure(Error);
        IError? receivedError = null;

        // Act
        result.OrElse(e =>
        {
            receivedError = e;
            return Result.Success();
        });

        // Assert
        receivedError.Should().Be(Error);
    }

    [Fact]
    public async Task OrElse_WithAsyncFunctor_ShouldCallFunctor_WhenFailure()
    {
        // Arrange
        IResult result = Result.Failure(Error);

        // Act
        var returned = await result.OrElse(() => Task.FromResult<IResult>(Result.Success()));

        // Assert
        (returned is ISuccess)
            .Should()
            .BeTrue();
    }

    // --- IResult<T>.OrElse ---

    [Fact]
    public void OrElse_OnResultOfT_ShouldNotCallFunctor_WhenSuccess()
    {
        // Arrange
        IResult<int> result = Result.Success(5);
        var called = false;

        // Act
        var returned = result.OrElse(() =>
        {
            called = true;
            return Result.Failure<int>(Error);
        });

        // Assert
        called.Should().BeFalse();
        var value = returned is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(5);
    }

    [Fact]
    public void OrElse_OnResultOfT_ShouldCallFunctor_WhenFailure()
    {
        // Arrange
        IResult<int> result = Result.Failure<int>(Error);

        // Act
        var returned = result.OrElse(() => Result.Success<int>(99));

        // Assert
        var value = returned is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(99);
    }

    [Fact]
    public void OrElse_OnResultOfT_WithErrorFunctor_ShouldReceiveError_WhenFailure()
    {
        // Arrange
        IResult<int> result = Result.Failure<int>(Error);
        IError? receivedError = null;

        // Act
        result.OrElse(e =>
        {
            receivedError = e;
            return Result.Success<int>(0);
        });

        // Assert
        receivedError.Should().Be(Error);
    }

    [Fact]
    public async Task OrElse_OnResultOfT_WithAsyncFunctor_ShouldCallFunctor_WhenFailure()
    {
        // Arrange
        IResult<int> result = Result.Failure<int>(Error);

        // Act
        var returned = await result.OrElse(() =>
            Task.FromResult<IResult<int>>(Result.Success<int>(42))
        );

        // Assert
        var value = returned is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(42);
    }

    // --- Success-path coverage for error-functor and async overloads ---

    [Fact]
    public void OrElse_WithErrorFunctor_ShouldNotCallFunctor_WhenSuccess()
    {
        IResult result = Result.Success();
        var called = false;
        var returned = result.OrElse(e =>
        {
            called = true;
            return Result.Failure(Error);
        });
        called.Should().BeFalse();
        (returned is ISuccess).Should().BeTrue();
    }

    [Fact]
    public async Task OrElse_WithAsyncFunctor_ShouldNotCallFunctor_WhenSuccess()
    {
        IResult result = Result.Success();
        var called = false;
        var returned = await result.OrElse(() =>
        {
            called = true;
            return Task.FromResult<IResult>(Result.Failure(Error));
        });
        called.Should().BeFalse();
        (returned is ISuccess).Should().BeTrue();
    }

    [Fact]
    public async Task OrElse_WithAsyncErrorFunctor_ShouldNotCallFunctor_WhenSuccess()
    {
        IResult result = Result.Success();
        var called = false;
        await result.OrElse(e =>
        {
            called = true;
            return Task.FromResult<IResult>(Result.Failure(Error));
        });
        called.Should().BeFalse();
    }

    [Fact]
    public void OrElse_OnResultOfT_WithErrorFunctor_ShouldNotCallFunctor_WhenSuccess()
    {
        IResult<int> result = Result.Success(5);
        var called = false;
        result.OrElse(e =>
        {
            called = true;
            return Result.Failure<int>(Error);
        });
        called.Should().BeFalse();
    }

    [Fact]
    public async Task OrElse_OnResultOfT_WithAsyncFunctor_ShouldNotCallFunctor_WhenSuccess()
    {
        IResult<int> result = Result.Success(5);
        var called = false;
        await result.OrElse(() =>
        {
            called = true;
            return Task.FromResult<IResult<int>>(Result.Failure<int>(Error));
        });
        called.Should().BeFalse();
    }

    [Fact]
    public async Task OrElse_OnResultOfT_WithAsyncErrorFunctor_ShouldNotCallFunctor_WhenSuccess()
    {
        IResult<int> result = Result.Success(5);
        var called = false;
        await result.OrElse(e =>
        {
            called = true;
            return Task.FromResult<IResult<int>>(Result.Failure<int>(Error));
        });
        called.Should().BeFalse();
    }

    // --- Missing async with-error overloads ---

    [Fact]
    public async Task OrElse_WithAsyncErrorFunctor_ShouldReceiveError_WhenFailure()
    {
        IResult result = Result.Failure(Error);
        IError? received = null;
        await result.OrElse(e =>
        {
            received = e;
            return Task.FromResult<IResult>(Result.Success());
        });
        received.Should().Be(Error);
    }

    [Fact]
    public async Task OrElse_OnResultOfT_WithAsyncErrorFunctor_ShouldReceiveError_WhenFailure()
    {
        IResult<int> result = Result.Failure<int>(Error);
        IError? received = null;
        await result.OrElse(e =>
        {
            received = e;
            return Task.FromResult<IResult<int>>(Result.Success<int>(0));
        });
        received.Should().Be(Error);
    }

    // --- Task<IResult> wrappers ---

    [Fact]
    public async Task OrElse_OnTaskResult_ShouldCallFunctor_WhenFailure()
    {
        var resultTask = Task.FromResult<IResult>(Result.Failure(Error));
        var returned = await resultTask.OrElse(() => Result.Success());
        (returned is ISuccess).Should().BeTrue();
    }

    [Fact]
    public async Task OrElse_OnTaskResult_ShouldNotCallFunctor_WhenSuccess()
    {
        var resultTask = Task.FromResult<IResult>(Result.Success());
        var called = false;
        await resultTask.OrElse(() =>
        {
            called = true;
            return Result.Failure(Error);
        });
        called.Should().BeFalse();
    }

    [Fact]
    public async Task OrElse_OnTaskResult_WithErrorFunctor_ShouldReceiveError_WhenFailure()
    {
        var resultTask = Task.FromResult<IResult>(Result.Failure(Error));
        IError? received = null;
        await resultTask.OrElse(e =>
        {
            received = e;
            return Result.Success();
        });
        received.Should().Be(Error);
    }

    [Fact]
    public async Task OrElse_OnTaskResult_WithAsyncFunctor_ShouldCallFunctor_WhenFailure()
    {
        var resultTask = Task.FromResult<IResult>(Result.Failure(Error));
        var returned = await resultTask.OrElse(() => Task.FromResult<IResult>(Result.Success()));
        (returned is ISuccess).Should().BeTrue();
    }

    [Fact]
    public async Task OrElse_OnTaskResult_WithAsyncErrorFunctor_ShouldReceiveError_WhenFailure()
    {
        var resultTask = Task.FromResult<IResult>(Result.Failure(Error));
        IError? received = null;
        await resultTask.OrElse(e =>
        {
            received = e;
            return Task.FromResult<IResult>(Result.Success());
        });
        received.Should().Be(Error);
    }

    // --- Task<IResult<T>> wrappers ---

    [Fact]
    public async Task OrElse_OnTaskResultOfT_ShouldCallFunctor_WhenFailure()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Failure<int>(Error));
        var returned = await resultTask.OrElse(() => Result.Success<int>(99));
        var value = returned is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(99);
    }

    [Fact]
    public async Task OrElse_OnTaskResultOfT_WithErrorFunctor_ShouldReceiveError_WhenFailure()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Failure<int>(Error));
        IError? received = null;
        await resultTask.OrElse(e =>
        {
            received = e;
            return Result.Success<int>(0);
        });
        received.Should().Be(Error);
    }

    [Fact]
    public async Task OrElse_OnTaskResultOfT_WithAsyncFunctor_ShouldCallFunctor_WhenFailure()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Failure<int>(Error));
        var returned = await resultTask.OrElse(() =>
            Task.FromResult<IResult<int>>(Result.Success<int>(77))
        );
        var value = returned is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(77);
    }

    [Fact]
    public async Task OrElse_OnTaskResultOfT_WithAsyncErrorFunctor_ShouldReceiveError_WhenFailure()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Failure<int>(Error));
        IError? received = null;
        await resultTask.OrElse(e =>
        {
            received = e;
            return Task.FromResult<IResult<int>>(Result.Success<int>(0));
        });
        received.Should().Be(Error);
    }

    // --- Missing: Task<IResult> and Task<IResult<T>> with ValueTask and error functors ---

    [Fact]
    public async Task OrElse_OnTaskResult_WithValueTaskFunctor_ShouldReturnOther_WhenFailure()
    {
        var resultTask = Task.FromResult<IResult>(Result.Failure(Error));
        var returned = await resultTask.OrElse(() =>
            ValueTask.FromResult<IResult>(Result.Success())
        );
        (returned is ISuccess).Should().BeTrue();
    }

    [Fact]
    public async Task OrElse_OnTaskResult_WithValueTaskErrorFunctor_ShouldReceiveError_WhenFailure()
    {
        var resultTask = Task.FromResult<IResult>(Result.Failure(Error));
        IError? received = null;
        await resultTask.OrElse(
            (Func<IError, ValueTask<IResult>>)(
                e =>
                {
                    received = e;
                    return ValueTask.FromResult<IResult>(Result.Success());
                }
            )
        );
        received.Should().Be(Error);
    }

    [Fact]
    public async Task OrElse_OnTaskResultOfT_WithValueTaskFunctor_ShouldReturnOther_WhenFailure()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Failure<int>(Error));
        var returned = await resultTask.OrElse(() =>
            ValueTask.FromResult<IResult<int>>(Result.Success<int>(88))
        );
        var value = returned is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(88);
    }

    [Fact]
    public async Task OrElse_OnTaskResultOfT_WithValueTaskErrorFunctor_ShouldReceiveError_WhenFailure()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Failure<int>(Error));
        IError? received = null;
        await resultTask.OrElse(
            (Func<IError, ValueTask<IResult<int>>>)(
                e =>
                {
                    received = e;
                    return ValueTask.FromResult<IResult<int>>(Result.Success<int>(0));
                }
            )
        );
        received.Should().Be(Error);
    }

    // --- ValueTask<IResult> receiver ---

    [Fact]
    public async Task OrElse_OnValueTaskResult_WithSyncFunctor_ShouldReturnOther_WhenFailure()
    {
        var resultTask = ValueTask.FromResult<IResult>(Result.Failure(Error));
        var returned = await resultTask.OrElse(() => Result.Success());
        (returned is ISuccess).Should().BeTrue();
    }

    [Fact]
    public async Task OrElse_OnValueTaskResult_WithSyncFunctor_ShouldReturnSelf_WhenSuccess()
    {
        var resultTask = ValueTask.FromResult<IResult>(Result.Success());
        var called = false;
        var returned = await resultTask.OrElse(() =>
        {
            called = true;
            return Result.Failure(Error);
        });
        called.Should().BeFalse();
        (returned is ISuccess).Should().BeTrue();
    }

    [Fact]
    public async Task OrElse_OnValueTaskResult_WithSyncErrorFunctor_ShouldReceiveError_WhenFailure()
    {
        var resultTask = ValueTask.FromResult<IResult>(Result.Failure(Error));
        IError? received = null;
        await resultTask.OrElse(e =>
        {
            received = e;
            return Result.Success();
        });
        received.Should().Be(Error);
    }

    [Fact]
    public async Task OrElse_OnValueTaskResult_WithTaskFunctor_ShouldReturnOther_WhenFailure()
    {
        var resultTask = ValueTask.FromResult<IResult>(Result.Failure(Error));
        var returned = await resultTask.OrElse(() => Task.FromResult<IResult>(Result.Success()));
        (returned is ISuccess).Should().BeTrue();
    }

    [Fact]
    public async Task OrElse_OnValueTaskResult_WithValueTaskFunctor_ShouldReturnOther_WhenFailure()
    {
        var resultTask = ValueTask.FromResult<IResult>(Result.Failure(Error));
        var returned = await resultTask.OrElse(() =>
            ValueTask.FromResult<IResult>(Result.Success())
        );
        (returned is ISuccess).Should().BeTrue();
    }

    // --- ValueTask<IResult<T>> receiver ---

    [Fact]
    public async Task OrElse_OnValueTaskResultOfT_WithSyncFunctor_ShouldReturnOther_WhenFailure()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Failure<int>(Error));
        var returned = await resultTask.OrElse(() => Result.Success<int>(55));
        var value = returned is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(55);
    }

    [Fact]
    public async Task OrElse_OnValueTaskResultOfT_WithSyncErrorFunctor_ShouldReceiveError_WhenFailure()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Failure<int>(Error));
        IError? received = null;
        await resultTask.OrElse(e =>
        {
            received = e;
            return Result.Success<int>(0);
        });
        received.Should().Be(Error);
    }

    [Fact]
    public async Task OrElse_OnValueTaskResultOfT_WithTaskFunctor_ShouldReturnOther_WhenFailure()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Failure<int>(Error));
        var returned = await resultTask.OrElse(() =>
            Task.FromResult<IResult<int>>(Result.Success<int>(66))
        );
        var value = returned is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(66);
    }

    [Fact]
    public async Task OrElse_OnValueTaskResultOfT_WithValueTaskFunctor_ShouldReturnOther_WhenFailure()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Failure<int>(Error));
        var returned = await resultTask.OrElse(() =>
            ValueTask.FromResult<IResult<int>>(Result.Success<int>(77))
        );
        var value = returned is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(77);
    }

    // --- Missing: Success paths for ValueTask functor overloads on direct IResult/IResult<T> ---

    [Fact]
    public async Task OrElse_OnResult_WithValueTaskFunctor_ShouldNotCallFunctor_WhenSuccess()
    {
        IResult result = Result.Success();
        var called = false;
        var returned = await result.OrElse(() =>
        {
            called = true;
            return ValueTask.FromResult<IResult>(Result.Failure(Error));
        });
        called.Should().BeFalse();
        (returned is ISuccess).Should().BeTrue();
    }

    [Fact]
    public async Task OrElse_OnResult_WithValueTaskFunctor_ShouldCallFunctor_WhenFailure()
    {
        IResult result = Result.Failure(Error);
        var returned = await result.OrElse(() => ValueTask.FromResult<IResult>(Result.Success()));
        (returned is ISuccess).Should().BeTrue();
    }

    [Fact]
    public async Task OrElse_OnResult_WithErrorValueTaskFunctor_ShouldNotCallFunctor_WhenSuccess()
    {
        IResult result = Result.Success();
        var called = false;
        var returned = await result.OrElse(e =>
        {
            called = true;
            return ValueTask.FromResult<IResult>(Result.Failure(e));
        });
        called.Should().BeFalse();
        (returned is ISuccess).Should().BeTrue();
    }

    [Fact]
    public async Task OrElse_OnResult_WithErrorValueTaskFunctor_ShouldCallFunctorWithError_WhenFailure()
    {
        IResult result = Result.Failure(Error);
        IError? received = null;
        var returned = await result.OrElse(e =>
        {
            received = e;
            return ValueTask.FromResult<IResult>(Result.Success());
        });
        received.Should().Be(Error);
        (returned is ISuccess).Should().BeTrue();
    }

    [Fact]
    public async Task OrElse_OnResultOfT_WithValueTaskFunctor_ShouldNotCallFunctor_WhenSuccess()
    {
        IResult<int> result = Result.Success(42);
        var called = false;
        var returned = await result.OrElse(() =>
        {
            called = true;
            return ValueTask.FromResult<IResult<int>>(Result.Failure<int>(Error));
        });
        called.Should().BeFalse();
        var value = returned is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(42);
    }

    [Fact]
    public async Task OrElse_OnResultOfT_WithValueTaskFunctor_ShouldCallFunctor_WhenFailure()
    {
        IResult<int> result = Result.Failure<int>(Error);
        var returned = await result.OrElse(() =>
            ValueTask.FromResult<IResult<int>>(Result.Success<int>(99))
        );
        var value = returned is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(99);
    }

    [Fact]
    public async Task OrElse_OnResultOfT_WithErrorValueTaskFunctor_ShouldNotCallFunctor_WhenSuccess()
    {
        IResult<int> result = Result.Success(5);
        var called = false;
        var returned = await result.OrElse(e =>
        {
            called = true;
            return ValueTask.FromResult<IResult<int>>(Result.Failure<int>(e));
        });
        called.Should().BeFalse();
        var value = returned is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(5);
    }

    [Fact]
    public async Task OrElse_OnResultOfT_WithErrorValueTaskFunctor_ShouldCallFunctorWithError_WhenFailure()
    {
        IResult<int> result = Result.Failure<int>(Error);
        IError? received = null;
        var returned = await result.OrElse(e =>
        {
            received = e;
            return ValueTask.FromResult<IResult<int>>(Result.Success<int>(0));
        });
        received.Should().Be(Error);
        (returned is ISuccess<int>).Should().BeTrue();
    }

    // --- Missing: ValueTask receiver with error (IError) functors ---

    [Fact]
    public async Task OrElse_OnValueTaskResult_WithErrorTaskFunctor_ShouldReceiveError_WhenFailure()
    {
        var resultTask = ValueTask.FromResult<IResult>(Result.Failure(Error));
        IError? received = null;
        await resultTask.OrElse(
            (Func<IError, Task<IResult>>)(
                e =>
                {
                    received = e;
                    return Task.FromResult<IResult>(Result.Success());
                }
            )
        );
        received.Should().Be(Error);
    }

    [Fact]
    public async Task OrElse_OnValueTaskResult_WithErrorValueTaskFunctor_ShouldReceiveError_WhenFailure()
    {
        var resultTask = ValueTask.FromResult<IResult>(Result.Failure(Error));
        IError? received = null;
        await resultTask.OrElse(
            (Func<IError, ValueTask<IResult>>)(
                e =>
                {
                    received = e;
                    return ValueTask.FromResult<IResult>(Result.Success());
                }
            )
        );
        received.Should().Be(Error);
    }

    [Fact]
    public async Task OrElse_OnValueTaskResultOfT_WithErrorTaskFunctor_ShouldReceiveError_WhenFailure()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Failure<int>(Error));
        IError? received = null;
        await resultTask.OrElse(
            (Func<IError, Task<IResult<int>>>)(
                e =>
                {
                    received = e;
                    return Task.FromResult<IResult<int>>(Result.Success<int>(0));
                }
            )
        );
        received.Should().Be(Error);
    }

    [Fact]
    public async Task OrElse_OnValueTaskResultOfT_WithErrorValueTaskFunctor_ShouldReceiveError_WhenFailure()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Failure<int>(Error));
        IError? received = null;
        await resultTask.OrElse(
            (Func<IError, ValueTask<IResult<int>>>)(
                e =>
                {
                    received = e;
                    return ValueTask.FromResult<IResult<int>>(Result.Success<int>(0));
                }
            )
        );
        received.Should().Be(Error);
    }
}
