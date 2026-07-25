namespace UmbracoMonolith.Monads.UnitTests;

public class AndResultTests
{
    private static readonly DomainError Error = new("ERR", "fail");

    [Fact]
    public void And_ShouldReturnOther_WhenSuccess()
    {
        // Arrange
        IResult result = Result.Success();
        IResult<int> other = Result.Success(42);

        // Act
        var chained = result.And(other);

        // Assert
        var value = chained is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(42);
    }

    [Fact]
    public void And_ShouldPropagateFailure_WhenFailure()
    {
        // Arrange
        IResult result = Result.Failure(Error);
        IResult<int> other = Result.Success(42);

        // Act
        var chained = result.And(other);

        // Assert
        var error = chained is IFailure f ? f.Error : null;
        error.Should().Be(Error);
    }

    [Fact]
    public void And_ShouldReturnOther_WhenOtherIsFailure()
    {
        // Arrange
        IResult result = Result.Success();
        DomainError otherError = new("OTHER", "other");
        IResult<int> other = Result.Failure<int>(otherError);

        // Act
        var chained = result.And(other);

        // Assert
        var error = chained is IFailure f ? f.Error : null;
        error.Should().Be(otherError);
    }

    [Fact]
    public async Task And_OnTaskResult_ShouldReturnOther_WhenSuccess()
    {
        var resultTask = Task.FromResult<IResult>(Result.Success());
        IResult<int> other = Result.Success(7);
        var chained = await resultTask.And(other);
        var value = chained is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(7);
    }

    [Fact]
    public async Task And_OnTaskResult_ShouldPropagateFailure_WhenFailure()
    {
        var resultTask = Task.FromResult<IResult>(Result.Failure(Error));
        IResult<int> other = Result.Success(7);
        var chained = await resultTask.And(other);
        var error = chained is IFailure f ? f.Error : null;
        error.Should().Be(Error);
    }

    [Fact]
    public async Task And_OnValueTaskResult_ShouldReturnOther_WhenSuccess()
    {
        var resultTask = ValueTask.FromResult<IResult>(Result.Success());
        IResult<int> other = Result.Success(9);
        var chained = await resultTask.And(other);
        var value = chained is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(9);
    }

    [Fact]
    public async Task And_OnValueTaskResult_ShouldPropagateFailure_WhenFailure()
    {
        var resultTask = ValueTask.FromResult<IResult>(Result.Failure(Error));
        IResult<int> other = Result.Success(9);
        var chained = await resultTask.And(other);
        var error = chained is IFailure f ? f.Error : null;
        error.Should().Be(Error);
    }
}
