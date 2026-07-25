namespace UmbracoMonolith.Monads.UnitTests;

public class AggregateErrorTests
{
    [Fact]
    public void Constructor_ShouldSetErrorsAndDefaultMessage()
    {
        // Arrange
        IError[] innerErrors =
        [
            new DomainError("CODE_1", "First"),
            new DomainError("CODE_2", "Second"),
        ];

        // Act
        AggregateError error = new(innerErrors);

        // Assert
        error.Code.Should().Be("AggregateError");
        error.Message.Should().Be("Multiple errors occurred");
        error.Errors.Should().BeEquivalentTo(innerErrors);
    }

    [Fact]
    public void Constructor_WithMessage_ShouldSetErrorsAndCustomMessage()
    {
        // Arrange
        const string message = "Custom aggregate message";
        IError[] innerErrors =
        [
            new DomainError("CODE_1", "First"),
            new DomainError("CODE_2", "Second"),
        ];

        // Act
        AggregateError error = new(message, innerErrors);

        // Assert
        error.Code.Should().Be("AggregateError");
        error.Message.Should().Be(message);
        error.Errors.Should().BeEquivalentTo(innerErrors);
    }

    [Fact]
    public void Constructor_ShouldThrow_WhenInnerErrorsIsNull()
    {
        // Act & Assert
        var act = () => new AggregateError(null!);
        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void Constructor_WithMessage_ShouldThrow_WhenInnerErrorsIsNull()
    {
        // Act & Assert
        var act = () => new AggregateError("Message", null!);
        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void Errors_ShouldContainAllInnerErrors()
    {
        // Arrange
        DomainError first = new("CODE_1", "First error");
        DomainError second = new("CODE_2", "Second error");
        DomainError third = new("CODE_3", "Third error");

        // Act
        AggregateError error = new([first, second, third]);

        // Assert
        error.Errors.Should().HaveCount(3);
        error.Errors.Should().Contain(first);
        error.Errors.Should().Contain(second);
        error.Errors.Should().Contain(third);
    }

    [Fact]
    public void Errors_ShouldNotExposeBackingArray()
    {
        DomainError original = new("CODE", "original");
        AggregateError error = new([original]);

        var downcast = error.Errors as IError[];

        downcast.Should().BeNull();
    }
}
