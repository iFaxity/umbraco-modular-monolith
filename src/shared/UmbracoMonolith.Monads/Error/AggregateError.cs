using System.Diagnostics;

namespace UmbracoMonolith.Monads;

/// <summary>
/// An error that aggregates multiple errors.
/// </summary>
[DebuggerDisplay("{ToString(),nq}")]
public sealed record class AggregateError : IError
{
    private const string ERROR_CODE = nameof(AggregateError);
    private const string ERROR_MESSAGE = "Multiple errors occurred";
    private readonly IError[] _innerErrors;

    /// <inheritdoc/>
    public string Code => ERROR_CODE;

    /// <inheritdoc/>
    public string Message { get; }

    /// <summary>
    /// The errors that were aggregated.
    /// </summary>
    public IReadOnlyList<IError> Errors => Array.AsReadOnly(_innerErrors);

    /// <summary>
    /// Initializes a new instance of the <see cref="AggregateError"/> class with a message.
    /// </summary>
    /// <param name="message">The error message. Must not be null or whitespace.</param>
    /// <param name="innerErrors">The inner errors</param>
    /// <exception cref="ArgumentException">Thrown when <paramref name="message"/> is null or whitespace.</exception>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="innerErrors"/> is null.</exception>
    public AggregateError(string message, IEnumerable<IError> innerErrors)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(message);
        ArgumentNullException.ThrowIfNull(innerErrors);
        Message = message;
        _innerErrors = [.. innerErrors];
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="AggregateError"/> class with a default message.
    /// </summary>
    /// <param name="innerErrors">The inner errors</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="innerErrors"/> is null.</exception>
    public AggregateError(IEnumerable<IError> innerErrors)
        : this(ERROR_MESSAGE, innerErrors) { }
}
