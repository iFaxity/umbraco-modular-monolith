namespace UmbracoMonolith.Monads.UnitTests;

public class ToResultOptionTests
{
    [Fact]
    public void ToResult_ShouldReturnSuccess_WhenSome()
    {
        // Arrange
        IOption<int> option = Option.Some(42);

        // Act
        IResult<int> result = option.ToResult();

        // Assert
        var value = result is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(42);
    }

    [Fact]
    public void ToResult_ShouldReturnFailureWithDefaultError_WhenNone()
    {
        // Arrange
        IOption<int> option = Option.None<int>();

        // Act
        IResult<int> result = option.ToResult();

        // Assert
        var error = result is IFailure f ? f.Error : null;
        error.Should().Be(OptionNoneError.Default);
    }

    [Fact]
    public void ToResult_WithError_ShouldReturnSuccess_WhenSome()
    {
        // Arrange
        IOption<int> option = Option.Some(7);
        DomainError customError = new("ERR", "Custom");

        // Act
        IResult<int> result = option.ToResult(customError);

        // Assert
        var value = result is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(7);
    }

    [Fact]
    public void ToResult_WithError_ShouldReturnFailureWithError_WhenNone()
    {
        // Arrange
        IOption<int> option = Option.None<int>();
        DomainError customError = new("ERR", "Custom error");

        // Act
        IResult<int> result = option.ToResult(customError);

        // Assert
        var error = result is IFailure f ? f.Error : null;
        error.Should().Be(customError);
    }

    [Fact]
    public void ToResult_WithSelector_ShouldReturnFailureWithSelectorError_WhenNone()
    {
        // Arrange
        IOption<int> option = Option.None<int>();
        DomainError selectorError = new("SEL_ERR", "Selector error");

        // Act
        IResult<int> result = option.ToResult((Func<IError>)(() => selectorError));

        // Assert
        var error = result is IFailure f ? f.Error : null;
        error.Should().Be(selectorError);
    }

    [Fact]
    public async Task ToResult_WithAsyncSelector_ShouldReturnFailureWithSelectorError_WhenNone()
    {
        // Arrange
        IOption<int> option = Option.None<int>();
        DomainError asyncError = new("ASYNC_ERR", "Async error");

        // Act
        var result = await option.ToResult(() => Task.FromResult<IError>(asyncError));

        // Assert
        var error = result is IFailure f ? f.Error : null;
        error.Should().Be(asyncError);
    }

    [Fact]
    public void ToResult_WithSelector_ShouldReturnSuccess_WhenSome()
    {
        IOption<int> option = Option.Some(42);
        DomainError notCalledError = new("NOTCALLED", "should not be called");
        IResult<int> result = option.ToResult((Func<IError>)(() => notCalledError));
        var value = result is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(42);
    }

    [Fact]
    public async Task ToResult_WithAsyncSelector_ShouldReturnSuccess_WhenSome()
    {
        IOption<int> option = Option.Some(7);
        var result = await option.ToResult(() =>
            Task.FromResult<IError>(new DomainError("X", "x"))
        );
        var value = result is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(7);
    }

    // --- Task<IOption<T>> wrappers ---

    [Fact]
    public async Task ToResult_OnTaskOption_ShouldReturnSuccess_WhenSome()
    {
        var optionTask = Task.FromResult<IOption<int>>(Option.Some<int>(42));
        var result = await optionTask.ToResult();
        var value = result is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(42);
    }

    [Fact]
    public async Task ToResult_OnTaskOption_WithError_ShouldReturnFailure_WhenNone()
    {
        DomainError error = new("ERR", "msg");
        var optionTask = Task.FromResult<IOption<int>>(Option.None<int>());
        var result = await optionTask.ToResult(error);
        var resultError = result is IFailure f ? f.Error : null;
        resultError.Should().Be(error);
    }

    [Fact]
    public async Task ToResult_OnTaskOption_WithError_ShouldReturnSuccess_WhenSome()
    {
        DomainError error = new("ERR", "msg");
        var optionTask = Task.FromResult<IOption<int>>(Option.Some<int>(7));
        var result = await optionTask.ToResult(error);
        var value = result is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(7);
    }

    [Fact]
    public async Task ToResult_OnTaskOption_WithSelector_ShouldReturnFailure_WhenNone()
    {
        DomainError selError = new("SEL", "sel");
        var optionTask = Task.FromResult<IOption<int>>(Option.None<int>());
        var result = await optionTask.ToResult((Func<IError>)(() => selError));
        var resultError = result is IFailure f ? f.Error : null;
        resultError.Should().Be(selError);
    }

    [Fact]
    public async Task ToResult_OnTaskOption_WithSelector_ShouldReturnSuccess_WhenSome()
    {
        DomainError notCalledError = new("NOTCALLED", "should not be called");
        var optionTask = Task.FromResult<IOption<int>>(Option.Some<int>(42));
        var result = await optionTask.ToResult((Func<IError>)(() => notCalledError));
        var value = result is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(42);
    }

    [Fact]
    public async Task ToResult_OnTaskOption_WithAsyncSelector_ShouldReturnFailure_WhenNone()
    {
        DomainError asyncError = new("ASYNC", "async");
        var optionTask = Task.FromResult<IOption<int>>(Option.None<int>());
        var result = await optionTask.ToResult(() => Task.FromResult<IError>(asyncError));
        var resultError = result is IFailure f ? f.Error : null;
        resultError.Should().Be(asyncError);
    }

