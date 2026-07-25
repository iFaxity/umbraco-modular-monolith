namespace UmbracoMonolith.Monads.UnitTests;

public class ToOptionTests
{
    [Fact]
    public void ToOption_ShouldReturnSome_WhenValueIsNotNull()
    {
        // Arrange
        var value = "hello";

        // Act
        IOption<string> option = value.ToOption();

        // Assert
        var extracted = option is ISome<string> s ? s.Value : null;
        extracted.Should().Be("hello");
    }

    [Fact]
    public async Task ToOption_WithTask_ShouldReturnSome_WhenTaskResultIsNotNull()
    {
        // Arrange
        var task = Task.FromResult<string?>("world");

        // Act
        var option = await task.ToOption();

        // Assert
        var value = option is ISome<string> s ? s.Value : null;
        value.Should().Be("world");
    }

    [Fact]
    public async Task ToOption_WithValueTask_ShouldReturnSome_WhenNotNull()
    {
        var task = ValueTask.FromResult<string?>("vt-hello");
        var option = await task.ToOption();
        var value = option is ISome<string> s ? s.Value : null;
        value.Should().Be("vt-hello");
    }

    [Fact]
    public async Task ToOption_WithValueTask_ShouldReturnNone_WhenNull()
    {
        var task = ValueTask.FromResult<string?>(null);
        var option = await task.ToOption();
        (option is INone).Should().BeTrue();
    }
}
