namespace UmbracoMonolith.Monads;

/// <summary>
/// Marker interface for the result of an operation with no return value.
/// </summary>
public interface IResult { }

/// <summary>
/// Marker interface for the result of an operation that produces a value of type <typeparamref name="T"/>.
/// </summary>
/// <typeparam name="T">The type of the success value; must be non-nullable.</typeparam>
public interface IResult<out T> : IResult
    where T : notnull { }
