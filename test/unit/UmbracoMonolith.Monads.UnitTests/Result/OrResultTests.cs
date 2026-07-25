namespace UmbracoMonolith.Monads.UnitTests;

public class OrResultTests
{
    private static readonly DomainError Error = new("ERR", "fail");
    private static readonly DomainError FallbackError = new("FALLBACK", "fallback");

    // --- Result.Or ---

    [Fact]
    public void Or_ShouldReturnSelf_WhenSuccess()
    {
        // Arrange
        IResult result = Result.Success();
        IResult other = Result.Failure(FallbackError);

        // Act
        var returned = result.Or(other);

        // Assert
        (returned is ISuccess)
            .Should()
            .BeTrue();
    }

    [Fact]
    public void Or_ShouldReturnOther_WhenFailure()
    {
        // Arrange
        IResult result = Result.Failure(Error);
        IResult other = Result.Success();

        // Act
        var returned = result.Or(other);

        // Assert
        (returned is ISuccess)
            .Should()
            .BeTrue();
    }

    // --- IResult<T>.Or ---

    [Fact]
    public void Or_OnResultOfT_ShouldReturnSelf_WhenSuccess()
    {
        // Arrange
        IResult<int> result = Result.Success(10);
        IResult<int> other = Result.Success(99);

        // Act
        var returned = result.Or(other);

        // Assert
        var value = returned is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(10);
    }

    [Fact]
    public void Or_OnResultOfT_ShouldReturnOther_WhenFailure()
    {
        // Arrange
        IResult<int> result = Result.Failure<int>(Error);
        IResult<int> other = Result.Success(99);

        // Act
        var returned = result.Or(other);

        // Assert
        var value = returned is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(99);
    }

    // --- Task<IResult> wrapper ---

    [Fact]
    public async Task Or_OnTaskResult_ShouldReturnOther_WhenFailure()
    {
        var resultTask = Task.FromResult<IResult>(Result.Failure(Error));
        var returned = await resultTask.Or(Result.Success());
        (returned is ISuccess).Should().BeTrue();
    }

    // --- Task<IResult<T>> wrapper ---

    [Fact]
    public async Task Or_OnTaskResultOfT_ShouldReturnOther_WhenFailure()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Failure<int>(Error));
        var returned = await resultTask.Or(Result.Success<int>(99));
        var value = returned is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(99);
    }

    // --- ValueTask<IResult> wrapper ---

    [Fact]
    public async Task Or_OnValueTaskResult_ShouldReturnSelf_WhenSuccess()
    {
        var resultTask = ValueTask.FromResult<IResult>(Result.Success());
        var returned = await resultTask.Or(Result.Failure(FallbackError));
        (returned is ISuccess).Should().BeTrue();
    }

    [Fact]
    public async Task Or_OnValueTaskResult_ShouldReturnOther_WhenFailure()
    {
        var resultTask = ValueTask.FromResult<IResult>(Result.Failure(Error));
        var returned = await resultTask.Or(Result.Success());
        (returned is ISuccess).Should().BeTrue();
    }

    // --- ValueTask<IResult<T>> wrapper ---

    [Fact]
    public async Task Or_OnValueTaskResultOfT_ShouldReturnOther_WhenFailure()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Failure<int>(Error));
        var returned = await resultTask.Or(Result.Success<int>(77));
        var value = returned is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(77);
    }
}
