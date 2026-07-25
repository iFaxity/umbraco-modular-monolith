namespace UmbracoMonolith.Monads.UnitTests;

public class ResultTests
{
    // --- ToString ---

    [Fact]
    public void ToString_ShouldReturnSuccess_WhenSuccess()
    {
        // Arrange
        IResult result = Result.Success();

        // Act & Assert
        result.ToString().Should().Be("Success");
    }

    [Fact]
    public void ToString_ShouldReturnFailureRepresentation_WhenFailure()
    {
        // Arrange
        DomainError error = new("ERR_CODE", "Something failed");
        IResult result = Result.Failure(error);

        // Act & Assert
        result.ToString().Should().Be("Failure(ERR_CODE): Something failed");
    }

    // --- Failure guard ---

    [Fact]
    public void Failure_ShouldThrow_WhenErrorIsNull()
    {
        // Act & Assert
        var act = () => Result.Failure(null!);
        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void Failure_Constructor_ShouldWrapDomainError()
    {
        // Arrange
        DomainError error = new("CODE", "Message");

        // Act
        IResult result = Result.Failure(error);

        // Assert
        var extractedError = result is IFailure f ? f.Error : null;
        extractedError.Should().Be(error);
    }
}
