using System.Diagnostics;

namespace UmbracoMonolith.Monads;

/// <summary>
/// Represents an error that occurs when attempting to access a value from a <see cref="INone"/> state of a <see cref="IOption{T}"/> monad.
/// </summary>
/// <remarks>
/// Use <see cref="Default"/> for a standard error instance.
/// </remarks>
[DebuggerDisplay("{ToString(),nq}")]
public sealed record OptionNoneError : IError
{
    private const string ERROR_CODE = nameof(OptionNoneError);

    /// <summary>
    /// Gets the default instance of <see cref="OptionNoneError"/> with a standard message.
    /// </summary>
    public static readonly OptionNoneError Default = new("The option is none.");

    /// <summary>
    /// Initializes a new instance of the <see cref="OptionNoneError"/> class with a custom message.
    /// </summary>
    /// <param name="message">The error message describing the context of the error.</param>
    /// <exception cref="ArgumentException">Thrown when <paramref name="message"/> is null or whitespace.</exception>
    public OptionNoneError(string message)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(message);
        Message = message;
    }

    /// <inheritdoc/>
    public string Code => ERROR_CODE;

    /// <inheritdoc/>
    public string Message { get; }

    /// <summary>
    /// Returns a string representation of the <see cref="OptionNoneError"/>.
    /// </summary>
    public override string ToString() => $"{ERROR_CODE}: {Message}";
}
