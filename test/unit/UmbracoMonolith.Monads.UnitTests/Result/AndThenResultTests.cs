namespace UmbracoMonolith.Monads.UnitTests;

public class AndThenResultTests
{
    private static readonly DomainError Error = new("ERR", "fail");

    // --- Result.AndThen(IResult other) ---

    [Fact]
    public void AndThen_WithOther_ShouldReturnOther_WhenSuccess()
    {
        // Arrange
        IResult result = Result.Success();
        IResult other = Result.Success();

        // Act
        var chained = result.AndThen(other);

        // Assert
        (chained is ISuccess)
            .Should()
            .BeTrue();
    }

    [Fact]
    public void AndThen_WithOther_ShouldPropagateFailure_WhenFailure()
    {
        // Arrange
        IResult result = Result.Failure(Error);
        IResult other = Result.Success();

        // Act
        var chained = result.AndThen(other);

        // Assert
        var error = chained is IFailure f ? f.Error : null;
        error.Should().Be(Error);
    }

    // --- Result.AndThen(Func<IResult>) ---

    [Fact]
    public void AndThen_WithFunctor_ShouldCallFunctor_WhenSuccess()
    {
        // Arrange
        IResult result = Result.Success();
        var called = false;

        // Act
        var chained = result.AndThen(() =>
        {
            called = true;
            return Result.Success();
        });

        // Assert
        called.Should().BeTrue();
        (chained is ISuccess).Should().BeTrue();
    }

    [Fact]
    public void AndThen_WithFunctor_ShouldNotCallFunctor_WhenFailure()
    {
        // Arrange
        IResult result = Result.Failure(Error);
        var called = false;

        // Act
        result.AndThen(() =>
        {
            called = true;
            return Result.Success();
        });

        // Assert
        called.Should().BeFalse();
    }

    // --- Result.AndThen<T>(Func<IResult<T>>) ---

    [Fact]
    public void AndThen_WithTypedFunctor_ShouldReturnTypedResult_WhenSuccess()
    {
        // Arrange
        IResult result = Result.Success();

        // Act
        var chained = result.AndThen((Func<IResult<int>>)(() => Result.Success<int>(99)));

        // Assert
        var value = chained is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(99);
    }

    [Fact]
    public void AndThen_WithTypedFunctor_ShouldPropagateFailure_WhenFailure()
    {
        // Arrange
        IResult result = Result.Failure(Error);

        // Act
        var chained = result.AndThen((Func<IResult<int>>)(() => Result.Success<int>(99)));

        // Assert
        var error = chained is IFailure f ? f.Error : null;
        error.Should().Be(Error);
    }

    // --- Result.AndThen(async) ---

    [Fact]
    public async Task AndThen_WithAsyncFunctor_ShouldCallFunctor_WhenSuccess()
    {
        // Arrange
        IResult result = Result.Success();

        // Act
        var chained = await result.AndThen(() => Task.FromResult<IResult>(Result.Success()));

        // Assert
        (chained is ISuccess)
            .Should()
            .BeTrue();
    }

    // --- IResult<T>.AndThen ---

    [Fact]
    public void AndThen_OnResultOfT_ShouldApplyFunctor_WhenSuccess()
    {
        // Arrange
        IResult<int> result = Result.Success(5);

        // Act
        var chained = result.AndThen(x => (IResult<string>)Result.Success<string>(x.ToString()));

        // Assert
        var value = chained is ISuccess<string> s ? s.Value : null;
        value.Should().Be("5");
    }

    [Fact]
    public void AndThen_OnResultOfT_ShouldPropagateFailure_WhenFailure()
    {
        // Arrange
        IResult<int> result = Result.Failure<int>(Error);

        // Act
        var chained = result.AndThen(x => (IResult<string>)Result.Success<string>(x.ToString()));

        // Assert
        var error = chained is IFailure f ? f.Error : null;
        error.Should().Be(Error);
    }

    [Fact]
    public async Task AndThen_OnResultOfT_WithAsyncFunctor_ShouldApplyFunctor_WhenSuccess()
    {
        // Arrange
        IResult<int> result = Result.Success(3);

        // Act
        var chained = await result.AndThen(x =>
            Task.FromResult<IResult<string>>(Result.Success<string>(x.ToString()))
        );

        // Assert
        var value = chained is ISuccess<string> s ? s.Value : null;
        value.Should().Be("3");
    }

