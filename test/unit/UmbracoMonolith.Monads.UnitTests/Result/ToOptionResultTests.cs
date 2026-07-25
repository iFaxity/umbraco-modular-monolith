namespace UmbracoMonolith.Monads.UnitTests;

public class ToOptionResultTests
{
    [Fact]
    public void ToOption_ShouldReturnSome_WhenSuccess()
    {
        IResult<int> result = Result.Success<int>(42);

        IOption<int> option = result.ToOption();

        var value = option is ISome<int> s ? s.Value : (int?)null;
        value.Should().Be(42);
    }

    [Fact]
    public void ToOption_ShouldReturnNone_WhenFailure()
    {
        IResult<int> result = Result.Failure<int>(new DomainError("ERR", "error"));

        IOption<int> option = result.ToOption();

        (option is INone).Should().BeTrue();
    }

    [Fact]
    public async Task ToOption_Task_ShouldReturnSome_WhenSuccess()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Success<int>(7));

        var option = await resultTask.ToOption();

        var value = option is ISome<int> s ? s.Value : (int?)null;
        value.Should().Be(7);
    }

    [Fact]
    public async Task ToOption_Task_ShouldReturnNone_WhenFailure()
    {
        var resultTask = Task.FromResult<IResult<int>>(
            Result.Failure<int>(new DomainError("ERR", "error"))
        );

        var option = await resultTask.ToOption();

        (option is INone).Should().BeTrue();
    }

    [Fact]
    public async Task ToOption_ValueTask_ShouldReturnSome_WhenSuccess()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Success<int>(99));

        var option = await resultTask.ToOption();

        var value = option is ISome<int> s ? s.Value : (int?)null;
        value.Should().Be(99);
    }

    [Fact]
    public async Task ToOption_ValueTask_ShouldReturnNone_WhenFailure()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(
            Result.Failure<int>(new DomainError("ERR", "error"))
        );

        var option = await resultTask.ToOption();

        (option is INone).Should().BeTrue();
    }
}
