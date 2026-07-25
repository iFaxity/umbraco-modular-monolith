namespace UmbracoMonolith.Monads.UnitTests;

public class SelectErrorsResultTests
{
    private static readonly DomainError Error1 = new("ERR1", "first");
    private static readonly DomainError Error2 = new("ERR2", "second");

    // --- IEnumerable<IResult<T>> ---

    [Fact]
    public void SelectErrors_OnResultOfT_ShouldExtractErrors_DiscardingSuccesses()
    {
        // Arrange
        IResult<string>[] results =
        [
            Result.Success<string>("a"),
            Result.Failure<string>(Error1),
            Result.Success<string>("b"),
            Result.Failure<string>(Error2),
        ];

        // Act
        var errors = results.SelectErrors();

        // Assert
        errors.Should().BeEquivalentTo([Error1, Error2]);
    }

    [Fact]
    public void SelectErrors_OnResultOfT_ShouldReturnEmpty_WhenAllSuccesses()
    {
        // Arrange
        IResult<string>[] results = [Result.Success<string>("a"), Result.Success<string>("b")];

        // Act
        var errors = results.SelectErrors();

        // Assert
        errors.Should().BeEmpty();
    }

    [Fact]
    public async Task SelectErrors_OnTaskResultOfT_ShouldExtractErrors()
    {
        // Arrange
        var resultsTask = Task.FromResult<IEnumerable<IResult<string>>>([
            Result.Success<string>("a"),
            Result.Failure<string>(Error1),
        ]);

        // Act
        var errors = await resultsTask.SelectErrors();

        // Assert
        errors.Should().ContainSingle().Which.Should().Be(Error1);
    }

    [Fact]
    public void SelectErrors_ShouldExtractErrors_DiscardingSuccesses()
    {
        // Arrange
        IResult[] results =
        [
            Result.Success(),
            Result.Failure(Error1),
            Result.Success(),
            Result.Failure(Error2),
        ];

        // Act
        var errors = results.SelectErrors();

        // Assert
        errors.Should().BeEquivalentTo([Error1, Error2]);
    }

    [Fact]
    public void SelectErrors_ShouldReturnEmpty_WhenAllSuccesses()
    {
        // Arrange
        IResult[] results = [Result.Success(), Result.Success()];

        // Act
        var errors = results.SelectErrors();

        // Assert
        errors.Should().BeEmpty();
    }

    [Fact]
    public void SelectErrors_ShouldReturnAllErrors_WhenAllFailures()
    {
        // Arrange
        IResult[] results = [Result.Failure(Error1), Result.Failure(Error2)];

        // Act
        var errors = results.SelectErrors();

        // Assert
        errors.Should().BeEquivalentTo([Error1, Error2]);
    }

    [Fact]
    public async Task SelectErrors_OnTaskResult_ShouldExtractErrors()
    {
        var resultsTask = Task.FromResult<IEnumerable<IResult>>([
            Result.Success(),
            Result.Failure(Error1),
        ]);
        var errors = await resultsTask.SelectErrors();
        errors.Should().ContainSingle().Which.Should().Be(Error1);
    }

    [Fact]
    public async Task SelectErrors_OnValueTaskResultOfT_ShouldExtractErrors()
    {
        var resultsTask = ValueTask.FromResult<IEnumerable<IResult<string>>>([
            Result.Success<string>("a"),
            Result.Failure<string>(Error1),
            Result.Failure<string>(Error2),
        ]);
        var errors = await resultsTask.SelectErrors();
        errors.Should().BeEquivalentTo([Error1, Error2]);
    }

    [Fact]
    public async Task SelectErrors_OnValueTaskResult_ShouldExtractErrors()
    {
        var resultsTask = ValueTask.FromResult<IEnumerable<IResult>>([
            Result.Success(),
            Result.Failure(Error1),
        ]);
        var errors = await resultsTask.SelectErrors();
        errors.Should().ContainSingle().Which.Should().Be(Error1);
    }
}
