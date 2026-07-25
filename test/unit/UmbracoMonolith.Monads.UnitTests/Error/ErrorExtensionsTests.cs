namespace UmbracoMonolith.Monads.UnitTests;

public class ErrorExtensionsTests
{
    [Fact]
    public void GetException_ShouldReturnException_WhenRuntimeError()
    {
        // Arrange
        var exception = new InvalidOperationException("Boom");
        IError error = new RuntimeError(exception);

        // Act
        var result = error.GetException();

        // Assert
        result.Should().Be(exception);
    }

    [Fact]
    public void GetException_ShouldReturnNull_WhenNotRuntimeError()
    {
        // Arrange
        IError error = new DomainError("CODE", "Message");

        // Act
        var result = error.GetException();

        // Assert
        result.Should().BeNull();
    }
}
