namespace UmbracoMonolith.Monads.UnitTests;

public class UnwrapOrResultTests
{
    private static readonly DomainError Error = new("ERR", "fail");

    [Fact]
    public void UnwrapOr_ShouldReturnValue_WhenSuccess()
    {
        // Arrange
        IResult<int> result = Result.Success(42);

        // Act
        int? value = result.UnwrapOr(default);

        // Assert
        value.Should().Be(42);
    }

    [Fact]
    public void UnwrapOr_ShouldReturnDefault_WhenFailure()
    {
        // Arrange
        IResult<int> result = Result.Failure<int>(Error);

        // Act
        int? value = result.UnwrapOr(99);

        // Assert
        value.Should().Be(99);
    }

    [Fact]
    public void UnwrapOr_ShouldReturnNull_WhenFailureAndDefaultIsNull()
    {
        // Arrange
        IResult<string> result = Result.Failure<string>(Error);

        // Act
        var value = result.UnwrapOr(null);

        // Assert
        value.Should().BeNull();
    }

    // --- Task<IResult<T>> wrapper ---

    [Fact]
    public async Task UnwrapOr_OnTaskResultOfT_ShouldReturnValue_WhenSuccess()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Success<int>(42));
        int? value = await resultTask.UnwrapOr(default);
        value.Should().Be(42);
    }

    [Fact]
    public async Task UnwrapOr_OnTaskResultOfT_ShouldReturnDefault_WhenFailure()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Failure<int>(Error));
        int? value = await resultTask.UnwrapOr(99);
        value.Should().Be(99);
    }

    // --- ValueTask<IResult<T>> wrapper ---

    [Fact]
    public async Task UnwrapOr_OnValueTaskResultOfT_ShouldReturnValue_WhenSuccess()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Success<int>(7));
        int? value = await resultTask.UnwrapOr(default);
        value.Should().Be(7);
    }

    [Fact]
    public async Task UnwrapOr_OnValueTaskResultOfT_ShouldReturnDefault_WhenFailure()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Failure<int>(Error));
        int? value = await resultTask.UnwrapOr(77);
        value.Should().Be(77);
    }
}
