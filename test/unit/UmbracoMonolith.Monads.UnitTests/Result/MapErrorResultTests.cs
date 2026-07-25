namespace UmbracoMonolith.Monads.UnitTests;

public class MapErrorResultTests
{
    private static readonly DomainError OriginalError = new("ORIG", "original");
    private static readonly DomainError MappedError = new("MAPPED", "mapped");

    // --- Result.MapError ---

    [Fact]
    public void MapError_ShouldReplaceError_WhenFailure()
    {
        // Arrange
        IResult result = Result.Failure(OriginalError);

        // Act
        var mapped = result.MapError(MappedError);

        // Assert
        var error = mapped is IFailure f ? f.Error : null;
        error.Should().Be(MappedError);
    }

    [Fact]
    public void MapError_ShouldNotChangeResult_WhenSuccess()
    {
        // Arrange
        IResult result = Result.Success();

        // Act
        var mapped = result.MapError(MappedError);

        // Assert
        (mapped is ISuccess)
            .Should()
            .BeTrue();
    }

    [Fact]
    public void MapError_WithFactory_ShouldReplaceError_WhenFailure()
    {
        // Arrange
        IResult result = Result.Failure(OriginalError);

        // Act
        var mapped = result.MapError((Func<IError>)(() => MappedError));

        // Assert
        var error = mapped is IFailure f ? f.Error : null;
        error.Should().Be(MappedError);
    }

    [Fact]
    public void MapError_WithErrorMapper_ShouldMapCurrentError_WhenFailure()
    {
        // Arrange
        IResult result = Result.Failure(OriginalError);

        // Act
        var mapped = result.MapError(e => new DomainError("REMAPPED", e.Code + "_remapped"));

        // Assert
        var error = mapped is IFailure f ? f.Error : null;
        error.Should().NotBeNull();
        error!.Code.Should().Be("REMAPPED");
    }

    [Fact]
    public async Task MapError_WithAsyncMapper_ShouldMapError_WhenFailure()
    {
        // Arrange
        IResult result = Result.Failure(OriginalError);

        // Act
        var mapped = await result.MapError(() => Task.FromResult<IError>(MappedError));

        // Assert
        var error = mapped is IFailure f ? f.Error : null;
        error.Should().Be(MappedError);
    }

    // --- IResult<T>.MapError ---

    [Fact]
    public void MapError_OnResultOfT_ShouldReplaceError_WhenFailure()
    {
        // Arrange
        IResult<int> result = Result.Failure<int>(OriginalError);

        // Act
        var mapped = result.MapError(MappedError);

        // Assert
        var error = mapped is IFailure f ? f.Error : null;
        error.Should().Be(MappedError);
    }

    [Fact]
    public void MapError_OnResultOfT_ShouldNotChangeResult_WhenSuccess()
    {
        // Arrange
        IResult<int> result = Result.Success(42);

        // Act
        var mapped = result.MapError(MappedError);

        // Assert
        var value = mapped is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(42);
    }

    [Fact]
    public void MapError_OnResultOfT_WithErrorMapper_ShouldMapCurrentError_WhenFailure()
    {
        // Arrange
        IResult<int> result = Result.Failure<int>(OriginalError);

        // Act
        var mapped = result.MapError(e => new DomainError("MAPPED_T", e.Code));

        // Assert
        var error = mapped is IFailure f ? f.Error : null;
        error.Should().NotBeNull();
        error!.Code.Should().Be("MAPPED_T");
    }

    // --- Success-path coverage for remaining IResult overloads ---

    [Fact]
    public void MapError_WithFactory_ShouldNotChangeResult_WhenSuccess()
    {
        IResult result = Result.Success();
        var mapped = result.MapError((Func<IError>)(() => MappedError));
        (mapped is ISuccess).Should().BeTrue();
    }

    [Fact]
    public void MapError_WithErrorMapper_ShouldNotChangeResult_WhenSuccess()
    {
        IResult result = Result.Success();
        var mapped = result.MapError(e => MappedError);
        (mapped is ISuccess).Should().BeTrue();
    }

    [Fact]
    public async Task MapError_WithAsyncMapper_ShouldNotChangeResult_WhenSuccess()
    {
        IResult result = Result.Success();
        var mapped = await result.MapError(() => Task.FromResult<IError>(MappedError));
        (mapped is ISuccess).Should().BeTrue();
    }

    [Fact]
    public async Task MapError_WithAsyncErrorMapper_ShouldNotChangeResult_WhenSuccess()
    {
        IResult result = Result.Success();
        var mapped = await result.MapError(e => Task.FromResult<IError>(MappedError));
        (mapped is ISuccess).Should().BeTrue();
    }

