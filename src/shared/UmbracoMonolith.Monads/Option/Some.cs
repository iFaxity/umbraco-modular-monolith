using System.Diagnostics;

namespace UmbracoMonolith.Monads;

/// <summary>
/// Public case representing a present <see cref="IOption{T}"/> that carries a value of
/// type <typeparamref name="T"/>.
/// </summary>
/// <typeparam name="T">The type of the contained value; must be non-nullable.</typeparam>
[DebuggerDisplay("{ToString(),nq}")]
internal sealed class Some<T> : ISome<T>
    where T : notnull
{
    /// <summary>The non-null value wrapped by this instance.</summary>
    public T Value { get; }

    /// <summary>
    /// Initializes a new <see cref="ISome{T}"/> with the given value.
    /// </summary>
    /// <param name="value">The contained value. Must not be <c>null</c>.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="value"/> is <c>null</c>.</exception>
    internal Some(T value)
    {
        ArgumentNullException.ThrowIfNull(value);
        Value = value;
    }

    /// <inheritdoc/>
    public override string ToString() => $"Some({Value})";
}
