namespace UmbracoMonolith.Monads;

/// <summary>
/// Marker interface representing a successful <see cref="IResult"/> with no value.
/// </summary>
public interface ISuccess : IResult { }

/// <summary>
/// Interface representing a successful <see cref="IResult{T}"/> that carries a value of type <typeparamref name="T"/>.
/// </summary>
/// <typeparam name="T">The type of the success value; must be non-nullable.</typeparam>
public interface ISuccess<out T> : IResult<T>, ISuccess
    where T : notnull
{
    /// <summary>The value produced by the successful operation.</summary>
    T Value { get; }
}