    [Fact]
    public async Task ToResult_OnTaskOption_WithAsyncSelector_ShouldReturnSuccess_WhenSome()
    {
        var optionTask = Task.FromResult<IOption<int>>(Option.Some<int>(8));
        var result = await optionTask.ToResult(() =>
            Task.FromResult<IError>(new DomainError("X", "x"))
        );
        var value = result is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(8);
    }

    [Fact]
    public async Task ToResult_OnTaskOption_WithValueTaskSelector_ShouldReturnFailure_WhenNone()
    {
        DomainError vtError = new("VT2", "vt2");
        var optionTask = Task.FromResult<IOption<int>>(Option.None<int>());
        var result = await optionTask.ToResult(() => ValueTask.FromResult<IError>(vtError));
        var resultError = result is IFailure f ? f.Error : null;
        resultError.Should().Be(vtError);
    }

    [Fact]
    public async Task ToResult_OnTaskOption_WithValueTaskSelector_ShouldReturnSuccess_WhenSome()
    {
        var optionTask = Task.FromResult<IOption<int>>(Option.Some<int>(9));
        var result = await optionTask.ToResult(() =>
            ValueTask.FromResult<IError>(new DomainError("X", "x"))
        );
        var value = result is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(9);
    }

    [Fact]
    public async Task ToResult_WithValueTaskSelector_ShouldReturnFailure_WhenNone()
    {
        DomainError vtError = new("VT", "vt");
        IOption<int> option = Option.None<int>();
        var result = await option.ToResult(() => ValueTask.FromResult<IError>(vtError));
        var resultError = result is IFailure f ? f.Error : null;
        resultError.Should().Be(vtError);
    }

    [Fact]
    public async Task ToResult_WithValueTaskSelector_ShouldReturnSuccess_WhenSome()
    {
        IOption<int> option = Option.Some<int>(42);
        var result = await option.ToResult(() =>
            ValueTask.FromResult<IError>(new DomainError("X", "x"))
        );
        var value = result is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(42);
    }

    [Fact]
    public async Task ToResult_OnValueTaskOption_ReturnsSuccess_WhenSome()
    {
        var optionTask = ValueTask.FromResult<IOption<int>>(Option.Some<int>(5));
        var result = await optionTask.ToResult(new DomainError("E", "msg"));
        var value = result is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(5);
    }

    [Fact]
    public async Task ToResult_OnValueTaskOption_WithError_ShouldReturnFailure_WhenNone()
    {
        DomainError err = new("VTE", "vte");
        var optionTask = ValueTask.FromResult<IOption<int>>(Option.None<int>());
        var result = await optionTask.ToResult(err);
        var resultError = result is IFailure f ? f.Error : null;
        resultError.Should().Be(err);
    }

    [Fact]
    public async Task ToResult_OnValueTaskOption_WithSelector_ShouldReturnFailure_WhenNone()
    {
        DomainError err = new("VTSEL", "vtsel");
        var optionTask = ValueTask.FromResult<IOption<int>>(Option.None<int>());
        var result = await optionTask.ToResult((Func<IError>)(() => err));
        var resultError = result is IFailure f ? f.Error : null;
        resultError.Should().Be(err);
    }

    [Fact]
    public async Task ToResult_OnValueTaskOption_WithSelector_ShouldReturnSuccess_WhenSome()
    {
        var optionTask = ValueTask.FromResult<IOption<int>>(Option.Some<int>(42));
        var result = await optionTask.ToResult((Func<IError>)(() => new DomainError("X", "x")));
        var value = result is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(42);
    }

    [Fact]
    public async Task ToResult_OnValueTaskOption_WithTaskSelector_ShouldReturnFailure_WhenNone()
    {
        DomainError err = new("VTTASK", "vttask");
        var optionTask = ValueTask.FromResult<IOption<int>>(Option.None<int>());
        var result = await optionTask.ToResult(() => Task.FromResult<IError>(err));
        var resultError = result is IFailure f ? f.Error : null;
        resultError.Should().Be(err);
    }

    [Fact]
    public async Task ToResult_OnValueTaskOption_WithValueTaskSelector_ShouldReturnFailure_WhenNone()
    {
        DomainError err = new("VTVT", "vtvt");
        var optionTask = ValueTask.FromResult<IOption<int>>(Option.None<int>());
        var result = await optionTask.ToResult(() => ValueTask.FromResult<IError>(err));
        var resultError = result is IFailure f ? f.Error : null;
        resultError.Should().Be(err);
    }

    [Fact]
    public async Task ToResult_OnValueTaskOption_ShouldReturnSuccess_WhenSome()
    {
        var optionTask = ValueTask.FromResult<IOption<int>>(Option.Some<int>(42));
        var result = await optionTask.ToResult();
        var value = result is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(42);
    }

    [Fact]
    public async Task ToResult_OnValueTaskOption_ShouldReturnFailureWithDefaultError_WhenNone()
    {
        var optionTask = ValueTask.FromResult<IOption<int>>(Option.None<int>());
        var result = await optionTask.ToResult();
        var error = result is IFailure f ? f.Error : null;
        error.Should().Be(OptionNoneError.Default);
    }
}
