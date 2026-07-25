namespace UmbracoMonolith.Monads;

/// <summary>
/// Interface representing a present <see cref="IOption{T}"/> that carries a value of type <typeparamref name="T"/>.
/// </summary>
/// <typeparam name="T">The type of the contained value; must be non-nullable.</typeparam>
public interface ISome<out T> : IOption<T>
    where T : notnull
{
    /// <summary>The non-null value wrapped by this instance.</summary>
    T Value { get; }
}
