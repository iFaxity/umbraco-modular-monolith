namespace UmbracoMonolith.Monads;

/// <summary>
/// Static factory class for creating <see cref="IResult"/> and <see cref="IResult{T}"/> instances.
/// </summary>
public static class Result
{
    /// <summary>Returns a successful <see cref="IResult"/>.</summary>
    public static IResult Success() => Monads.Success.Instance;

    /// <summary>Returns a successful <see cref="IResult{T}"/> carrying the given value.</summary>
    /// <typeparam name="T">The type of the success value; must be non-nullable.</typeparam>
    /// <param name="value">The success value.</param>
    public static IResult<T> Success<T>(T value)
        where T : notnull => new Success<T>(value);

    /// <summary>Returns a failed <see cref="IResult"/> carrying the given error.</summary>
    /// <param name="error">The error that caused the failure.</param>
    public static IResult Failure(IError error)
    {
        DomainError.IsNullOrNone(error);

        return new Failure(error);
    }

    /// <summary>Returns a failed <see cref="IResult{T}"/> carrying the given error.</summary>
    /// <typeparam name="T">The type of the success value; must be non-nullable.</typeparam>
    /// <param name="error">The error that caused the failure.</param>
    public static IResult<T> Failure<T>(IError error)
        where T : notnull
    {
        DomainError.IsNullOrNone(error);

        return new Failure<T>(error);
    }

    /// <summary>Returns a failed <see cref="IResult"/> with the given code and message.</summary>
    public static IResult Failure(string code, string message) =>
        Failure(new DomainError(code, message));

    /// <summary>Returns a failed <see cref="IResult{T}"/> with the given code and message.</summary>
    public static IResult<T> Failure<T>(string code, string message)
        where T : notnull => Failure<T>(new DomainError(code, message));

    /// <summary>
    /// Returns a successful result if the condition is true; otherwise returns
    /// a failure produced by the error factory.
    /// </summary>
    public static IResult Ensure(bool condition, Func<IError> error) =>
        condition ? Success() : Failure(error());

    /// <summary>
    /// Returns a successful result if the predicate returns true; otherwise
    /// returns a failure produced by the error factory.
    /// </summary>
    public static IResult Ensure(Func<bool> predicate, Func<IError> error) =>
        predicate() ? Success() : Failure(error());

    /// <summary>
    /// Asynchronously returns a successful result if the async predicate
    /// returns true; otherwise returns a failure produced by the error factory.
    /// </summary>
    public static async Task<IResult> EnsureAsync(Func<Task<bool>> predicate, Func<IError> error)
    {
        var match = await predicate();

        return match ? Success() : Failure(error());
    }

    /// <summary>
    /// Returns the result of the factory function (monadic bind for <see cref="IResult{T}"/>).
    /// </summary>
    public static IResult<T> Bind<T>(Func<IResult<T>> result)
        where T : notnull => result();

    /// <summary>
    /// Asynchronously returns the result of the async factory function.
    /// </summary>
    public static Task<IResult<T>> Bind<T>(Func<Task<IResult<T>>> result)
        where T : notnull => result();

    // --- Execute ---

    /// <summary>
    /// Executes the action and returns a successful result; returns a
    /// <see cref="IFailure"/> wrapping a <c>RuntimeError</c> if the action throws.
    /// </summary>
    public static IResult Execute(Action action)
    {
        try
        {
            action();

            return Success();
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            RuntimeError error = new(ex);

            return Failure(error);
        }
    }

    /// <summary>
    /// Asynchronously executes the action and returns a successful result;
    /// returns a <see cref="IFailure"/> wrapping a <c>RuntimeError</c> if the
    /// action throws.
    /// </summary>
    public static Task<IResult> Execute(Func<Task> action) => WrapAsync(action);

    /// <summary>
    /// Asynchronously executes the cancellable action and returns a successful
    /// result; returns a <see cref="IFailure"/> wrapping a <c>RuntimeError</c>
    /// if the action throws. Cancellation is propagated.
    /// </summary>
    public static Task<IResult> Execute(
        Func<CancellationToken, Task> action,
        CancellationToken ct
    ) => WrapAsync(() => action(ct));

    /// <summary>
    /// Executes the function and wraps its return value in a successful
    /// <see cref="IResult{T}"/>; returns a <see cref="IFailure"/> wrapping a
    /// <c>RuntimeError</c> if the function throws.
    /// </summary>
    public static IResult<T> Execute<T>(Func<T> function)
        where T : notnull
    {
        try
        {
            return Success(function());
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            RuntimeError error = new(ex);

            return Failure<T>(error);
        }
    }

    /// <summary>
    /// Asynchronously executes the function and wraps its return value in a
    /// successful <see cref="IResult{T}"/>; returns a <see cref="IFailure"/>
    /// wrapping a <c>RuntimeError</c> if the function throws.
    /// </summary>
    public static Task<IResult<T>> Execute<T>(Func<Task<T>> function)
        where T : notnull => WrapAsync<T>(function);

    /// <summary>
    /// Asynchronously executes the cancellable function and wraps its return
    /// value in a successful <see cref="IResult{T}"/>; returns a
    /// <see cref="IFailure"/> wrapping a <c>RuntimeError</c> if the function
    /// throws. Cancellation is propagated.
    /// </summary>
    public static Task<IResult<T>> Execute<T>(
        Func<CancellationToken, Task<T>> function,
        CancellationToken ct
    )
        where T : notnull => WrapAsync<T>(() => function(ct));

    // --- Combine ---

    /// <summary>
    /// Combines a sequence of results into a single result. All results are
    /// evaluated; if any fail, a <see cref="IFailure"/> containing an
    /// <see cref="AggregateError"/> of all errors is returned.
    /// </summary>
    public static IResult Combine(IEnumerable<IResult> results)
    {
        List<IError> errors = [.. results.SelectErrors()];

        if (errors is not { Count: >= 1 })
            return Success();

        AggregateError aggregateError = new(errors);

        return Failure(aggregateError);
    }

    /// <summary>
    /// Combines a set of results into a single result. All results are
    /// evaluated; if any fail, a <see cref="IFailure"/> containing an
    /// <see cref="AggregateError"/> of all errors is returned.
    /// </summary>
    public static IResult Combine(params IResult[] results) => Combine(results.AsEnumerable());

    // --- Private helpers ---

    private static async Task<IResult> WrapAsync(Func<Task> body)
    {
        try
        {
            await body();

            return Success();
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            RuntimeError error = new(ex);

            return Failure(error);
        }
    }

    private static async Task<IResult<T>> WrapAsync<T>(Func<Task<T>> body)
        where T : notnull
    {
        try
        {
            var value = await body();

            return Success(value);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            RuntimeError error = new(ex);

            return Failure<T>(error);
        }
    }
}
