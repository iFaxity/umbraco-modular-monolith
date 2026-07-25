namespace UmbracoMonolith.Monads.UnitTests;

public class EnsureStaticResultTests
{
    // --- Result.Ensure (bool overload) ---

    [Fact]
    public void Ensure_ShouldReturnSuccess_WhenConditionIsTrue()
    {
        // Act
        IResult result = Result.Ensure(true, () => new DomainError("ERR", "Failed"));

        // Assert
        (result is ISuccess)
            .Should()
            .BeTrue();
    }

    [Fact]
    public void Ensure_ShouldReturnFailure_WhenConditionIsFalse()
    {
        // Arrange
        DomainError error = new("ERR", "Condition not met");

        // Act
        IResult result = Result.Ensure(false, () => error);

        // Assert
        var errorFromResult = result is IFailure f ? f.Error : null;
        errorFromResult.Should().Be(error);
    }

    // --- Result.Ensure (predicate overload) ---

    [Fact]
    public void Ensure_WithPredicate_ShouldReturnSuccess_WhenPredicateReturnsTrue()
    {
        // Act
        IResult result = Result.Ensure(() => true, () => new DomainError("ERR", "Failed"));

        // Assert
        (result is ISuccess)
            .Should()
            .BeTrue();
    }

    [Fact]
    public void Ensure_WithPredicate_ShouldReturnFailure_WhenPredicateReturnsFalse()
    {
        // Arrange
        DomainError error = new("ERR", "Predicate failed");

        // Act
        IResult result = Result.Ensure(() => false, () => error);

        // Assert
        var errorFromResult = result is IFailure f ? f.Error : null;
        errorFromResult.Should().Be(error);
    }

    // --- Result.EnsureAsync ---

    [Fact]
    public async Task EnsureAsync_ShouldReturnSuccess_WhenPredicateReturnsTrue()
    {
        // Act
        var result = await Result.EnsureAsync(
            () => Task.FromResult(true),
            () => new DomainError("ERR", "Failed")
        );

        // Assert
        (result is ISuccess)
            .Should()
            .BeTrue();
    }

    [Fact]
    public async Task EnsureAsync_ShouldReturnFailure_WhenPredicateReturnsFalse()
    {
        // Arrange
        DomainError error = new("ERR", "Async predicate failed");

        // Act
        var result = await Result.EnsureAsync(() => Task.FromResult(false), () => error);

        // Assert
        var errorFromResult = result is IFailure f ? f.Error : null;
        errorFromResult.Should().Be(error);
    }
}
