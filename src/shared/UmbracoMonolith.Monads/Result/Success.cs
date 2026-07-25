using System.Diagnostics;

namespace UmbracoMonolith.Monads;

/// <summary>
/// Internal non-generic case representing a successful <see cref="IResult"/> with no value.
/// </summary>
[DebuggerDisplay("{ToString(),nq}")]
internal sealed class Success : ISuccess
{
    internal static readonly Success Instance = new();

    private Success() { }

    /// <inheritdoc/>
    public override string ToString() => "Success";
}
