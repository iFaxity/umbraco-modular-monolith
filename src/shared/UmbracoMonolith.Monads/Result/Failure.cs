using System.Diagnostics;

namespace UmbracoMonolith.Monads;

/// <summary>
/// Internal non-generic case representing a failed <see cref="IResult"/>.
/// </summary>
[DebuggerDisplay("{ToString(),nq}")]
internal sealed class Failure : IFailure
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
