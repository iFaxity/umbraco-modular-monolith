using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

namespace UmbracoMonolith.Monads;

/// <summary>
/// Represents a domain error implementing the <see cref="IError"/> interface.
/// </summary>
/// <remarks>
/// DomainError is a sealed record that encapsulates error information with a code and message.
/// It provides a concrete implementation of <see cref="IError"/> for quick, ad-hoc domain errors.
/// For richer custom errors, implement <see cref="IError"/> directly on your own record or class.
/// </remarks>
[DebuggerDisplay("{ToString(),nq}")]
public sealed record DomainError : IError
{
    /// <summary>
    /// Sentinel error representing a null or absent error value.
    /// </summary>
    public static readonly IError None = new DomainError();

    /// <summary>
    /// Initializes a new instance of the <see cref="DomainError"/> class with a code and message.
    /// </summary>
    /// <param name="code">The error code. Must not be null or whitespace.</param>
    /// <param name="message">The error message. Must not be null or whitespace.</param>
    /// <exception cref="ArgumentException">Thrown when <paramref name="code"/> or <paramref name="message"/> is null or whitespace.</exception>
    public DomainError(string code, string message)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);
        ArgumentException.ThrowIfNullOrWhiteSpace(message);

        Code = code;
        Message = message;
    }

    private DomainError()
    {
        Code = string.Empty;
        Message = string.Empty;
    }

    /// <inheritdoc/>
    public string Code { get; }

    /// <inheritdoc/>
    public string Message { get; }

    /// <summary>
    /// Determines whether the specified DomainError is equal to the current DomainError.
    /// </summary>
    /// <remarks>
    /// Equality is based on the error code comparison.
    /// </remarks>
    /// <param name="other">The DomainError to compare with the current instance.</param>
    /// <returns>
    /// <c>true</c> if the error codes are equal; otherwise, <c>false</c>.
    /// </returns>
    public bool Equals(DomainError? other) => Code == other?.Code;

    /// <inheritdoc/>
    public override int GetHashCode() => Code.GetHashCode();

    /// <summary>
    /// Returns a string representation of the error.
    /// </summary>
    public override string ToString()
    {
        if (IsNullOrNone(this))
            return "Error(None)";

        return $"Error({Code}): {Message}";
    }

    /// <summary>
    /// Checks whether the specified error is null or the <see cref="INone"/> sentinel.
    /// </summary>
    /// <param name="error">The error to check.</param>
    /// <returns>
    /// <c>true</c> if the error is null or the <see cref="INone"/> sentinel; otherwise <c>false</c>.
    /// </returns>
    public static bool IsNullOrNone([NotNullWhen(false)] IError? error) =>
        error is null || ReferenceEquals(error, None);
}