    [Fact]
    public async Task AndThen_OnResultOfT_WithAsyncFunctor_ShouldPropagateFailure_WhenFailure()
    {
        IResult<int> result = Result.Failure<int>(Error);
        var called = false;
        var chained = await result.AndThen(x =>
        {
            called = true;
            return Task.FromResult<IResult<string>>(Result.Success<string>(x.ToString()));
        });
        called.Should().BeFalse();
        var error = chained is IFailure f ? f.Error : null;
        error.Should().Be(Error);
    }

    [Fact]
    public void AndThen_OnResultOfT_ToUntypedResult_ShouldReturnSuccess_WhenSuccess()
    {
        // Arrange
        IResult<int> result = Result.Success(10);
        var called = false;

        // Act
        var chained = result.AndThen(x =>
        {
            called = true;
            return (IResult)Result.Success();
        });

        // Assert
        called.Should().BeTrue();
        (chained is ISuccess).Should().BeTrue();
    }

    [Fact]
    public void AndThen_OnResultOfT_ToUntypedResult_ShouldPropagateFailure_WhenFailure()
    {
        // Arrange
        IResult<int> result = Result.Failure<int>(Error);
        var called = false;

        // Act
        var chained = result.AndThen(x =>
        {
            called = true;
            return (IResult)Result.Success();
        });

        // Assert
        called.Should().BeFalse();
        var error = chained is IFailure f ? f.Error : null;
        error.Should().Be(Error);
    }

    // --- Result.AndThen async typed functor ---

    [Fact]
    public async Task AndThen_WithAsyncTypedFunctor_ShouldReturnTypedResult_WhenSuccess()
    {
        IResult result = Result.Success();
        var chained = await result.AndThen(
            (Func<Task<IResult<int>>>)(() => Task.FromResult<IResult<int>>(Result.Success<int>(55)))
        );
        var value = chained is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(55);
    }

    [Fact]
    public async Task AndThen_WithAsyncFunctor_ShouldPropagateFailure_WhenFailure()
    {
        IResult result = Result.Failure(Error);
        var called = false;
        var chained = await result.AndThen(() =>
        {
            called = true;
            return Task.FromResult<IResult>(Result.Success());
        });
        called.Should().BeFalse();
        var error = chained is IFailure f ? f.Error : null;
        error.Should().Be(Error);
    }

    [Fact]
    public async Task AndThen_WithAsyncTypedFunctor_ShouldPropagateFailure_WhenFailure()
    {
        IResult result = Result.Failure(Error);
        var called = false;
        var chained = await result.AndThen(
            (Func<Task<IResult<int>>>)(
                () =>
                {
                    called = true;
                    return Task.FromResult<IResult<int>>(Result.Success<int>(99));
                }
            )
        );
        called.Should().BeFalse();
        var error = chained is IFailure f ? f.Error : null;
        error.Should().Be(Error);
    }

    // --- Task<IResult> wrappers ---

    [Fact]
    public async Task AndThen_OnTaskResult_WithOther_ShouldReturnOther_WhenSuccess()
    {
        var resultTask = Task.FromResult<IResult>(Result.Success());
        var chained = await resultTask.AndThen(Result.Success());
        (chained is ISuccess).Should().BeTrue();
    }

    [Fact]
    public async Task AndThen_OnTaskResult_WithFunctor_ShouldCallFunctor_WhenSuccess()
    {
        var resultTask = Task.FromResult<IResult>(Result.Success());
        var called = false;
        await resultTask.AndThen(() =>
        {
            called = true;
            return Result.Success();
        });
        called.Should().BeTrue();
    }

    [Fact]
    public async Task AndThen_OnTaskResult_WithAsyncFunctor_ShouldCallFunctor_WhenSuccess()
    {
        var resultTask = Task.FromResult<IResult>(Result.Success());
        var chained = await resultTask.AndThen(() => Task.FromResult<IResult>(Result.Success()));
        (chained is ISuccess).Should().BeTrue();
    }

    [Fact]
    public async Task AndThen_OnTaskResult_WithTypedFunctor_ShouldReturnTypedResult_WhenSuccess()
    {
        var resultTask = Task.FromResult<IResult>(Result.Success());
        var chained = await resultTask.AndThen((Func<IResult<int>>)(() => Result.Success<int>(7)));
        var value = chained is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(7);
    }

