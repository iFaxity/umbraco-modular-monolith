namespace UmbracoMonolith.Monads.UnitTests;

public class EnsureResultTests
{
    private static readonly DomainError Error = new("ERR", "fail");
    private static readonly DomainError PredicateError = new("PRED", "predicate failed");

    [Fact]
    public void Ensure_ShouldReturnSuccess_WhenPredicatePasses()
    {
        // Arrange
        IResult<int> result = Result.Success(10);

        // Act
        var ensured = result.Ensure(x => x > 0, PredicateError);

        // Assert
        var value = ensured is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(10);
    }

    [Fact]
    public void Ensure_ShouldReturnFailure_WhenPredicateFails()
    {
        // Arrange
        IResult<int> result = Result.Success(-5);

        // Act
        var ensured = result.Ensure(x => x > 0, PredicateError);

        // Assert
        var error = ensured is IFailure f ? f.Error : null;
        error.Should().Be(PredicateError);
    }

    [Fact]
    public void Ensure_ShouldPropagateFailure_WhenAlreadyFailed()
    {
        // Arrange
        IResult<int> result = Result.Failure<int>(Error);

        // Act
        var ensured = result.Ensure(x => x > 0, PredicateError);

        // Assert
        var error = ensured is IFailure f ? f.Error : null;
        error.Should().Be(Error);
    }

    [Fact]
    public void Ensure_WithErrorMapper_ShouldReturnFailureWithMappedError_WhenPredicateFails()
    {
        // Arrange
        IResult<int> result = Result.Success(-5);

        // Act
        var ensured = result.Ensure(x => x > 0, x => new DomainError("NEG", $"{x} is negative"));

        // Assert
        var error = ensured is IFailure f ? f.Error : null;
        error.Should().NotBeNull();
        error!.Code.Should().Be("NEG");
    }

    [Fact]
    public async Task Ensure_WithAsyncPredicate_ShouldReturnSuccess_WhenPredicatePasses()
    {
        // Arrange
        IResult<int> result = Result.Success(5);

        // Act
        var ensured = await result.Ensure(x => Task.FromResult(x > 0), PredicateError);

        // Assert
        var value = ensured is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(5);
    }

    [Fact]
    public async Task Ensure_WithAsyncPredicate_ShouldReturnFailure_WhenPredicateFails()
    {
        // Arrange
        IResult<int> result = Result.Success(-3);

        // Act
        var ensured = await result.Ensure(x => Task.FromResult(x > 0), PredicateError);

        // Assert
        var error = ensured is IFailure f ? f.Error : null;
        error.Should().Be(PredicateError);
    }

    // --- Missing branches: Failure propagation and predicate-passes paths ---

    [Fact]
    public async Task Ensure_WithAsyncPredicate_ShouldPropagateFailure_WhenAlreadyFailed()
    {
        IResult<int> result = Result.Failure<int>(Error);
        var called = false;
        var ensured = await result.Ensure(
            x =>
            {
                called = true;
                return Task.FromResult(x > 0);
            },
            PredicateError
        );
        called.Should().BeFalse();
        var error = ensured is IFailure f ? f.Error : null;
        error.Should().Be(Error);
    }

    [Fact]
    public void Ensure_WithErrorMapper_ShouldReturnSuccess_WhenPredicatePasses()
    {
        IResult<int> result = Result.Success(5);
        var ensured = result.Ensure(x => x > 0, x => new DomainError("NEG", $"{x}"));
        var value = ensured is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(5);
    }

    [Fact]
    public void Ensure_WithErrorMapper_ShouldPropagateFailure_WhenAlreadyFailed()
    {
        IResult<int> result = Result.Failure<int>(Error);
        var called = false;
        var ensured = result.Ensure(
            x =>
            {
                called = true;
                return x > 0;
            },
            x => new DomainError("NEG", $"{x}")
        );
        called.Should().BeFalse();
        var error = ensured is IFailure f ? f.Error : null;
        error.Should().Be(Error);
    }

