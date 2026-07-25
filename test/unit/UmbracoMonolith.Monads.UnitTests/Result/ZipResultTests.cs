namespace UmbracoMonolith.Monads.UnitTests;

public class ZipResultTests
{
    private static readonly DomainError Error1 = new("ERR1", "first error");
    private static readonly DomainError Error2 = new("ERR2", "second error");

    [Fact]
    public void Zip_ReturnsTuple_WhenBothSucceed()
    {
        IResult<int> left = Result.Success<int>(1);
        IResult<string> right = Result.Success<string>("a");

        var zipped = left.Zip(right);

        var tuple = zipped is ISuccess<(int, string)> s ? s.Value : ((int, string)?)null;
        tuple.Should().Be((1, "a"));
    }

    [Fact]
    public void Zip_ReturnsLeftError_WhenLeftFails()
    {
        IResult<int> left = Result.Failure<int>(Error1);
        IResult<string> right = Result.Success<string>("a");

        var zipped = left.Zip(right);

        var error = zipped is IFailure f ? f.Error : null;
        error.Should().Be(Error1);
    }

    [Fact]
    public void Zip_ReturnsRightError_WhenRightFails()
    {
        IResult<int> left = Result.Success<int>(1);
        IResult<string> right = Result.Failure<string>(Error2);

        var zipped = left.Zip(right);

        var error = zipped is IFailure f ? f.Error : null;
        error.Should().Be(Error2);
    }

    [Fact]
    public void Zip_CollectsErrors_WhenBothFail()
    {
        IResult<int> left = Result.Failure<int>(Error1);
        IResult<string> right = Result.Failure<string>(Error2);

        var zipped = left.Zip(right);

        var agg = zipped is IFailure f ? f.Error as AggregateError : null;
        agg.Should().NotBeNull();
        agg!.Errors.Should().HaveCount(2);
        agg.Errors.Should().Contain(Error1);
        agg.Errors.Should().Contain(Error2);
    }

    [Fact]
    public async Task Zip_WithTaskReceiver_ReturnsTuple_WhenBothSucceed()
    {
        var leftTask = Task.FromResult<IResult<int>>(Result.Success<int>(1));
        IResult<string> right = Result.Success<string>("a");

        var zipped = await leftTask.Zip(right);

        var tuple = zipped is ISuccess<(int, string)> s ? s.Value : ((int, string)?)null;
        tuple.Should().Be((1, "a"));
    }

    [Fact]
    public async Task Zip_WithTaskReceiver_ReturnsFailure_WhenLeftFails()
    {
        var leftTask = Task.FromResult<IResult<int>>(Result.Failure<int>(Error1));
        IResult<string> right = Result.Success<string>("a");

        var zipped = await leftTask.Zip(right);

        var error = zipped is IFailure f ? f.Error : null;
        error.Should().Be(Error1);
    }

    [Fact]
    public async Task Zip_WithTaskReceiver_ReturnsRightError_WhenRightFails()
    {
        var leftTask = Task.FromResult<IResult<int>>(Result.Success<int>(1));
        IResult<string> right = Result.Failure<string>(Error2);

        var zipped = await leftTask.Zip(right);

        var error = zipped is IFailure f ? f.Error : null;
        error.Should().Be(Error2);
    }

    [Fact]
    public async Task Zip_WithTaskReceiver_CollectsErrors_WhenBothFail()
    {
        var leftTask = Task.FromResult<IResult<int>>(Result.Failure<int>(Error1));
        IResult<string> right = Result.Failure<string>(Error2);

        var zipped = await leftTask.Zip(right);

        var agg = zipped is IFailure f ? f.Error as AggregateError : null;
        agg.Should().NotBeNull();
        agg!.Errors.Should().HaveCount(2);
        agg.Errors.Should().Contain(Error1);
        agg.Errors.Should().Contain(Error2);
    }

    [Fact]
    public async Task Zip_WithValueTaskReceiver_ReturnsTuple_WhenBothSucceed()
    {
        var leftTask = ValueTask.FromResult<IResult<int>>(Result.Success<int>(1));
        IResult<string> right = Result.Success<string>("a");

        var zipped = await leftTask.Zip(right);

        var tuple = zipped is ISuccess<(int, string)> s ? s.Value : ((int, string)?)null;
        tuple.Should().Be((1, "a"));
    }

    [Fact]
    public async Task Zip_WithValueTaskReceiver_ReturnsFailure_WhenLeftFails()
    {
        var leftTask = ValueTask.FromResult<IResult<int>>(Result.Failure<int>(Error1));
        IResult<string> right = Result.Success<string>("a");

        var zipped = await leftTask.Zip(right);

        var error = zipped is IFailure f ? f.Error : null;
        error.Should().Be(Error1);
    }

    [Fact]
    public async Task Zip_WithValueTaskReceiver_ReturnsRightError_WhenRightFails()
    {
        var leftTask = ValueTask.FromResult<IResult<int>>(Result.Success<int>(1));
        IResult<string> right = Result.Failure<string>(Error2);

        var zipped = await leftTask.Zip(right);

        var error = zipped is IFailure f ? f.Error : null;
        error.Should().Be(Error2);
    }

    [Fact]
    public async Task Zip_WithValueTaskReceiver_CollectsErrors_WhenBothFail()
    {
        var leftTask = ValueTask.FromResult<IResult<int>>(Result.Failure<int>(Error1));
        IResult<string> right = Result.Failure<string>(Error2);

        var zipped = await leftTask.Zip(right);

        var agg = zipped is IFailure f ? f.Error as AggregateError : null;
        agg.Should().NotBeNull();
        agg!.Errors.Should().HaveCount(2);
        agg.Errors.Should().Contain(Error1);
        agg.Errors.Should().Contain(Error2);
    }
}
