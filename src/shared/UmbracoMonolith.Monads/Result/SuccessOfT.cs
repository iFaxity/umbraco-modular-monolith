using System.Diagnostics;

namespace UmbracoMonolith.Monads;

/// <summary>
/// Internal generic case representing a successful <see cref="IResult{T}"/> that carries a value
/// of type <typeparamref name="T"/>.
/// </summary>
/// <typeparam name="T">The type of the success value; must be non-nullable.</typeparam>
[DebuggerDisplay("{ToString(),nq}")]
internal sealed class Success<T> : ISuccess<T>
    where T : notnull
{
    internal Success(T value)
    {
        ArgumentNullException.ThrowIfNull(value);
        Value = value;
    }

    /// <summary>The value produced by the successful operation.</summary>
    public T Value { get; }

    /// <inheritdoc/>
    public override string ToString() => $"Success({Value})";
}