    [Fact]
    public async Task Ensure_WithAsyncPredicateAndErrorMapper_ShouldReturnSuccess_WhenPredicatePasses()
    {
        IResult<int> result = Result.Success(5);
        var ensured = await result.Ensure(
            x => Task.FromResult(x > 0),
            x => new DomainError("NEG", $"{x}")
        );
        var value = ensured is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(5);
    }

    [Fact]
    public async Task Ensure_WithAsyncPredicateAndErrorMapper_ShouldPropagateFailure_WhenAlreadyFailed()
    {
        IResult<int> result = Result.Failure<int>(Error);
        var called = false;
        var ensured = await result.Ensure(
            x =>
            {
                called = true;
                return Task.FromResult(x > 0);
            },
            x => new DomainError("NEG", $"{x}")
        );
        called.Should().BeFalse();
        var error = ensured is IFailure f ? f.Error : null;
        error.Should().Be(Error);
    }

    [Fact]
    public async Task Ensure_WithSyncPredicateAndAsyncErrorMapper_ShouldReturnSuccess_WhenPredicatePasses()
    {
        IResult<int> result = Result.Success(5);
        var ensured = await result.Ensure(
            x => x > 0,
            x => Task.FromResult<IError>(new DomainError("NEG", $"{x}"))
        );
        var value = ensured is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(5);
    }

    [Fact]
    public async Task Ensure_WithSyncPredicateAndAsyncErrorMapper_ShouldPropagateFailure_WhenAlreadyFailed()
    {
        IResult<int> result = Result.Failure<int>(Error);
        var called = false;
        var ensured = await result.Ensure(
            x =>
            {
                called = true;
                return x > 0;
            },
            x => Task.FromResult<IError>(new DomainError("NEG", $"{x}"))
        );
        called.Should().BeFalse();
        var error = ensured is IFailure f ? f.Error : null;
        error.Should().Be(Error);
    }

    [Fact]
    public async Task Ensure_WithAllAsync_ShouldReturnSuccess_WhenPredicatePasses()
    {
        IResult<int> result = Result.Success(5);
        var ensured = await result.Ensure(
            x => Task.FromResult(x > 0),
            x => Task.FromResult<IError>(new DomainError("NEG", $"{x}"))
        );
        var value = ensured is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(5);
    }

    [Fact]
    public async Task Ensure_WithAllAsync_ShouldPropagateFailure_WhenAlreadyFailed()
    {
        IResult<int> result = Result.Failure<int>(Error);
        var called = false;
        var ensured = await result.Ensure(
            x =>
            {
                called = true;
                return Task.FromResult(x > 0);
            },
            x => Task.FromResult<IError>(new DomainError("NEG", $"{x}"))
        );
        called.Should().BeFalse();
        var error = ensured is IFailure f ? f.Error : null;
        error.Should().Be(Error);
    }

    // --- Missing IResult<T> async overloads ---

    [Fact]
    public async Task Ensure_WithAsyncPredicateAndErrorMapper_ShouldReturnFailure_WhenPredicateFails()
    {
        IResult<int> result = Result.Success(-3);
        var ensured = await result.Ensure(
            x => Task.FromResult(x > 0),
            x => new DomainError("ASYNC_NEG", $"{x}")
        );
        var error = ensured is IFailure f ? f.Error : null;
        error!.Code.Should().Be("ASYNC_NEG");
    }

    [Fact]
    public async Task Ensure_WithSyncPredicateAndAsyncErrorMapper_ShouldReturnFailure_WhenPredicateFails()
    {
        IResult<int> result = Result.Success(-2);
        var ensured = await result.Ensure(
            x => x > 0,
            x => Task.FromResult<IError>(new DomainError("ASYNC_ERR", $"{x}"))
        );
        var error = ensured is IFailure f ? f.Error : null;
        error!.Code.Should().Be("ASYNC_ERR");
    }

    [Fact]
    public async Task Ensure_WithAsyncPredicateAndAsyncErrorMapper_ShouldReturnFailure_WhenPredicateFails()
    {
        IResult<int> result = Result.Success(-1);
        var ensured = await result.Ensure(
            x => Task.FromResult(x > 0),
            x => Task.FromResult<IError>(new DomainError("BOTH_ASYNC", $"{x}"))
        );
        var error = ensured is IFailure f ? f.Error : null;
        error!.Code.Should().Be("BOTH_ASYNC");
    }

