namespace UmbracoMonolith.Monads;

/// <summary>
/// Represents an error with an associated code and message.
/// </summary>
/// <remarks>
/// <see cref="IError"/> is the base abstraction for all error types in the monad library.
/// Implementations must provide a unique code to identify the error type and a descriptive message.
/// </remarks>
public interface IError
{
    /// <summary>
    /// Gets the unique identifier for the error.
    /// </summary>
    /// <remarks>
    /// The code should be a short, machine-readable string that uniquely identifies the error type.
    /// </remarks>
    /// <example>
    /// "USER_NOT_FOUND"
    /// </example>
    string Code { get; }

    /// <summary>
    /// Gets the descriptive message for the error.
    /// </summary>
    /// <remarks>
    /// The message should provide additional context about why the error occurred and may be displayed to users.
    /// </remarks>
    /// <example>
    /// "The user with the specified ID could not be found in the database."
    /// </example>
    string Message { get; }
}
