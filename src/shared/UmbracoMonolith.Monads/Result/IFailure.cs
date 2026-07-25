namespace UmbracoMonolith.Monads;

/// <summary>
/// Interface representing a failed <see cref="IResult"/> that carries an <see cref="IError"/>.
/// </summary>
public interface IFailure : IResult
{
    /// <summary>The error that caused the failure.</summary>
    IError Error { get; }
}

/// <summary>
/// Interface representing a failed <see cref="IResult{T}"/> that carries an <see cref="IError"/>.
/// </summary>
/// <typeparam name="T">The type of the success value; must be non-nullable.</typeparam>
public interface IFailure<out T> : IResult<T>, IFailure
    where T : notnull { }
