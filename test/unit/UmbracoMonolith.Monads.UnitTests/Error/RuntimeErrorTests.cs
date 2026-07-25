namespace UmbracoMonolith.Monads.UnitTests;

public class RuntimeErrorTests
{
    [Fact]
    public void Constructor_ShouldSetCodeAndMessage()
    {
        // Arrange
        var exception = new Exception("Something went wrong");

        // Act
        RuntimeError error = new(exception);

        // Assert
        error.Code.Should().Be("RuntimeError");
        error.Message.Should().Be(exception.Message);
    }

    [Fact]
    public void Constructor_ShouldSetException()
    {
        // Arrange
        var exception = new InvalidOperationException("Boom");

        // Act
        RuntimeError error = new(exception);

        // Assert
        error.Exception.Should().Be(exception);
    }

    [Fact]
    public void Constructor_ShouldThrow_WhenExceptionIsNull()
    {
        // Act & Assert
        var act = () => new RuntimeError(null!);
        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void ToString_ShouldReturnFormattedString()
    {
        // Arrange
        var exception = new Exception("Unexpected failure");
        RuntimeError error = new(exception);

        // Act
        var result = error.ToString();

        // Assert
        result.Should().Be($"RuntimeError: {exception.Message}");
    }
}
