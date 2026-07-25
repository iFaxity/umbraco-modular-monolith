using System.Diagnostics;

namespace UmbracoMonolith.Monads;

/// <summary>
/// Public generic case representing an absent <see cref="IOption{T}"/> for a
/// specific <typeparamref name="T"/>.
/// </summary>
/// <typeparam name="T">The type of the absent value; must be non-nullable.</typeparam>
[DebuggerDisplay("{ToString(),nq}")]
internal sealed class None<T> : IOption<T>, INone
    where T : notnull
{
    internal static readonly None<T> Instance = new();

    private None() { }

    /// <inheritdoc/>
    public override string ToString() => "None";
}
