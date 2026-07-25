namespace UmbracoMonolith.Monads.UnitTests;

public class SelectValuesResultTests
{
    private static readonly DomainError Error = new("ERR", "fail");

    [Fact]
    public void SelectValues_ShouldExtractSuccessValues_DiscardingFailures()
    {
        // Arrange
        IResult<int>[] results =
        [
            Result.Success<int>(1),
            Result.Failure<int>(Error),
            Result.Success<int>(2),
            Result.Failure<int>(Error),
            Result.Success<int>(3),
        ];

        // Act
        var values = results.SelectValues();

        // Assert
        values.Should().BeEquivalentTo([1, 2, 3]);
    }

    [Fact]
    public void SelectValues_ShouldReturnEmpty_WhenAllFailures()
    {
        // Arrange
        IResult<int>[] results = [Result.Failure<int>(Error), Result.Failure<int>(Error)];

        // Act
        var values = results.SelectValues();

        // Assert
        values.Should().BeEmpty();
    }

    [Fact]
    public void SelectValues_ShouldReturnAllValues_WhenAllSuccess()
    {
        // Arrange
        IResult<string>[] results =
        [
            Result.Success<string>("a"),
            Result.Success<string>("b"),
            Result.Success<string>("c"),
        ];

        // Act
        var values = results.SelectValues();

        // Assert
        values.Should().BeEquivalentTo(["a", "b", "c"]);
    }

    [Fact]
    public async Task SelectValues_OnTaskResultOfT_ShouldExtractValues()
    {
        var resultsTask = Task.FromResult<IEnumerable<IResult<int>>>([
            Result.Success<int>(10),
            Result.Failure<int>(Error),
            Result.Success<int>(20),
        ]);
        var values = await resultsTask.SelectValues();
        values.Should().BeEquivalentTo([10, 20]);
    }

    [Fact]
    public async Task SelectValues_OnValueTaskResultOfT_ShouldExtractValues()
    {
        var resultsTask = ValueTask.FromResult<IEnumerable<IResult<int>>>([
            Result.Success<int>(1),
            Result.Failure<int>(Error),
            Result.Success<int>(3),
        ]);
        var values = await resultsTask.SelectValues();
        values.Should().BeEquivalentTo([1, 3]);
    }
}
