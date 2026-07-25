namespace UmbracoMonolith.Monads.UnitTests;

public class OptionTests
{
    [Fact]
    public void ImplicitOperator_ShouldWrapValueInSome()
    {
        // Act
        IOption<int> option = Option.Some(42);

        // Assert
        (option is ISome<int> { Value: 42 })
            .Should()
            .BeTrue();
    }

    [Fact]
    public void From_ShouldReturnSome_WhenValueIsNotNull()
    {
        // Act
        IOption<string> option = Option.From<string>("hello");

        // Assert
        var value = option is ISome<string> s ? s.Value : null;
        value.Should().Be("hello");
    }

    [Fact]
    public void From_WithFactory_ShouldReturnSome_WhenFactoryReturnsNonNull()
    {
        // Act
        IOption<string> option = Option.From<string>(() => "world");

        // Assert
        var value = option is ISome<string> s ? s.Value : null;
        value.Should().Be("world");
    }

    [Fact]
    public void None_ShouldMatchNoneCase_WhenConstructedDirectly()
    {
        // Arrange
        IOption<int> option = Option.None<int>();

        // Act & Assert
        (option is INone)
            .Should()
            .BeTrue();
    }

    [Fact]
    public void ToString_ShouldReturnSomeRepresentation_WhenSome()
    {
        // Arrange
        IOption<int> option = Option.Some(99);

        // Act
        var result = option.ToString();

        // Assert
        result.Should().Be("Some(99)");
    }

    [Fact]
    public void ToString_ShouldReturnNone_WhenNone()
    {
        // Arrange
        IOption<int> option = Option.None<int>();

        // Act
        var result = option.ToString();

        // Assert
        result.Should().Be("None");
    }

    [Fact]
    public void From_ShouldReturnNone_WhenValueIsNull()
    {
        IOption<string> option = Option.From<string>((string?)null);
        (option is INone).Should().BeTrue();
    }
}
