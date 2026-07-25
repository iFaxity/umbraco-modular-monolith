namespace UmbracoMonolith.Monads.UnitTests;

public class RecoverWithResultTests
{
    private static readonly DomainError Error = new("ERR", "fail");

    [Fact]
    public void RecoverWith_ShouldReturnSelf_WhenSuccess()
    {
        // Arrange
        IResult<int> result = Result.Success(5);

        // Act
        var recovered = result.RecoverWith(99);

        // Assert
        var value = recovered is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(5);
    }

    [Fact]
    public void RecoverWith_ShouldReturnNewValue_WhenFailure()
    {
        // Arrange
        IResult<int> result = Result.Failure<int>(Error);

        // Act
        var recovered = result.RecoverWith(99);

        // Assert
        var value = recovered is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(99);
    }

    [Fact]
    public void RecoverWith_WithFactory_ShouldReturnNewValue_WhenFailure()
    {
        // Arrange
        IResult<int> result = Result.Failure<int>(Error);

        // Act
        var recovered = result.RecoverWith(() => 42);

        // Assert
        var value = recovered is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(42);
    }

    [Fact]
    public void RecoverWith_WithFactory_ShouldNotCallFactory_WhenSuccess()
    {
        // Arrange
        IResult<int> result = Result.Success(7);
        var called = false;

        // Act
        result.RecoverWith(() =>
        {
            called = true;
            return 99;
        });

        // Assert
        called.Should().BeFalse();
    }

    [Fact]
    public void RecoverWith_WithErrorMapper_ShouldReturnSelf_WhenSuccess()
    {
        IResult<int> result = Result.Success(42);
        var recovered = result.RecoverWith(e => -1);
        var value = recovered is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(42);
    }

    [Fact]
    public void RecoverWith_WithErrorMapper_ShouldReceiveError_WhenFailure()
    {
        // Arrange
        IResult<string> result = Result.Failure<string>(Error);

        // Act
        var recovered = result.RecoverWith(e => e.Code + "_recovered");

        // Assert
        var value = recovered is ISuccess<string> s ? s.Value : null;
        value.Should().Be("ERR_recovered");
    }

    [Fact]
    public async Task RecoverWith_WithAsyncFactory_ShouldReturnSelf_WhenSuccess()
    {
        IResult<int> result = Result.Success(7);
        var called = false;
        var recovered = await result.RecoverWith(() =>
        {
            called = true;
            return Task.FromResult(999);
        });
        var value = recovered is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(7);
        called.Should().BeFalse();
    }

    [Fact]
    public async Task RecoverWith_WithAsyncErrorMapper_ShouldReturnSelf_WhenSuccess()
    {
        IResult<string> result = Result.Success<string>("original");
        var called = false;
        var recovered = await result.RecoverWith(e =>
        {
            called = true;
            return Task.FromResult("replaced");
        });
        var value = recovered is ISuccess<string> s ? s.Value : null;
        value.Should().Be("original");
        called.Should().BeFalse();
    }

    [Fact]
    public async Task RecoverWith_WithAsyncFactory_ShouldReturnNewValue_WhenFailure()
    {
        // Arrange
        IResult<int> result = Result.Failure<int>(Error);

        // Act
        var recovered = await result.RecoverWith(() => Task.FromResult(100));

        // Assert
        var value = recovered is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(100);
    }

    [Fact]
    public async Task RecoverWith_WithAsyncErrorMapper_ShouldReturnMappedValue_WhenFailure()
    {
        // Arrange
        IResult<string> result = Result.Failure<string>(Error);

        // Act
        var recovered = await result.RecoverWith(e => Task.FromResult(e.Code + "_async"));

        // Assert
        var value = recovered is ISuccess<string> s ? s.Value : null;
        value.Should().Be("ERR_async");
    }

    // --- Task<IResult<T>> wrappers ---

