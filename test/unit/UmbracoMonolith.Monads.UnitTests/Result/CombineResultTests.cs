namespace UmbracoMonolith.Monads.UnitTests;

public class CombineResultTests
{
    private static readonly DomainError Error1 = new("ERR1", "first error");
    private static readonly DomainError Error2 = new("ERR2", "second error");

    [Fact]
    public void Combine_Enumerable_ReturnsSuccess_WhenAllSucceed()
    {
        IEnumerable<IResult> results = [Result.Success(), Result.Success(), Result.Success()];

        IResult combined = Result.Combine(results);

        (combined is ISuccess).Should().BeTrue();
    }

    [Fact]
    public void Combine_Enumerable_ReturnsFailure_WhenOneFails()
    {
        IEnumerable<IResult> results = [Result.Success(), Result.Failure(Error1), Result.Success()];

        IResult combined = Result.Combine(results);

        var agg = combined is IFailure f ? f.Error as AggregateError : null;
        agg.Should().NotBeNull();
        agg!.Errors.Should().HaveCount(1);
    }

    [Fact]
    public void Combine_Enumerable_CollectsAllErrors_WhenMultipleFail()
    {
        IEnumerable<IResult> results =
        [
            Result.Failure(Error1),
            Result.Success(),
            Result.Failure(Error2),
        ];

        IResult combined = Result.Combine(results);

        var agg = combined is IFailure f ? f.Error as AggregateError : null;
        agg.Should().NotBeNull();
        agg!.Errors.Should().HaveCount(2);
        agg.Errors.Should().Contain(Error1);
        agg.Errors.Should().Contain(Error2);
    }

    [Fact]
    public void Combine_Params_ReturnsSuccess_WhenAllSucceed()
    {
        IResult combined = Result.Combine(Result.Success(), Result.Success());

        (combined is ISuccess).Should().BeTrue();
    }

    [Fact]
    public void Combine_Params_CollectsErrors_WhenSomeFail()
    {
        IResult combined = Result.Combine(
            Result.Success(),
            Result.Failure(Error1),
            Result.Failure(Error2)
        );

        var agg = combined is IFailure f ? f.Error as AggregateError : null;
        agg.Should().NotBeNull();
        agg!.Errors.Should().HaveCount(2);
    }
}
