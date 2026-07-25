namespace UmbracoMonolith.Monads.UnitTests;

public class MapResultTests
{
    private static readonly DomainError Error = new("ERR", "fail");

    // --- Result.Map ---

    [Fact]
    public void Map_WithFunc_ShouldCallFunc_WhenSuccess()
    {
        // Arrange
        IResult result = Result.Success();
        var called = false;

        // Act
        var mapped = result.Map(() =>
        {
            called = true;
            return "hello";
        });

        // Assert
        called.Should().BeTrue();
        var value = mapped is ISuccess<string> s ? s.Value : null;
        value.Should().Be("hello");
    }

    [Fact]
    public void Map_WithFunc_ShouldNotCallFunc_WhenFailure()
    {
        // Arrange
        IResult result = Result.Failure(Error);
        var called = false;

        // Act
        result.Map(() =>
        {
            called = true;
            return "hello";
        });

        // Assert
        called.Should().BeFalse();
    }

    [Fact]
    public async Task Map_WithAsyncFunc_ShouldReturnSuccess_WhenSuccess()
    {
        // Arrange
        IResult result = Result.Success();

        // Act
        var mapped = await result.Map(() => Task.FromResult("async"));

        // Assert
        var value = mapped is ISuccess<string> s ? s.Value : null;
        value.Should().Be("async");
    }

    [Fact]
    public async Task Map_WithAsyncFunc_ShouldReturnFailure_WhenFailure()
    {
        IResult result = Result.Failure(Error);
        var called = false;
        var mapped = await result.Map(() =>
        {
            called = true;
            return Task.FromResult("async");
        });
        called.Should().BeFalse();
        var error = mapped is IFailure f ? f.Error : null;
        error.Should().Be(Error);
    }

    // --- IResult<T>.Map ---

    [Fact]
    public void Map_OnResultOfT_ShouldTransformValue_WhenSuccess()
    {
        // Arrange
        IResult<int> result = Result.Success(5);

        // Act
        var mapped = result.Map(x => x.ToString());

        // Assert
        var value = mapped is ISuccess<string> s ? s.Value : null;
        value.Should().Be("5");
    }

    [Fact]
    public void Map_OnResultOfT_ShouldPropagateFailure_WhenFailure()
    {
        // Arrange
        IResult<int> result = Result.Failure<int>(Error);

        // Act
        var mapped = result.Map(x => x.ToString());

        // Assert
        var error = mapped is IFailure f ? f.Error : null;
        error.Should().Be(Error);
    }

    [Fact]
    public async Task Map_OnResultOfT_WithAsyncMapper_ShouldTransformValue_WhenSuccess()
    {
        // Arrange
        IResult<int> result = Result.Success(7);

        // Act
        var mapped = await result.Map(x => Task.FromResult(x.ToString()));

        // Assert
        var value = mapped is ISuccess<string> s ? s.Value : null;
        value.Should().Be("7");
    }

    [Fact]
    public async Task Map_OnResultOfT_WithAsyncMapper_ShouldPropagateFailure_WhenFailure()
    {
        IResult<int> result = Result.Failure<int>(Error);
        var called = false;
        var mapped = await result.Map(x =>
        {
            called = true;
            return Task.FromResult(x.ToString());
        });
        called.Should().BeFalse();
        var error = mapped is IFailure f ? f.Error : null;
        error.Should().Be(Error);
    }

    // --- Task<IResult> wrappers ---

    [Fact]
    public async Task Map_OnTaskResult_WithFactory_ShouldReturnSuccess_WhenSuccess()
    {
        var resultTask = Task.FromResult<IResult>(Result.Success());
        var mapped = await resultTask.Map(() => "hello");
        var value = mapped is ISuccess<string> s ? s.Value : null;
        value.Should().Be("hello");
    }

    [Fact]
    public async Task Map_OnTaskResult_WithAsyncFactory_ShouldReturnSuccess_WhenSuccess()
    {
        var resultTask = Task.FromResult<IResult>(Result.Success());
        var mapped = await resultTask.Map(() => Task.FromResult("async"));
        var value = mapped is ISuccess<string> s ? s.Value : null;
        value.Should().Be("async");
    }

    // --- Task<IResult<T>> wrappers ---

