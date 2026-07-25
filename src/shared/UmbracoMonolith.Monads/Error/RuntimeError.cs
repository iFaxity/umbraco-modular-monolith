using System.Diagnostics;

namespace UmbracoMonolith.Monads;

/// <summary>
/// Represents a runtime error that wraps an underlying exception.
/// </summary>
/// <remarks>
/// The RuntimeError is a sealed record that implements <see cref="IError"/> and <see cref="IRuntimeError"/>.
/// It encapsulates an exception and provides access to it through the <see cref="IRuntimeError.Exception"/> property.
/// The error message is derived from the exception's message.
/// </remarks>
[DebuggerDisplay("{ToString(),nq}")]
public sealed record RuntimeError : IError, IRuntimeError
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RuntimeError"/> class with an exception.
    /// </summary>
    /// <param name="exception">The underlying exception that caused this runtime error. Must not be <c>null</c>.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="exception"/> is <c>null</c>.</exception>
    public RuntimeError(Exception exception)
    {
        ArgumentNullException.ThrowIfNull(exception);
        Exception = exception;
    }

    /// <inheritdoc/>
    public string Code => nameof(RuntimeError);

    /// <inheritdoc/>
    public string Message => Exception.Message;

    /// <inheritdoc/>
    public Exception Exception { get; }

    /// <summary>
    /// Returns a string representation of the <see cref="RuntimeError"/>.
    /// </summary>
    public override string ToString() => $"{nameof(RuntimeError)}: {Message}";
}
