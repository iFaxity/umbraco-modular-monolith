using System.Diagnostics;

namespace UmbracoMonolith.Monads;

/// <summary>
/// Internal generic case representing a failed <see cref="IResult{T}"/> for a
/// specific <typeparamref name="T"/>.
/// </summary>
/// <typeparam name="T">The type of the success value; must be non-nullable.</typeparam>
[DebuggerDisplay("{ToString(),nq}")]
internal sealed class Failure<T> : IFailure<T>
    where T : notnull
{
    internal Failure(IError error)
    {
        ArgumentNullException.ThrowIfNull(error);
        Error = error;
    }

    /// <summary>The error that caused the failure.</summary>
    public IError Error { get; }

    /// <inheritdoc/>
    public override string ToString() => $"Failure({Error.Code}): {Error.Message}";
}
