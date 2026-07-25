namespace UmbracoMonolith.Monads.UnitTests;

public class DomainErrorTests
{
    [Fact]
    public void Constructor_ShouldSetCodeAndMessage()
    {
        // Arrange
        const string code = "TEST_CODE";
        const string message = "This is a test message.";

        // Act
        DomainError error = new(code, message);

        // Assert
        error.Code.Should().Be(code);
        error.Message.Should().Be(message);
    }

    [Fact]
    public void Equals_ShouldReturnTrue_ForSameValues()
    {
        // Arrange
        DomainError error1 = new("SAME_CODE", "Same message.");
        DomainError error2 = new("SAME_CODE", "Same message.");
        DomainError error3 = new("SAME_CODE", "Different message.");

        // Act & Assert
        error1.Equals(error2).Should().BeTrue();
        error1.Should().Be(error2);

        error1.Equals(error3).Should().BeTrue();
        error1.Should().Be(error3);
    }

    [Fact]
    public void Equals_ShouldReturnFalse_ForDifferentCodes()
    {
        // Arrange
        DomainError error1 = new("CODE_1", "Message 1");
        DomainError error2 = new("CODE_2", "Message 1");

        // Act & Assert
        error1.Equals(error2).Should().BeFalse();
        error1.Should().NotBe(error2);
    }

    [Fact]
    public void Equals_ShouldReturnFalse_WhenComparedToNull()
    {
        // Arrange
        DomainError error = new("CODE", "Message");

        // Act & Assert
        error.Equals(null).Should().BeFalse();
    }

    [Fact]
    public void GetHashCode_ShouldBeSame_ForEqualObjects()
    {
        // Arrange
        DomainError error1 = new("SAME_CODE", "Same message.");
        DomainError error2 = new("SAME_CODE", "Same message.");

        // Act & Assert
        error1.GetHashCode().Should().Be(error2.GetHashCode());
    }

    [Theory]
    [InlineData("ERROR_CODE", "An error occurred.", "Error(ERROR_CODE): An error occurred.")]
    [InlineData("hello", "Someone stole my cookies.", "Error(hello): Someone stole my cookies.")]
    [InlineData(
        "SomeTYpeOfError",
        "Apples are not oranges.",
        "Error(SomeTYpeOfError): Apples are not oranges."
    )]
    public void ToString_ShouldReturnFormattedString(
        string errorCode,
        string errorMessage,
        string expected
    )
    {
        // Arrange
        DomainError error = new(errorCode, errorMessage);

        // Act
        var result = error.ToString();

        // Assert
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    public void Constructor_ShouldThrow_WhenCodeIsNullOrWhiteSpace(string code)
    {
        // Act & Assert
        var act = () => new DomainError(code, "Valid message");
        act.Should().Throw<ArgumentException>();
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    public void Constructor_ShouldThrow_WhenMessageIsNullOrWhiteSpace(string message)
    {
        // Act & Assert
        var act = () => new DomainError("VALID_CODE", message);
        act.Should().Throw<ArgumentException>();
    }
}
