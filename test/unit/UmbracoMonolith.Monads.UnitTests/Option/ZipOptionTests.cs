namespace UmbracoMonolith.Monads.UnitTests;

public class ZipOptionTests
{
    [Fact]
    public void Zip_ReturnsTuple_WhenBothSome()
    {
        IOption<int> left = Option.Some<int>(1);
        IOption<string> right = Option.Some<string>("a");

        var zipped = left.Zip(right);

        var tuple = zipped is ISome<(int, string)> s ? s.Value : ((int, string)?)null;
        tuple.Should().Be((1, "a"));
    }

    [Fact]
    public void Zip_ReturnsNone_WhenLeftIsNone()
    {
        IOption<int> left = Option.None<int>();
        IOption<string> right = Option.Some<string>("a");

        var zipped = left.Zip(right);

        (zipped is INone).Should().BeTrue();
    }

    [Fact]
    public void Zip_ReturnsNone_WhenRightIsNone()
    {
        IOption<int> left = Option.Some<int>(1);
        IOption<string> right = Option.None<string>();

        var zipped = left.Zip(right);

        (zipped is INone).Should().BeTrue();
    }

    [Fact]
    public void Zip_ReturnsNone_WhenBothAreNone()
    {
        IOption<int> left = Option.None<int>();
        IOption<string> right = Option.None<string>();

        var zipped = left.Zip(right);

        (zipped is INone).Should().BeTrue();
    }

    [Fact]
    public async Task Zip_WithTaskReceiver_ReturnsTuple_WhenBothSome()
    {
        var leftTask = Task.FromResult<IOption<int>>(Option.Some<int>(1));
        IOption<string> right = Option.Some<string>("a");

        var zipped = await leftTask.Zip(right);

        var tuple = zipped is ISome<(int, string)> s ? s.Value : ((int, string)?)null;
        tuple.Should().Be((1, "a"));
    }

    [Fact]
    public async Task Zip_WithTaskReceiver_ReturnsNone_WhenLeftIsNone()
    {
        var leftTask = Task.FromResult<IOption<int>>(Option.None<int>());
        IOption<string> right = Option.Some<string>("a");

        var zipped = await leftTask.Zip(right);

        (zipped is INone).Should().BeTrue();
    }

    [Fact]
    public async Task Zip_WithValueTaskReceiver_ReturnsTuple_WhenBothSome()
    {
        var leftTask = ValueTask.FromResult<IOption<int>>(Option.Some<int>(1));
        IOption<string> right = Option.Some<string>("a");

        var zipped = await leftTask.Zip(right);

        var tuple = zipped is ISome<(int, string)> s ? s.Value : ((int, string)?)null;
        tuple.Should().Be((1, "a"));
    }

    [Fact]
    public async Task Zip_WithValueTaskReceiver_ReturnsNone_WhenLeftIsNone()
    {
        var leftTask = ValueTask.FromResult<IOption<int>>(Option.None<int>());
        IOption<string> right = Option.Some<string>("a");

        var zipped = await leftTask.Zip(right);

        (zipped is INone).Should().BeTrue();
    }
}