    // --- IResult<T> async overloads ---

    [Fact]
    public void MapError_OnResultOfT_WithFactory_ShouldReplaceError_WhenFailure()
    {
        IResult<int> result = Result.Failure<int>(OriginalError);
        var mapped = result.MapError((Func<IError>)(() => MappedError));
        var error = mapped is IFailure f ? f.Error : null;
        error.Should().Be(MappedError);
    }

    [Fact]
    public async Task MapError_OnResultOfT_WithAsyncFactory_ShouldReplaceError_WhenFailure()
    {
        IResult<int> result = Result.Failure<int>(OriginalError);
        var mapped = await result.MapError(() => Task.FromResult<IError>(MappedError));
        var error = mapped is IFailure f ? f.Error : null;
        error.Should().Be(MappedError);
    }

    [Fact]
    public async Task MapError_OnResultOfT_WithAsyncErrorMapper_ShouldMapCurrentError_WhenFailure()
    {
        IResult<int> result = Result.Failure<int>(OriginalError);
        var mapped = await result.MapError(e =>
            Task.FromResult<IError>(new DomainError("ASYNC_T", e.Code))
        );
        var error = mapped is IFailure f ? f.Error : null;
        error!.Code.Should().Be("ASYNC_T");
    }

    [Fact]
    public void MapError_OnResultOfT_WithFactory_ShouldNotChangeResult_WhenSuccess()
    {
        IResult<int> result = Result.Success(1);
        var mapped = result.MapError((Func<IError>)(() => MappedError));
        (mapped is ISuccess<int>).Should().BeTrue();
    }

    [Fact]
    public void MapError_OnResultOfT_WithErrorMapper_ShouldNotChangeResult_WhenSuccess()
    {
        IResult<int> result = Result.Success(1);
        var mapped = result.MapError(e => MappedError);
        (mapped is ISuccess<int>).Should().BeTrue();
    }

    [Fact]
    public async Task MapError_OnResultOfT_WithAsyncFactory_ShouldNotChangeResult_WhenSuccess()
    {
        IResult<int> result = Result.Success(1);
        var mapped = await result.MapError(() => Task.FromResult<IError>(MappedError));
        (mapped is ISuccess<int>).Should().BeTrue();
    }

    [Fact]
    public async Task MapError_OnResultOfT_WithAsyncErrorMapper_ShouldNotChangeResult_WhenSuccess()
    {
        IResult<int> result = Result.Success(1);
        var mapped = await result.MapError(e => Task.FromResult<IError>(MappedError));
        (mapped is ISuccess<int>).Should().BeTrue();
    }

    // --- Task<IResult> wrappers ---

    [Fact]
    public async Task MapError_OnTaskResult_ShouldReplaceError_WhenFailure()
    {
        var resultTask = Task.FromResult<IResult>(Result.Failure(OriginalError));
        var mapped = await resultTask.MapError(MappedError);
        var error = mapped is IFailure f ? f.Error : null;
        error.Should().Be(MappedError);
    }

    [Fact]
    public async Task MapError_OnTaskResult_WithFactory_ShouldReplaceError_WhenFailure()
    {
        var resultTask = Task.FromResult<IResult>(Result.Failure(OriginalError));
        var mapped = await resultTask.MapError((Func<IError>)(() => MappedError));
        var error = mapped is IFailure f ? f.Error : null;
        error.Should().Be(MappedError);
    }

    [Fact]
    public async Task MapError_OnTaskResult_WithErrorMapper_ShouldMapCurrentError_WhenFailure()
    {
        var resultTask = Task.FromResult<IResult>(Result.Failure(OriginalError));
        var mapped = await resultTask.MapError(e => new DomainError("TW", e.Code));
        var error = mapped is IFailure f ? f.Error : null;
        error!.Code.Should().Be("TW");
    }

    [Fact]
    public async Task MapError_OnTaskResult_WithAsyncFactory_ShouldReplaceError_WhenFailure()
    {
        var resultTask = Task.FromResult<IResult>(Result.Failure(OriginalError));
        var mapped = await resultTask.MapError(() => Task.FromResult<IError>(MappedError));
        var error = mapped is IFailure f ? f.Error : null;
        error.Should().Be(MappedError);
    }

    [Fact]
    public async Task MapError_OnTaskResult_WithAsyncErrorMapper_ShouldMapCurrentError_WhenFailure()
    {
        var resultTask = Task.FromResult<IResult>(Result.Failure(OriginalError));
        var mapped = await resultTask.MapError(e =>
            Task.FromResult<IError>(new DomainError("ATW", e.Code))
        );
        var error = mapped is IFailure f ? f.Error : null;
        error!.Code.Should().Be("ATW");
    }