    // --- Task<IResult<T>> wrappers ---

    [Fact]
    public async Task Ensure_OnTaskResultOfT_WithSyncPredicate_ShouldReturnSuccess_WhenPredicatePasses()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Success<int>(5));
        var ensured = await resultTask.Ensure(x => x > 0, PredicateError);
        var value = ensured is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(5);
    }

    [Fact]
    public async Task Ensure_OnTaskResultOfT_WithSyncPredicate_ShouldReturnFailure_WhenPredicateFails()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Success<int>(-1));
        var ensured = await resultTask.Ensure(x => x > 0, PredicateError);
        var error = ensured is IFailure f ? f.Error : null;
        error.Should().Be(PredicateError);
    }

    [Fact]
    public async Task Ensure_OnTaskResultOfT_WithAsyncPredicate_ShouldReturnSuccess_WhenPredicatePasses()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Success<int>(3));
        var ensured = await resultTask.Ensure(x => Task.FromResult(x > 0), PredicateError);
        var value = ensured is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(3);
    }

    [Fact]
    public async Task Ensure_OnTaskResultOfT_WithErrorMapper_ShouldReturnFailure_WhenPredicateFails()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Success<int>(-4));
        var ensured = await resultTask.Ensure(x => x > 0, x => new DomainError("MAP", $"{x}"));
        var error = ensured is IFailure f ? f.Error : null;
        error!.Code.Should().Be("MAP");
    }

    [Fact]
    public async Task Ensure_OnTaskResultOfT_WithAsyncPredicateAndErrorMapper_ShouldReturnFailure()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Success<int>(-5));
        var ensured = await resultTask.Ensure(
            x => Task.FromResult(x > 0),
            x => new DomainError("AP_MAP", $"{x}")
        );
        var error = ensured is IFailure f ? f.Error : null;
        error!.Code.Should().Be("AP_MAP");
    }

    [Fact]
    public async Task Ensure_OnTaskResultOfT_WithSyncPredicateAndAsyncErrorMapper_ShouldReturnFailure()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Success<int>(-6));
        var ensured = await resultTask.Ensure(
            x => x > 0,
            x => Task.FromResult<IError>(new DomainError("SP_AM", $"{x}"))
        );
        var error = ensured is IFailure f ? f.Error : null;
        error!.Code.Should().Be("SP_AM");
    }

    [Fact]
    public async Task Ensure_OnTaskResultOfT_WithAllAsync_ShouldReturnFailure_WhenPredicateFails()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Success<int>(-7));
        var ensured = await resultTask.Ensure(
            x => Task.FromResult(x > 0),
            x => Task.FromResult<IError>(new DomainError("ALL_ASYNC", $"{x}"))
        );
        var error = ensured is IFailure f ? f.Error : null;
        error!.Code.Should().Be("ALL_ASYNC");
    }

    // --- ValueTask predicate overloads on sync IResult<T> ---

    [Fact]
    public async Task Ensure_OnResultOfT_WithValueTaskPredicate_ShouldReturnFailure_WhenPredicateFails()
    {
        IResult<int> result = Result.Success<int>(-1);
        var ensured = await result.Ensure(
            x => ValueTask.FromResult(x > 0),
            new DomainError("VT_P", "vt-pred")
        );
        var error = ensured is IFailure f ? f.Error : null;
        error!.Code.Should().Be("VT_P");
    }

    [Fact]
    public async Task Ensure_OnResultOfT_WithValueTaskPredicateAndErrorMapper_ShouldReturnFailure()
    {
        IResult<int> result = Result.Success<int>(-2);
        var ensured = await result.Ensure(
            x => ValueTask.FromResult(x > 0),
            x => new DomainError("VT_PM", $"{x}")
        );
        var error = ensured is IFailure f ? f.Error : null;
        error!.Code.Should().Be("VT_PM");
    }

    [Fact]
    public async Task Ensure_OnResultOfT_WithSyncPredicateAndValueTaskErrorMapper_ShouldReturnFailure()
    {
        IResult<int> result = Result.Success<int>(-3);
        var ensured = await result.Ensure(
            x => x > 0,
            x => ValueTask.FromResult<IError>(new DomainError("SP_VTE", $"{x}"))
        );
        var error = ensured is IFailure f ? f.Error : null;
        error!.Code.Should().Be("SP_VTE");
    }

    [Fact]
    public async Task Ensure_OnResultOfT_WithValueTaskPredicateAndValueTaskErrorMapper_ShouldReturnFailure()
    {
        IResult<int> result = Result.Success<int>(-4);
        var ensured = await result.Ensure(
            x => ValueTask.FromResult(x > 0),
            x => ValueTask.FromResult<IError>(new DomainError("VT_VTE", $"{x}"))
        );
        var error = ensured is IFailure f ? f.Error : null;
        error!.Code.Should().Be("VT_VTE");
    }

    // --- Missing: Failure input + predicate-passes paths for ValueTask Ensure overloads ---

    [Fact]
    public async Task Ensure_OnResultOfT_WithValueTaskPredicate_ShouldReturnSuccess_WhenPredicatePasses()
    {
        IResult<int> result = Result.Success(5);
        var ensured = await result.Ensure(
            x => ValueTask.FromResult(x > 0),
            new DomainError("VT_P", "vt-pred")
        );
        var value = ensured is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(5);
    }

    [Fact]
    public async Task Ensure_OnResultOfT_WithValueTaskPredicate_ShouldPropagateFailure_WhenAlreadyFailed()
    {
        IResult<int> result = Result.Failure<int>(Error);
        var called = false;
        var ensured = await result.Ensure(
            x =>
            {
                called = true;
                return ValueTask.FromResult(x > 0);
            },
            new DomainError("VT_P", "vt-pred")
        );
        called.Should().BeFalse();
        var error = ensured is IFailure f ? f.Error : null;
        error.Should().Be(Error);
    }

    [Fact]
    public async Task Ensure_OnResultOfT_WithValueTaskPredicateAndErrorMapper_ShouldReturnSuccess_WhenPredicatePasses()
    {
        IResult<int> result = Result.Success(5);
        var ensured = await result.Ensure(
            x => ValueTask.FromResult(x > 0),
            x => new DomainError("VT_PM", $"{x}")
        );
        var value = ensured is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(5);
    }

    [Fact]
    public async Task Ensure_OnResultOfT_WithValueTaskPredicateAndErrorMapper_ShouldPropagateFailure_WhenAlreadyFailed()
    {
        IResult<int> result = Result.Failure<int>(Error);
        var called = false;
        var ensured = await result.Ensure(
            x =>
            {
                called = true;
                return ValueTask.FromResult(x > 0);
            },
            x => new DomainError("VT_PM", $"{x}")
        );
        called.Should().BeFalse();
        var error = ensured is IFailure f ? f.Error : null;
        error.Should().Be(Error);
    }

    [Fact]
    public async Task Ensure_OnResultOfT_WithSyncPredicateAndValueTaskErrorMapper_ShouldReturnSuccess_WhenPredicatePasses()
    {
        IResult<int> result = Result.Success(5);
        var ensured = await result.Ensure(
            x => x > 0,
            x => ValueTask.FromResult<IError>(new DomainError("SP_VTE", $"{x}"))
        );
        var value = ensured is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(5);
    }

    [Fact]
    public async Task Ensure_OnResultOfT_WithSyncPredicateAndValueTaskErrorMapper_ShouldPropagateFailure_WhenAlreadyFailed()
    {
        IResult<int> result = Result.Failure<int>(Error);
        var called = false;
        var ensured = await result.Ensure(
            x =>
            {
                called = true;
                return x > 0;
            },
            x => ValueTask.FromResult<IError>(new DomainError("SP_VTE", $"{x}"))
        );
        called.Should().BeFalse();
        var error = ensured is IFailure f ? f.Error : null;
        error.Should().Be(Error);
    }

    [Fact]
    public async Task Ensure_OnResultOfT_WithValueTaskPredicateAndValueTaskErrorMapper_ShouldReturnSuccess_WhenPredicatePasses()
    {
        IResult<int> result = Result.Success(5);
        var ensured = await result.Ensure(
            x => ValueTask.FromResult(x > 0),
            x => ValueTask.FromResult<IError>(new DomainError("VT_VTE", $"{x}"))
        );
        var value = ensured is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(5);
    }

    [Fact]
    public async Task Ensure_OnResultOfT_WithValueTaskPredicateAndValueTaskErrorMapper_ShouldPropagateFailure_WhenAlreadyFailed()
    {
        IResult<int> result = Result.Failure<int>(Error);
        var called = false;
        var ensured = await result.Ensure(
            x =>
            {
                called = true;
                return ValueTask.FromResult(x > 0);
            },
            x => ValueTask.FromResult<IError>(new DomainError("VT_VTE", $"{x}"))
        );
        called.Should().BeFalse();
        var error = ensured is IFailure f ? f.Error : null;
        error.Should().Be(Error);
    }

    // --- Task<IResult<T>> with ValueTask predicate and error mapper combinations ---

    [Fact]
    public async Task Ensure_OnTaskResultOfT_WithValueTaskPredicateAndStaticError_ShouldReturnFailure()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Success<int>(-8));
        var ensured = await resultTask.Ensure(x => ValueTask.FromResult(x > 0), PredicateError);
        var error = ensured is IFailure f ? f.Error : null;
        error.Should().Be(PredicateError);
    }

    [Fact]
    public async Task Ensure_OnTaskResultOfT_WithValueTaskPredicateAndErrorMapper_ShouldReturnFailure()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Success<int>(-9));
        var ensured = await resultTask.Ensure(
            x => ValueTask.FromResult(x > 0),
            x => new DomainError("VTP_MAP", $"{x}")
        );
        var error = ensured is IFailure f ? f.Error : null;
        error!.Code.Should().Be("VTP_MAP");
    }

    [Fact]
    public async Task Ensure_OnTaskResultOfT_WithSyncPredicateAndValueTaskErrorMapper_ShouldReturnFailure()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Success<int>(-10));
        var ensured = await resultTask.Ensure(
            x => x > 0,
            x => ValueTask.FromResult<IError>(new DomainError("SP_VTE", $"{x}"))
        );
        var error = ensured is IFailure f ? f.Error : null;
        error!.Code.Should().Be("SP_VTE");
    }

    [Fact]
    public async Task Ensure_OnTaskResultOfT_WithValueTaskPredicateAndValueTaskErrorMapper_ShouldReturnFailure()
    {
        var resultTask = Task.FromResult<IResult<int>>(Result.Success<int>(-11));
        var ensured = await resultTask.Ensure(
            x => ValueTask.FromResult(x > 0),
            x => ValueTask.FromResult<IError>(new DomainError("VT_VTE", $"{x}"))
        );
        var error = ensured is IFailure f ? f.Error : null;
        error!.Code.Should().Be("VT_VTE");
    }

    // --- ValueTask<IResult<T>> receiver ---

    [Fact]
    public async Task Ensure_OnValueTaskResultOfT_WithSyncPredicate_ShouldReturnFailure_WhenPredicateFails()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Success<int>(-5));
        var ensured = await resultTask.Ensure(x => x > 0, new DomainError("VTR_SP", "vtr-sync"));
        var error = ensured is IFailure f ? f.Error : null;
        error!.Code.Should().Be("VTR_SP");
    }

    [Fact]
    public async Task Ensure_OnValueTaskResultOfT_WithSyncPredicate_ShouldReturnSuccess_WhenPasses()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Success<int>(5));
        var ensured = await resultTask.Ensure(x => x > 0, new DomainError("VTR_SP", "vtr-sync"));
        var value = ensured is ISuccess<int> s ? s.Value : (int?)null;
        value.Should().Be(5);
    }

    [Fact]
    public async Task Ensure_OnValueTaskResultOfT_WithAsyncPredicate_ShouldReturnFailure_WhenPredicateFails()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Success<int>(-6));
        var ensured = await resultTask.Ensure(
            x => Task.FromResult(x > 0),
            new DomainError("VTR_AP", "vtr-async")
        );
        var error = ensured is IFailure f ? f.Error : null;
        error!.Code.Should().Be("VTR_AP");
    }

    [Fact]
    public async Task Ensure_OnValueTaskResultOfT_WithValueTaskPredicate_ShouldReturnFailure_WhenPredicateFails()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Success<int>(-7));
        var ensured = await resultTask.Ensure(
            x => ValueTask.FromResult(x > 0),
            new DomainError("VTR_VTP", "vtr-vt")
        );
        var error = ensured is IFailure f ? f.Error : null;
        error!.Code.Should().Be("VTR_VTP");
    }

    // --- ValueTask<IResult<T>> with error mapper combinations ---

    [Fact]
    public async Task Ensure_OnValueTaskResultOfT_WithSyncPredicateAndErrorMapper_ShouldReturnFailure()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Success<int>(-8));
        var ensured = await resultTask.Ensure(
            x => x > 0,
            x => new DomainError("VTR_SP_EM", $"{x}")
        );
        var error = ensured is IFailure f ? f.Error : null;
        error!.Code.Should().Be("VTR_SP_EM");
    }

    [Fact]
    public async Task Ensure_OnValueTaskResultOfT_WithAsyncPredicateAndErrorMapper_ShouldReturnFailure()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Success<int>(-9));
        var ensured = await resultTask.Ensure(
            x => Task.FromResult(x > 0),
            x => new DomainError("VTR_AP_EM", $"{x}")
        );
        var error = ensured is IFailure f ? f.Error : null;
        error!.Code.Should().Be("VTR_AP_EM");
    }

    [Fact]
    public async Task Ensure_OnValueTaskResultOfT_WithValueTaskPredicateAndErrorMapper_ShouldReturnFailure()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Success<int>(-10));
        var ensured = await resultTask.Ensure(
            x => ValueTask.FromResult(x > 0),
            x => new DomainError("VTR_VTP_EM", $"{x}")
        );
        var error = ensured is IFailure f ? f.Error : null;
        error!.Code.Should().Be("VTR_VTP_EM");
    }

    [Fact]
    public async Task Ensure_OnValueTaskResultOfT_WithSyncPredicateAndTaskErrorMapper_ShouldReturnFailure()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Success<int>(-11));
        var ensured = await resultTask.Ensure(
            x => x > 0,
            x => Task.FromResult<IError>(new DomainError("VTR_SP_TEM", $"{x}"))
        );
        var error = ensured is IFailure f ? f.Error : null;
        error!.Code.Should().Be("VTR_SP_TEM");
    }

    [Fact]
    public async Task Ensure_OnValueTaskResultOfT_WithSyncPredicateAndValueTaskErrorMapper_ShouldReturnFailure()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Success<int>(-12));
        var ensured = await resultTask.Ensure(
            x => x > 0,
            x => ValueTask.FromResult<IError>(new DomainError("VTR_SP_VTEM", $"{x}"))
        );
        var error = ensured is IFailure f ? f.Error : null;
        error!.Code.Should().Be("VTR_SP_VTEM");
    }

    [Fact]
    public async Task Ensure_OnValueTaskResultOfT_WithAsyncPredicateAndTaskErrorMapper_ShouldReturnFailure()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Success<int>(-13));
        var ensured = await resultTask.Ensure(
            x => Task.FromResult(x > 0),
            x => Task.FromResult<IError>(new DomainError("VTR_AP_TEM", $"{x}"))
        );
        var error = ensured is IFailure f ? f.Error : null;
        error!.Code.Should().Be("VTR_AP_TEM");
    }

    [Fact]
    public async Task Ensure_OnValueTaskResultOfT_WithValueTaskPredicateAndValueTaskErrorMapper_ShouldReturnFailure()
    {
        var resultTask = ValueTask.FromResult<IResult<int>>(Result.Success<int>(-14));
        var ensured = await resultTask.Ensure(
            x => ValueTask.FromResult(x > 0),
            x => ValueTask.FromResult<IError>(new DomainError("VTR_VTP_VTEM", $"{x}"))
        );
        var error = ensured is IFailure f ? f.Error : null;
        error!.Code.Should().Be("VTR_VTP_VTEM");
    }
}