    [Fact]
    public async Task Map_OnTaskResultOfT_WithMapper_ShouldTransformValue_WhenSuccess()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Success<int>(3));
        var mapped = await resultTask.Map(x => x.ToString());
        var value = mapped is ISuccess<string> s ? s.Value : null;
        value.Should().Be("3");
    }

    [Fact]
    public async Task Map_OnTaskResultOfT_WithAsyncMapper_ShouldTransformValue_WhenSuccess()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Success<int>(4));
        var mapped = await resultTask.Map(x => Task.FromResult(x.ToString()));
        var value = mapped is ISuccess<string> s ? s.Value : null;
        value.Should().Be("4");
    }

    // --- Result.Map with ValueTask mapper ---

    [Fact]
    public async Task Map_OnResult_WithValueTaskMapper_ShouldReturnMappedValue_WhenSuccess()
    {
        IResult result = Result.Success();
        var mapped = await result.Map(() => ValueTask.FromResult("vt-ok"));
        var value = mapped is ISuccess<string> s ? s.Value : null;
        value.Should().Be("vt-ok");
    }

    // --- IResult<T>.Map with ValueTask mapper ---

    [Fact]
    public async Task Map_OnResultOfT_WithValueTaskMapper_ShouldTransformValue_WhenSuccess()
    {
        IResult<int> result = Result.Success(5);
        var mapped = await result.Map(x => ValueTask.FromResult(x.ToString()));
        var value = mapped is ISuccess<string> s ? s.Value : null;
        value.Should().Be("5");
    }

    // --- Task<IResult> receiver with ValueTask mapper ---

    [Fact]
    public async Task Map_OnTaskResult_WithValueTaskMapper_ShouldReturnMappedValue_WhenSuccess()
    {
        var resultTask = Task.FromResult<IResult>(Result.Success());
        var mapped = await resultTask.Map(() => ValueTask.FromResult("vt-task-ok"));
        var value = mapped is ISuccess<string> s ? s.Value : null;
        value.Should().Be("vt-task-ok");
    }

    // --- Task<IResult<T>> receiver with ValueTask mapper ---

    [Fact]
    public async Task Map_OnTaskResultOfT_WithValueTaskMapper_ShouldTransformValue_WhenSuccess()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Success<int>(6));
        var mapped = await resultTask.Map(x => ValueTask.FromResult(x.ToString()));
        var value = mapped is ISuccess<string> s ? s.Value : null;
        value.Should().Be("6");
    }

    // --- Missing: Failure paths for ValueTask mapper overloads ---

    [Fact]
    public async Task Map_OnResult_WithValueTaskMapper_ShouldPropagateFailure_WhenFailure()
    {
        IResult result = Result.Failure(Error);
        var called = false;
        var mapped = await result.Map(() =>
        {
            called = true;
            return ValueTask.FromResult("vt");
        });
        called.Should().BeFalse();
        var error = mapped is IFailure f ? f.Error : null;
        error.Should().Be(Error);
    }

    [Fact]
    public async Task Map_OnResultOfT_WithValueTaskMapper_ShouldPropagateFailure_WhenFailure()
    {
        IResult<int> result = Result.Failure<int>(Error);
        var called = false;
        var mapped = await result.Map(x =>
        {
            called = true;
            return ValueTask.FromResult(x.ToString());
        });
        called.Should().BeFalse();
        var error = mapped is IFailure f ? f.Error : null;
        error.Should().Be(Error);
    }

    // --- ValueTask<IResult> receiver ---

    [Fact]
    public async Task Map_OnValueTaskResult_WithSyncMapper_ShouldReturnMappedValue_WhenSuccess()
    {
        var resultTask = ValueTask.FromResult<IResult>(Result.Success());
        var mapped = await resultTask.Map(() => "vt-rec-ok");
        var value = mapped is ISuccess<string> s ? s.Value : null;
        value.Should().Be("vt-rec-ok");
    }

    [Fact]
    public async Task Map_OnValueTaskResult_WithTaskMapper_ShouldReturnMappedValue_WhenSuccess()
    {
        var resultTask = ValueTask.FromResult<IResult>(Result.Success());
        var mapped = await resultTask.Map(() => Task.FromResult("vt-rec-task"));
        var value = mapped is ISuccess<string> s ? s.Value : null;
        value.Should().Be("vt-rec-task");
    }

    [Fact]
    public async Task Map_OnValueTaskResult_WithValueTaskMapper_ShouldReturnMappedValue_WhenSuccess()
    {
        var resultTask = ValueTask.FromResult<IResult>(Result.Success());
        var mapped = await resultTask.Map(() => ValueTask.FromResult("vt-rec-vt"));
        var value = mapped is ISuccess<string> s ? s.Value : null;
        value.Should().Be("vt-rec-vt");
    }

    // --- ValueTask<IResult<T>> receiver ---

    [Fact]
    public async Task Map_OnValueTaskResultOfT_WithSyncMapper_ShouldTransformValue_WhenSuccess()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Success<int>(7));
        var mapped = await resultTask.Map(x => x.ToString());
        var value = mapped is ISuccess<string> s ? s.Value : null;
        value.Should().Be("7");
    }

    [Fact]
    public async Task Map_OnValueTaskResultOfT_WithTaskMapper_ShouldTransformValue_WhenSuccess()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Success<int>(8));
        var mapped = await resultTask.Map(x => Task.FromResult(x.ToString()));
        var value = mapped is ISuccess<string> s ? s.Value : null;
        value.Should().Be("8");
    }

    [Fact]
    public async Task Map_OnValueTaskResultOfT_WithValueTaskMapper_ShouldTransformValue_WhenSuccess()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Success<int>(9));
        var mapped = await resultTask.Map(x => ValueTask.FromResult(x.ToString()));
        var value = mapped is ISuccess<string> s ? s.Value : null;
        value.Should().Be("9");
    }
}
