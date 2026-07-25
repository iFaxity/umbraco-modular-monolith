using System.Diagnostics;

namespace UmbracoMonolith.Monads.UnitTests;

public class ResultOfTTests
{
    [Fact]
    public void ImplicitOperator_ShouldWrapValueInSuccess()
    {
        // Act
        IResult<int> result = Result.Success(42);

        // Assert
        var value = result is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(42);
    }

    [Fact]
    public void ToString_ShouldReturnSuccessRepresentation_WhenSuccess()
    {
        // Arrange
        IResult<int> result = Result.Success<int>(7);

        // Act & Assert
        result.ToString().Should().Be("Success(7)");
    }

    [Fact]
    public void ToString_ShouldReturnFailureRepresentation_WhenFailure()
    {
        // Arrange
        DomainError error = new("ERR", "Something went wrong");
        IResult<int> result = Result.Failure<int>(error);

        // Act & Assert
        result.ToString().Should().Be("Failure(ERR): Something went wrong");
    }

    [Fact]
    public void PatternMatch_ShouldExtractValue_WhenSuccess()
    {
        // Arrange
        IResult<string> result = Result.Success("hello");

        // Act
        var value = result switch
        {
            ISuccess<string> s => s.Value,
            IFailure => null,
            _ => throw new InvalidOperationException(),
        };

        // Assert
        value.Should().Be("hello");
    }

    [Fact]
    public void PatternMatch_ShouldExtractError_WhenFailure()
    {
        // Arrange
        DomainError error = new("CODE", "Failure message");
        IResult<string> result = Result.Failure<string>(error);

        // Act
        var extracted = result switch
        {
            ISuccess<string> => null,
            IFailure f => f.Error,
            _ => throw new InvalidOperationException(),
        };

        // Assert
        extracted.Should().Be(error);
    }
}
