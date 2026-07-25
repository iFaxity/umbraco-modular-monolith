namespace UmbracoMonolith.Monads.UnitTests;

public class OptionNoneErrorTests
{
    [Fact]
    public void Constructor_ShouldSetCodeAndMessage()
    {
        // Arrange
        const string message = "Custom option none message";

        // Act
        OptionNoneError error = new(message);

        // Assert
        error.Code.Should().Be("OptionNoneError");
        error.Message.Should().Be(message);
    }

    [Fact]
    public void Default_ShouldHaveStandardMessage()
    {
        // Act
        var error = OptionNoneError.Default;

        // Assert
        error.Code.Should().Be("OptionNoneError");
        error.Message.Should().Be("The option is none.");
    }

    [Fact]
    public void Default_ShouldBeSameInstance()
    {
        // Act & Assert
        OptionNoneError.Default.Should().BeSameAs(OptionNoneError.Default);
    }

    [Fact]
    public void ToString_ShouldReturnFormattedString()
    {
        // Arrange
        OptionNoneError error = new("The option is none.");

        // Act
        var result = error.ToString();

        // Assert
        result.Should().Be("OptionNoneError: The option is none.");
    }
}