    [Fact]
    public async Task RecoverWith_OnTaskResultOfT_WithValue_ShouldReturnValue_WhenFailure()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Failure<int>(Error));
        var recovered = await resultTask.RecoverWith(99);
        var value = recovered is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(99);
    }

    [Fact]
    public async Task RecoverWith_OnTaskResultOfT_WithFactory_ShouldReturnValue_WhenFailure()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Failure<int>(Error));
        var recovered = await resultTask.RecoverWith(() => 42);
        var value = recovered is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(42);
    }

    [Fact]
    public async Task RecoverWith_OnTaskResultOfT_WithErrorMapper_ShouldReturnValue_WhenFailure()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Failure<int>(Error));
        var recovered = await resultTask.RecoverWith(e => e.Code.Length);
        var value = recovered is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(3);
    }

    [Fact]
    public async Task RecoverWith_OnTaskResultOfT_WithAsyncFactory_ShouldReturnValue_WhenFailure()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Failure<int>(Error));
        var recovered = await resultTask.RecoverWith(() => Task.FromResult(77));
        var value = recovered is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(77);
    }

    [Fact]
    public async Task RecoverWith_OnTaskResultOfT_WithAsyncErrorMapper_ShouldReturnValue_WhenFailure()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Failure<int>(Error));
        var recovered = await resultTask.RecoverWith(e => Task.FromResult(e.Code.Length));
        var value = recovered is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(3);
    }

    // --- ValueTask functor overloads on Task<IResult<T>> ---

    [Fact]
    public async Task RecoverWith_OnTaskResultOfT_WithValueTaskFactory_ShouldReturnValue_WhenFailure()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Failure<int>(Error));
        var recovered = await resultTask.RecoverWith(() => ValueTask.FromResult(55));
        var value = recovered is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(55);
    }

    [Fact]
    public async Task RecoverWith_OnTaskResultOfT_WithValueTaskErrorMapper_ShouldReturnMappedValue_WhenFailure()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Failure<int>(Error));
        var recovered = await resultTask.RecoverWith(e => ValueTask.FromResult(e.Code.Length));
        var value = recovered is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(3);
    }

    // --- ValueTask functor overloads on sync IResult<T> ---

    [Fact]
    public async Task RecoverWith_OnResultOfT_WithValueTaskFactory_ShouldReturnValue_WhenFailure()
    {
        IResult<int> result = Result.Failure<int>(Error);
        var recovered = await result.RecoverWith(() => ValueTask.FromResult(99));
        var value = recovered is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(99);
    }

    [Fact]
    public async Task RecoverWith_OnResultOfT_WithValueTaskErrorMapper_ShouldReturnValue_WhenFailure()
    {
        IResult<int> result = Result.Failure<int>(Error);
        var recovered = await result.RecoverWith(e => ValueTask.FromResult(e.Code.Length));
        var value = recovered is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(3);
    }

    // --- Missing: Success paths for ValueTask functor overloads ---

    [Fact]
    public async Task RecoverWith_OnResultOfT_WithValueTaskFactory_ShouldReturnSelf_WhenSuccess()
    {
        IResult<int> result = Result.Success(7);
        var called = false;
        var recovered = await result.RecoverWith(() =>
        {
            called = true;
            return ValueTask.FromResult(99);
        });
        called.Should().BeFalse();
        var value = recovered is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(7);
    }

    [Fact]
    public async Task RecoverWith_OnResultOfT_WithValueTaskErrorMapper_ShouldReturnSelf_WhenSuccess()
    {
        IResult<string> result = Result.Success<string>("keep");
        var called = false;
        var recovered = await result.RecoverWith(e =>
        {
            called = true;
            return ValueTask.FromResult("replaced");
        });
        called.Should().BeFalse();
        var value = recovered is ISuccess<string> s ? s.Value : null;
        value.Should().Be("keep");
    }

    // --- ValueTask<IResult<T>> receiver ---

    [Fact]
    public async Task RecoverWith_OnValueTaskResultOfT_WithSyncValue_ShouldReturnValue_WhenFailure()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Failure<int>(Error));
        var recovered = await resultTask.RecoverWith(55);
        var value = recovered is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(55);
    }

    [Fact]
    public async Task RecoverWith_OnValueTaskResultOfT_WithSyncValue_ShouldReturnSelf_WhenSuccess()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Success<int>(7));
        var recovered = await resultTask.RecoverWith(0);
        var value = recovered is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(7);
    }

    [Fact]
    public async Task RecoverWith_OnValueTaskResultOfT_WithSyncFactory_ShouldReturnValue_WhenFailure()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Failure<int>(Error));
        var recovered = await resultTask.RecoverWith(() => 66);
        var value = recovered is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(66);
    }

    [Fact]
    public async Task RecoverWith_OnValueTaskResultOfT_WithSyncErrorMapper_ShouldReturnValue_WhenFailure()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Failure<int>(Error));
        var recovered = await resultTask.RecoverWith(e => e.Code.Length);
        var value = recovered is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(3);
    }

    [Fact]
    public async Task RecoverWith_OnValueTaskResultOfT_WithAsyncFactory_ShouldReturnValue_WhenFailure()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Failure<int>(Error));
        var recovered = await resultTask.RecoverWith(() => Task.FromResult(77));
        var value = recovered is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(77);
    }

    [Fact]
    public async Task RecoverWith_OnValueTaskResultOfT_WithAsyncErrorMapper_ShouldReturnMappedValue_WhenFailure()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Failure<int>(Error));
        var recovered = await resultTask.RecoverWith(e => Task.FromResult(e.Code.Length));
        var value = recovered is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(3);
    }

    [Fact]
    public async Task RecoverWith_OnValueTaskResultOfT_WithValueTaskFactory_ShouldReturnValue_WhenFailure()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Failure<int>(Error));
        var recovered = await resultTask.RecoverWith(() => ValueTask.FromResult(88));
        var value = recovered is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(88);
    }

    [Fact]
    public async Task RecoverWith_OnValueTaskResultOfT_WithValueTaskErrorMapper_ShouldReturnValue_WhenFailure()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Failure<int>(Error));
        var recovered = await resultTask.RecoverWith(e => ValueTask.FromResult(e.Code.Length));
        var value = recovered is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(3);
    }
}