    // --- Task<IResult<T>> wrappers ---

    [Fact]
    public async Task MapError_OnTaskResultOfT_ShouldReplaceError_WhenFailure()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Failure<int>(OriginalError));
        var mapped = await resultTask.MapError(MappedError);
        var error = mapped is IFailure f ? f.Error : null;
        error.Should().Be(MappedError);
    }

    [Fact]
    public async Task MapError_OnTaskResultOfT_WithFactory_ShouldReplaceError_WhenFailure()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Failure<int>(OriginalError));
        var mapped = await resultTask.MapError((Func<IError>)(() => MappedError));
        var error = mapped is IFailure f ? f.Error : null;
        error.Should().Be(MappedError);
    }

    [Fact]
    public async Task MapError_OnTaskResultOfT_WithErrorMapper_ShouldMapCurrentError_WhenFailure()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Failure<int>(OriginalError));
        var mapped = await resultTask.MapError(e => new DomainError("TW_T", e.Code));
        var error = mapped is IFailure f ? f.Error : null;
        error!.Code.Should().Be("TW_T");
    }

    [Fact]
    public async Task MapError_OnTaskResultOfT_WithAsyncFactory_ShouldReplaceError_WhenFailure()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Failure<int>(OriginalError));
        var mapped = await resultTask.MapError(() => Task.FromResult<IError>(MappedError));
        var error = mapped is IFailure f ? f.Error : null;
        error.Should().Be(MappedError);
    }

    [Fact]
    public async Task MapError_OnTaskResultOfT_WithAsyncErrorMapper_ShouldMapCurrentError_WhenFailure()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Failure<int>(OriginalError));
        var mapped = await resultTask.MapError(e =>
            Task.FromResult<IError>(new DomainError("ATW_T", e.Code))
        );
        var error = mapped is IFailure f ? f.Error : null;
        error!.Code.Should().Be("ATW_T");
    }

    // --- ValueTask functor Success-path tests ---

    [Fact]
    public async Task MapError_OnResult_WithValueTaskFactory_ShouldNotChangeResult_WhenSuccess()
    {
        IResult result = Result.Success();
        var called = false;
        var mapped = await result.MapError(() =>
        {
            called = true;
            return ValueTask.FromResult<IError>(MappedError);
        });
        called.Should().BeFalse();
        (mapped is ISuccess).Should().BeTrue();
    }

    [Fact]
    public async Task MapError_OnResult_WithValueTaskErrorMapper_ShouldNotChangeResult_WhenSuccess()
    {
        IResult result = Result.Success();
        var called = false;
        var mapped = await result.MapError(e =>
        {
            called = true;
            return ValueTask.FromResult<IError>(MappedError);
        });
        called.Should().BeFalse();
        (mapped is ISuccess).Should().BeTrue();
    }

    [Fact]
    public async Task MapError_OnResultOfT_WithValueTaskFactory_ShouldNotChangeResult_WhenSuccess()
    {
        IResult<int> result = Result.Success(42);
        var called = false;
        var mapped = await result.MapError(() =>
        {
            called = true;
            return ValueTask.FromResult<IError>(MappedError);
        });
        called.Should().BeFalse();
        var value = mapped is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(42);
    }

    [Fact]
    public async Task MapError_OnResultOfT_WithValueTaskErrorMapper_ShouldNotChangeResult_WhenSuccess()
    {
        IResult<int> result = Result.Success(7);
        var called = false;
        var mapped = await result.MapError(e =>
        {
            called = true;
            return ValueTask.FromResult<IError>(MappedError);
        });
        called.Should().BeFalse();
        var value = mapped is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(7);
    }

    // --- ValueTask functor overloads on IResult ---

    [Fact]
    public async Task MapError_OnResult_WithValueTaskFactory_ShouldReplaceError_WhenFailure()
    {
        IResult result = Result.Failure(OriginalError);
        var mapped = await result.MapError(() => ValueTask.FromResult<IError>(MappedError));
        var error = mapped is IFailure f ? f.Error : null;
        error.Should().Be(MappedError);
    }

    [Fact]
    public async Task MapError_OnResult_WithValueTaskErrorMapper_ShouldMapCurrentError_WhenFailure()
    {
        IResult result = Result.Failure(OriginalError);
        var mapped = await result.MapError(e =>
            ValueTask.FromResult<IError>(new DomainError("VT", e.Code))
        );
        var error = mapped is IFailure f ? f.Error : null;
        error!.Code.Should().Be("VT");
    }

    [Fact]
    public async Task MapError_OnResultOfT_WithValueTaskFactory_ShouldReplaceError_WhenFailure()
    {
        IResult<int> result = Result.Failure<int>(OriginalError);
        var mapped = await result.MapError(() => ValueTask.FromResult<IError>(MappedError));
        var error = mapped is IFailure f ? f.Error : null;
        error.Should().Be(MappedError);
    }

    [Fact]
    public async Task MapError_OnResultOfT_WithValueTaskErrorMapper_ShouldMapCurrentError_WhenFailure()
    {
        IResult<int> result = Result.Failure<int>(OriginalError);
        var mapped = await result.MapError(e =>
            ValueTask.FromResult<IError>(new DomainError("VT_T", e.Code))
        );
        var error = mapped is IFailure f ? f.Error : null;
        error!.Code.Should().Be("VT_T");
    }

    // --- Task<IResult> receiver with ValueTask mapper ---

    [Fact]
    public async Task MapError_OnTaskResult_WithValueTaskFactory_ShouldReplaceError_WhenFailure()
    {
        var resultTask = Task.FromResult<IResult>(Result.Failure(OriginalError));
        var mapped = await resultTask.MapError(() => ValueTask.FromResult<IError>(MappedError));
        var error = mapped is IFailure f ? f.Error : null;
        error.Should().Be(MappedError);
    }

    // --- ValueTask<IResult> receiver ---

    [Fact]
    public async Task MapError_OnValueTaskResult_WithSyncError_ShouldReplaceError_WhenFailure()
    {
        var resultTask = ValueTask.FromResult<IResult>(Result.Failure(OriginalError));
        var mapped = await resultTask.MapError(MappedError);
        var error = mapped is IFailure f ? f.Error : null;
        error.Should().Be(MappedError);
    }

    [Fact]
    public async Task MapError_OnValueTaskResult_WithSyncFactory_ShouldReplaceError_WhenFailure()
    {
        var resultTask = ValueTask.FromResult<IResult>(Result.Failure(OriginalError));
        var mapped = await resultTask.MapError(() => (IError)MappedError);
        var error = mapped is IFailure f ? f.Error : null;
        error.Should().Be(MappedError);
    }

    [Fact]
    public async Task MapError_OnValueTaskResult_WithSyncErrorMapper_ShouldMapError_WhenFailure()
    {
        var resultTask = ValueTask.FromResult<IResult>(Result.Failure(OriginalError));
        var mapped = await resultTask.MapError(e => (IError)new DomainError("VTR", e.Code));
        var error = mapped is IFailure f ? f.Error : null;
        error!.Code.Should().Be("VTR");
    }

    [Fact]
    public async Task MapError_OnValueTaskResult_WithTaskFactory_ShouldReplaceError_WhenFailure()
    {
        var resultTask = ValueTask.FromResult<IResult>(Result.Failure(OriginalError));
        var mapped = await resultTask.MapError(() => Task.FromResult<IError>(MappedError));
        var error = mapped is IFailure f ? f.Error : null;
        error.Should().Be(MappedError);
    }

    [Fact]
    public async Task MapError_OnValueTaskResult_WithValueTaskFactory_ShouldReplaceError_WhenFailure()
    {
        var resultTask = ValueTask.FromResult<IResult>(Result.Failure(OriginalError));
        var mapped = await resultTask.MapError(() => ValueTask.FromResult<IError>(MappedError));
        var error = mapped is IFailure f ? f.Error : null;
        error.Should().Be(MappedError);
    }

    // --- ValueTask<IResult<T>> receiver ---

    [Fact]
    public async Task MapError_OnValueTaskResultOfT_WithSyncError_ShouldReplaceError_WhenFailure()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Failure<int>(OriginalError));
        var mapped = await resultTask.MapError(MappedError);
        var error = mapped is IFailure f ? f.Error : null;
        error.Should().Be(MappedError);
    }

    [Fact]
    public async Task MapError_OnValueTaskResultOfT_WithSyncFactory_ShouldReplaceError_WhenFailure()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Failure<int>(OriginalError));
        var mapped = await resultTask.MapError(() => (IError)MappedError);
        var error = mapped is IFailure f ? f.Error : null;
        error.Should().Be(MappedError);
    }

    [Fact]
    public async Task MapError_OnValueTaskResultOfT_WithTaskFactory_ShouldReplaceError_WhenFailure()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Failure<int>(OriginalError));
        var mapped = await resultTask.MapError(() => Task.FromResult<IError>(MappedError));
        var error = mapped is IFailure f ? f.Error : null;
        error.Should().Be(MappedError);
    }

    [Fact]
    public async Task MapError_OnValueTaskResultOfT_WithValueTaskFactory_ShouldReplaceError_WhenFailure()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Failure<int>(OriginalError));
        var mapped = await resultTask.MapError(() => ValueTask.FromResult<IError>(MappedError));
        var error = mapped is IFailure f ? f.Error : null;
        error.Should().Be(MappedError);
    }

    // --- Missing: Task<IResult> with ValueTask error mapper ---

    [Fact]
    public async Task MapError_OnTaskResult_WithValueTaskErrorMapper_ShouldMapCurrentError_WhenFailure()
    {
        var resultTask = Task.FromResult<IResult>(Result.Failure(OriginalError));
        var mapped = await resultTask.MapError(e =>
            ValueTask.FromResult<IError>(new DomainError("VT_ERR", e.Code))
        );
        var error = mapped is IFailure f ? f.Error : null;
        error!.Code.Should().Be("VT_ERR");
    }

    // --- Missing: Task<IResult<T>> with ValueTask factory and error mapper ---

    [Fact]
    public async Task MapError_OnTaskResultOfT_WithValueTaskFactory_ShouldReplaceError_WhenFailure()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Failure<int>(OriginalError));
        var mapped = await resultTask.MapError(() => ValueTask.FromResult<IError>(MappedError));
        var error = mapped is IFailure f ? f.Error : null;
        error.Should().Be(MappedError);
    }

    [Fact]
    public async Task MapError_OnTaskResultOfT_WithValueTaskErrorMapper_ShouldMapCurrentError_WhenFailure()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Failure<int>(OriginalError));
        var mapped = await resultTask.MapError(e =>
            ValueTask.FromResult<IError>(new DomainError("VT_T_ERR", e.Code))
        );
        var error = mapped is IFailure f ? f.Error : null;
        error!.Code.Should().Be("VT_T_ERR");
    }

    // --- Missing: ValueTask<IResult> with error mapper variants ---

    [Fact]
    public async Task MapError_OnValueTaskResult_WithTaskErrorMapper_ShouldMapCurrentError_WhenFailure()
    {
        var resultTask = ValueTask.FromResult<IResult>(Result.Failure(OriginalError));
        var mapped = await resultTask.MapError(e =>
            Task.FromResult<IError>(new DomainError("VTR_TEM", e.Code))
        );
        var error = mapped is IFailure f ? f.Error : null;
        error!.Code.Should().Be("VTR_TEM");
    }

    [Fact]
    public async Task MapError_OnValueTaskResult_WithValueTaskErrorMapper_ShouldMapCurrentError_WhenFailure()
    {
        var resultTask = ValueTask.FromResult<IResult>(Result.Failure(OriginalError));
        var mapped = await resultTask.MapError(e =>
            ValueTask.FromResult<IError>(new DomainError("VTR_VTEM", e.Code))
        );
        var error = mapped is IFailure f ? f.Error : null;
        error!.Code.Should().Be("VTR_VTEM");
    }

    // --- Missing: ValueTask<IResult<T>> with sync/Task/ValueTask error mappers ---

    [Fact]
    public async Task MapError_OnValueTaskResultOfT_WithSyncErrorMapper_ShouldMapCurrentError_WhenFailure()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Failure<int>(OriginalError));
        var mapped = await resultTask.MapError(e => (IError)new DomainError("VTT_SEM", e.Code));
        var error = mapped is IFailure f ? f.Error : null;
        error!.Code.Should().Be("VTT_SEM");
    }

    [Fact]
    public async Task MapError_OnValueTaskResultOfT_WithTaskErrorMapper_ShouldMapCurrentError_WhenFailure()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Failure<int>(OriginalError));
        var mapped = await resultTask.MapError(e =>
            Task.FromResult<IError>(new DomainError("VTT_TEM", e.Code))
        );
        var error = mapped is IFailure f ? f.Error : null;
        error!.Code.Should().Be("VTT_TEM");
    }

    [Fact]
    public async Task MapError_OnValueTaskResultOfT_WithValueTaskErrorMapper_ShouldMapCurrentError_WhenFailure()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Failure<int>(OriginalError));
        var mapped = await resultTask.MapError(e =>
            ValueTask.FromResult<IError>(new DomainError("VTT_VTEM", e.Code))
        );
        var error = mapped is IFailure f ? f.Error : null;
        error!.Code.Should().Be("VTT_VTEM");
    }
}
