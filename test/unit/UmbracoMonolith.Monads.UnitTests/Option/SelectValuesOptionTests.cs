namespace UmbracoMonolith.Monads.UnitTests;

public class SelectValuesOptionTests
{
    [Fact]
    public void SelectValues_ShouldExtractSomeValues_DiscardingNone()
    {
        // Arrange
        IOption<int>[] options =
        [
            Option.Some<int>(1),
            Option.None<int>(),
            Option.Some<int>(2),
            Option.None<int>(),
            Option.Some<int>(3),
        ];

        // Act
        var values = options.SelectValues();

        // Assert
        values.Should().BeEquivalentTo([1, 2, 3]);
    }

    [Fact]
    public void SelectValues_ShouldReturnEmpty_WhenAllNone()
    {
        // Arrange
        IOption<int>[] options = [Option.None<int>(), Option.None<int>()];

        // Act
        var values = options.SelectValues();

        // Assert
        values.Should().BeEmpty();
    }

    [Fact]
    public void SelectValues_ShouldReturnAllValues_WhenAllSome()
    {
        // Arrange
        IOption<string>[] options =
        [
            Option.Some<string>("a"),
            Option.Some<string>("b"),
            Option.Some<string>("c"),
        ];

        // Act
        var values = options.SelectValues();

        // Assert
        values.Should().BeEquivalentTo(["a", "b", "c"]);
    }

    [Fact]
    public async Task SelectValues_OnTaskEnumerable_ShouldExtractSomeValues()
    {
        // Arrange
        var optionsTask = Task.FromResult<IEnumerable<IOption<int>>>([
            Option.Some<int>(10),
            Option.None<int>(),
            Option.Some<int>(20),
        ]);

        // Act
        var values = await optionsTask.SelectValues();

        // Assert
        values.Should().BeEquivalentTo([10, 20]);
    }

    [Fact]
    public async Task SelectValues_OnValueTaskEnumerable_ShouldExtractSomeValues()
    {
        var optionsTask = ValueTask.FromResult<IEnumerable<IOption<int>>>([
            Option.Some<int>(1),
            Option.None<int>(),
            Option.Some<int>(3),
        ]);
        var values = await optionsTask.SelectValues();
        values.Should().BeEquivalentTo([1, 3]);
    }
}