    [Fact]
    public async Task AndThen_OnTaskResult_WithAsyncTypedFunctor_ShouldReturnTypedResult_WhenSuccess()
    {
        var resultTask = Task.FromResult<IResult>(Result.Success());
        var chained = await resultTask.AndThen(
            (Func<Task<IResult<int>>>)(() => Task.FromResult<IResult<int>>(Result.Success<int>(8)))
        );
        var value = chained is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(8);
    }

    // --- Task<IResult<T>> wrappers ---

    [Fact]
    public async Task AndThen_OnTaskResultOfT_ToUntypedSync_ShouldCallFunctor_WhenSuccess()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Success<int>(42));
        var called = false;
        await resultTask.AndThen(x =>
        {
            called = true;
            return Result.Success();
        });
        called.Should().BeTrue();
    }

    [Fact]
    public async Task AndThen_OnTaskResultOfT_ToUntypedSync_ShouldPropagateFailure_WhenFailure()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Failure<int>(Error));
        var called = false;
        var chained = await resultTask.AndThen(x =>
        {
            called = true;
            return Result.Success();
        });
        called.Should().BeFalse();
        var error = chained is IFailure f ? f.Error : null;
        error.Should().Be(Error);
    }

    [Fact]
    public async Task AndThen_OnTaskResultOfT_WithTypedFunctor_ShouldApplyFunctor_WhenSuccess()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Success<int>(3));
        var chained = await resultTask.AndThen(x =>
            (IResult<string>)Result.Success<string>(x.ToString())
        );
        var value = chained is ISuccess<string> s ? s.Value : null;
        value.Should().Be("3");
    }

    [Fact]
    public async Task AndThen_OnTaskResultOfT_WithAsyncTypedFunctor_ShouldApplyFunctor_WhenSuccess()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Success<int>(4));
        var chained = await resultTask.AndThen(x =>
            Task.FromResult<IResult<string>>(Result.Success<string>(x.ToString()))
        );
        var value = chained is ISuccess<string> s ? s.Value : null;
        value.Should().Be("4");
    }

    [Fact]
    public async Task AndThen_OnTaskResultOfT_ToUntypedAsync_ShouldCallFunctor_WhenSuccess()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Success<int>(5));
        var called = false;
        await resultTask.AndThen(x =>
        {
            called = true;
            return Task.FromResult<IResult>(Result.Success());
        });
        called.Should().BeTrue();
    }

    [Fact]
    public async Task AndThen_OnResultOfT_ToUntypedAsync_ShouldPropagateFailure_WhenFailure()
    {
        IResult<int> result = Result.Failure<int>(Error);
        var called = false;
        var chained = await result.AndThen(x =>
        {
            called = true;
            return Task.FromResult<IResult>(Result.Success());
        });
        called.Should().BeFalse();
        var error = chained is IFailure f ? f.Error : null;
        error.Should().Be(Error);
    }

    // --- Result.AndThen with ValueTask functor ---

    [Fact]
    public async Task AndThen_OnResult_WithValueTaskFunctor_ShouldCallFunctor_WhenSuccess()
    {
        IResult result = Result.Success();
        var chained = await result.AndThen(() => ValueTask.FromResult<IResult>(Result.Success()));
        (chained is ISuccess).Should().BeTrue();
    }

    [Fact]
    public async Task AndThen_OnResult_WithValueTaskTypedFunctor_ShouldReturnValue_WhenSuccess()
    {
        IResult result = Result.Success();
        var chained = await result.AndThen(() =>
            ValueTask.FromResult<IResult<int>>(Result.Success<int>(5))
        );
        var value = chained is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(5);
    }

    // --- IResult<T>.AndThen with ValueTask functor ---

    [Fact]
    public async Task AndThen_OnResultOfT_WithValueTaskTypedFunctor_ShouldApplyFunctor_WhenSuccess()
    {
        IResult<int> result = Result.Success(10);
        var chained = await result.AndThen(x =>
            ValueTask.FromResult<IResult<string>>(Result.Success<string>(x.ToString()))
        );
        var value = chained is ISuccess<string> s ? s.Value : null;
        value.Should().Be("10");
    }

    [Fact]
    public async Task AndThen_OnResultOfT_ToValueTaskUntyped_ShouldCallFunctor_WhenSuccess()
    {
        IResult<int> result = Result.Success(3);
        var called = false;
        var chained = await result.AndThen(x =>
        {
            called = true;
            return ValueTask.FromResult<IResult>(Result.Success());
        });
        called.Should().BeTrue();
    }

    // --- Task<IResult> with ValueTask functor ---

    [Fact]
    public async Task AndThen_OnTaskResult_WithValueTaskFunctor_ShouldCallFunctor_WhenSuccess()
    {
        var resultTask = Task.FromResult<IResult>(Result.Success());
        var chained = await resultTask.AndThen(() =>
            ValueTask.FromResult<IResult>(Result.Success())
        );
        (chained is ISuccess).Should().BeTrue();
    }

    // --- Task<IResult<T>> with ValueTask functor ---

    [Fact]
    public async Task AndThen_OnTaskResultOfT_WithValueTaskTypedFunctor_ShouldApplyFunctor_WhenSuccess()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Success<int>(6));
        var chained = await resultTask.AndThen(x =>
            ValueTask.FromResult<IResult<string>>(Result.Success<string>(x.ToString()))
        );
        var value = chained is ISuccess<string> s ? s.Value : null;
        value.Should().Be("6");
    }

    // --- ValueTask<IResult> receiver ---

    [Fact]
    public async Task AndThen_OnValueTaskResult_WithSyncFunctor_ShouldCallFunctor_WhenSuccess()
    {
        var resultTask = ValueTask.FromResult<IResult>(Result.Success());
        var chained = await resultTask.AndThen(() => Result.Success());
        (chained is ISuccess).Should().BeTrue();
    }

    [Fact]
    public async Task AndThen_OnValueTaskResult_WithSyncFunctor_ShouldPropagateFailure_WhenFailure()
    {
        var resultTask = ValueTask.FromResult<IResult>(Result.Failure(Error));
        var called = false;
        var chained = await resultTask.AndThen(() =>
        {
            called = true;
            return Result.Success();
        });
        called.Should().BeFalse();
        var error = chained is IFailure f ? f.Error : null;
        error.Should().Be(Error);
    }

    [Fact]
    public async Task AndThen_OnValueTaskResult_WithTaskFunctor_ShouldCallFunctor_WhenSuccess()
    {
        var resultTask = ValueTask.FromResult<IResult>(Result.Success());
        var chained = await resultTask.AndThen(() => Task.FromResult<IResult>(Result.Success()));
        (chained is ISuccess).Should().BeTrue();
    }

    [Fact]
    public async Task AndThen_OnValueTaskResult_WithValueTaskFunctor_ShouldCallFunctor_WhenSuccess()
    {
        var resultTask = ValueTask.FromResult<IResult>(Result.Success());
        var chained = await resultTask.AndThen(() =>
            ValueTask.FromResult<IResult>(Result.Success())
        );
        (chained is ISuccess).Should().BeTrue();
    }

    [Fact]
    public async Task AndThen_OnValueTaskResult_WithSyncTypedFunctor_ShouldReturnValue_WhenSuccess()
    {
        var resultTask = ValueTask.FromResult<IResult>(Result.Success());
        var chained = await resultTask.AndThen(() => (IResult<int>)Result.Success<int>(11));
        var value = chained is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(11);
    }

    [Fact]
    public async Task AndThen_OnValueTaskResult_WithTaskTypedFunctor_ShouldReturnValue_WhenSuccess()
    {
        var resultTask = ValueTask.FromResult<IResult>(Result.Success());
        var chained = await resultTask.AndThen(
            (Func<Task<IResult<int>>>)(() => Task.FromResult<IResult<int>>(Result.Success<int>(12)))
        );
        var value = chained is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(12);
    }

    [Fact]
    public async Task AndThen_OnValueTaskResult_WithValueTaskTypedFunctor_ShouldReturnValue_WhenSuccess()
    {
        var resultTask = ValueTask.FromResult<IResult>(Result.Success());
        var chained = await resultTask.AndThen(() =>
            ValueTask.FromResult<IResult<int>>(Result.Success<int>(13))
        );
        var value = chained is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(13);
    }

    // --- Task<IResult> with ValueTask typed functor ---

    [Fact]
    public async Task AndThen_OnTaskResult_WithValueTaskTypedFunctor_ShouldReturnTypedValue_WhenSuccess()
    {
        var resultTask = Task.FromResult<IResult>(Result.Success());
        var chained = await resultTask.AndThen(() =>
            ValueTask.FromResult<IResult<int>>(Result.Success<int>(42))
        );
        var value = chained is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(42);
    }

    // --- Task<IResult<T>> with untyped ValueTask functor ---

    [Fact]
    public async Task AndThen_OnTaskResultOfT_WithValueTaskUntypedFunctor_ShouldCallFunctor_WhenSuccess()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Success<int>(5));
        var called = false;
        var chained = await resultTask.AndThen(x =>
        {
            called = true;
            return ValueTask.FromResult<IResult>(Result.Success());
        });
        called.Should().BeTrue();
        (chained is ISuccess).Should().BeTrue();
    }

    // --- ValueTask<IResult> with direct IResult other ---

    [Fact]
    public async Task AndThen_OnValueTaskResult_WithOther_ShouldReturnOther_WhenSuccess()
    {
        var resultTask = ValueTask.FromResult<IResult>(Result.Success());
        var chained = await resultTask.AndThen(Result.Success());
        (chained is ISuccess).Should().BeTrue();
    }

    [Fact]
    public async Task AndThen_OnValueTaskResult_WithOther_ShouldPropagateFailure_WhenFailure()
    {
        var resultTask = ValueTask.FromResult<IResult>(Result.Failure(Error));
        var chained = await resultTask.AndThen(Result.Success());
        var error = chained is IFailure f ? f.Error : null;
        error.Should().Be(Error);
    }

    // --- ValueTask<IResult<T>> receiver ---

    [Fact]
    public async Task AndThen_OnValueTaskResultOfT_WithSyncFunctor_ShouldApplyFunctor_WhenSuccess()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Success<int>(7));
        var chained = await resultTask.AndThen(x =>
            (IResult<string>)Result.Success<string>(x.ToString())
        );
        var value = chained is ISuccess<string> s ? s.Value : null;
        value.Should().Be("7");
    }

    [Fact]
    public async Task AndThen_OnValueTaskResultOfT_WithSyncFunctor_ShouldPropagateFailure_WhenFailure()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Failure<int>(Error));
        var called = false;
        var chained = await resultTask.AndThen(x =>
        {
            called = true;
            return (IResult<string>)Result.Success<string>("x");
        });
        called.Should().BeFalse();
        var error = chained is IFailure f ? f.Error : null;
        error.Should().Be(Error);
    }

    [Fact]
    public async Task AndThen_OnValueTaskResultOfT_WithTaskFunctor_ShouldApplyFunctor_WhenSuccess()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Success<int>(8));
        var chained = await resultTask.AndThen(x =>
            Task.FromResult<IResult<string>>(Result.Success<string>(x.ToString()))
        );
        var value = chained is ISuccess<string> s ? s.Value : null;
        value.Should().Be("8");
    }

    [Fact]
    public async Task AndThen_OnValueTaskResultOfT_WithValueTaskFunctor_ShouldApplyFunctor_WhenSuccess()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Success<int>(9));
        var chained = await resultTask.AndThen(x =>
            ValueTask.FromResult<IResult<string>>(Result.Success<string>(x.ToString()))
        );
        var value = chained is ISuccess<string> s ? s.Value : null;
        value.Should().Be("9");
    }

    // --- ValueTask<IResult<T>> with untyped IResult functors ---

    [Fact]
    public async Task AndThen_OnValueTaskResultOfT_WithSyncUntypedFunctor_ShouldCallFunctor_WhenSuccess()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Success<int>(4));
        var called = false;
        var chained = await resultTask.AndThen(x =>
        {
            called = true;
            return Result.Success();
        });
        called.Should().BeTrue();
        (chained is ISuccess).Should().BeTrue();
    }

    [Fact]
    public async Task AndThen_OnValueTaskResultOfT_WithAsyncUntypedFunctor_ShouldCallFunctor_WhenSuccess()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Success<int>(5));
        var called = false;
        var chained = await resultTask.AndThen(x =>
        {
            called = true;
            return Task.FromResult<IResult>(Result.Success());
        });
        called.Should().BeTrue();
        (chained is ISuccess).Should().BeTrue();
    }

    [Fact]
    public async Task AndThen_OnValueTaskResultOfT_WithValueTaskUntypedFunctor_ShouldCallFunctor_WhenSuccess()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Success<int>(6));
        var called = false;
        var chained = await resultTask.AndThen(x =>
        {
            called = true;
            return ValueTask.FromResult<IResult>(Result.Success());
        });
        called.Should().BeTrue();
        (chained is ISuccess).Should().BeTrue();
    }

    // --- Missing: Failure paths for ValueTask functor overloads ---

    [Fact]
    public async Task AndThen_OnResult_WithValueTaskFunctor_ShouldPropagateFailure_WhenFailure()
    {
        IResult result = Result.Failure(Error);
        var called = false;
        var chained = await result.AndThen(() =>
        {
            called = true;
            return ValueTask.FromResult<IResult>(Result.Success());
        });
        called.Should().BeFalse();
        var error = chained is IFailure f ? f.Error : null;
        error.Should().Be(Error);
    }

    [Fact]
    public async Task AndThen_OnResult_WithValueTaskTypedFunctor_ShouldPropagateFailure_WhenFailure()
    {
        IResult result = Result.Failure(Error);
        var called = false;
        var chained = await result.AndThen(() =>
        {
            called = true;
            return ValueTask.FromResult<IResult<int>>(Result.Success<int>(0));
        });
        called.Should().BeFalse();
        var error = chained is IFailure f ? f.Error : null;
        error.Should().Be(Error);
    }

    [Fact]
    public async Task AndThen_OnResultOfT_WithValueTaskTypedFunctor_ShouldPropagateFailure_WhenFailure()
    {
        IResult<int> result = Result.Failure<int>(Error);
        var called = false;
        var chained = await result.AndThen(x =>
        {
            called = true;
            return ValueTask.FromResult<IResult<string>>(Result.Success<string>(x.ToString()));
        });
        called.Should().BeFalse();
        var error = chained is IFailure f ? f.Error : null;
        error.Should().Be(Error);
    }

    [Fact]
    public async Task AndThen_OnResultOfT_ToValueTaskUntyped_ShouldPropagateFailure_WhenFailure()
    {
        IResult<int> result = Result.Failure<int>(Error);
        var called = false;
        var chained = await result.AndThen(x =>
        {
            called = true;
            return ValueTask.FromResult<IResult>(Result.Success());
        });
        called.Should().BeFalse();
        var error = chained is IFailure f ? f.Error : null;
        error.Should().Be(Error);
    }

    [Fact]
    public async Task AndThen_OnTaskResult_WithValueTaskFunctor_ShouldPropagateFailure_WhenFailure()
    {
        var resultTask = Task.FromResult<IResult>(Result.Failure(Error));
        var called = false;
        var chained = await resultTask.AndThen(() =>
        {
            called = true;
            return ValueTask.FromResult<IResult>(Result.Success());
        });
        called.Should().BeFalse();
        var error = chained is IFailure f ? f.Error : null;
        error.Should().Be(Error);
    }

    [Fact]
    public async Task AndThen_OnTaskResult_WithValueTaskTypedFunctor_ShouldPropagateFailure_WhenFailure()
    {
        var resultTask = Task.FromResult<IResult>(Result.Failure(Error));
        var called = false;
        var chained = await resultTask.AndThen(() =>
        {
            called = true;
            return ValueTask.FromResult<IResult<int>>(Result.Success<int>(0));
        });
        called.Should().BeFalse();
        var error = chained is IFailure f ? f.Error : null;
        error.Should().Be(Error);
    }

    [Fact]
    public async Task AndThen_OnTaskResultOfT_WithValueTaskTypedFunctor_ShouldPropagateFailure_WhenFailure()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Failure<int>(Error));
        var called = false;
        var chained = await resultTask.AndThen(x =>
        {
            called = true;
            return ValueTask.FromResult<IResult<string>>(Result.Success<string>(x.ToString()));
        });
        called.Should().BeFalse();
        var error = chained is IFailure f ? f.Error : null;
        error.Should().Be(Error);
    }

    [Fact]
    public async Task AndThen_OnTaskResultOfT_WithValueTaskUntypedFunctor_ShouldPropagateFailure_WhenFailure()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Failure<int>(Error));
        var called = false;
        var chained = await resultTask.AndThen(x =>
        {
            called = true;
            return ValueTask.FromResult<IResult>(Result.Success());
        });
        called.Should().BeFalse();
        var error = chained is IFailure f ? f.Error : null;
        error.Should().Be(Error);
    }

    [Fact]
    public async Task AndThen_OnValueTaskResult_WithTaskFunctor_ShouldPropagateFailure_WhenFailure()
    {
        var resultTask = ValueTask.FromResult<IResult>(Result.Failure(Error));
        var called = false;
        var chained = await resultTask.AndThen(() =>
        {
            called = true;
            return Task.FromResult<IResult>(Result.Success());
        });
        called.Should().BeFalse();
        var error = chained is IFailure f ? f.Error : null;
        error.Should().Be(Error);
    }

    [Fact]
    public async Task AndThen_OnValueTaskResult_WithValueTaskFunctor_ShouldPropagateFailure_WhenFailure()
    {
        var resultTask = ValueTask.FromResult<IResult>(Result.Failure(Error));
        var called = false;
        var chained = await resultTask.AndThen(() =>
        {
            called = true;
            return ValueTask.FromResult<IResult>(Result.Success());
        });
        called.Should().BeFalse();
        var error = chained is IFailure f ? f.Error : null;
        error.Should().Be(Error);
    }

    [Fact]
    public async Task AndThen_OnValueTaskResult_WithTaskTypedFunctor_ShouldPropagateFailure_WhenFailure()
    {
        var resultTask = ValueTask.FromResult<IResult>(Result.Failure(Error));
        var called = false;
        var chained = await resultTask.AndThen(
            (Func<Task<IResult<int>>>)(
                () =>
                {
                    called = true;
                    return Task.FromResult<IResult<int>>(Result.Success<int>(0));
                }
            )
        );
        called.Should().BeFalse();
        var error = chained is IFailure f ? f.Error : null;
        error.Should().Be(Error);
    }

    [Fact]
    public async Task AndThen_OnValueTaskResult_WithValueTaskTypedFunctor_ShouldPropagateFailure_WhenFailure()
    {
        var resultTask = ValueTask.FromResult<IResult>(Result.Failure(Error));
        var called = false;
        var chained = await resultTask.AndThen(() =>
        {
            called = true;
            return ValueTask.FromResult<IResult<int>>(Result.Success<int>(0));
        });
        called.Should().BeFalse();
        var error = chained is IFailure f ? f.Error : null;
        error.Should().Be(Error);
    }

    [Fact]
    public async Task AndThen_OnValueTaskResultOfT_WithTaskFunctor_ShouldPropagateFailure_WhenFailure()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Failure<int>(Error));
        var called = false;
        var chained = await resultTask.AndThen(x =>
        {
            called = true;
            return Task.FromResult<IResult<string>>(Result.Success<string>(x.ToString()));
        });
        called.Should().BeFalse();
        var error = chained is IFailure f ? f.Error : null;
        error.Should().Be(Error);
    }

    [Fact]
    public async Task AndThen_OnValueTaskResultOfT_WithValueTaskFunctor_ShouldPropagateFailure_WhenFailure()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Failure<int>(Error));
        var called = false;
        var chained = await resultTask.AndThen(x =>
        {
            called = true;
            return ValueTask.FromResult<IResult<string>>(Result.Success<string>(x.ToString()));
        });
        called.Should().BeFalse();
        var error = chained is IFailure f ? f.Error : null;
        error.Should().Be(Error);
    }

    [Fact]
    public async Task AndThen_OnValueTaskResultOfT_WithAsyncUntypedFunctor_ShouldPropagateFailure_WhenFailure()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Failure<int>(Error));
        var called = false;
        var chained = await resultTask.AndThen(x =>
        {
            called = true;
            return Task.FromResult<IResult>(Result.Success());
        });
        called.Should().BeFalse();
        var error = chained is IFailure f ? f.Error : null;
        error.Should().Be(Error);
    }

    [Fact]
    public async Task AndThen_OnValueTaskResultOfT_WithValueTaskUntypedFunctor_ShouldPropagateFailure_WhenFailure()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Failure<int>(Error));
        var called = false;
        var chained = await resultTask.AndThen(x =>
        {
            called = true;
            return ValueTask.FromResult<IResult>(Result.Success());
        });
        called.Should().BeFalse();
        var error = chained is IFailure f ? f.Error : null;
        error.Should().Be(Error);
    }
}
