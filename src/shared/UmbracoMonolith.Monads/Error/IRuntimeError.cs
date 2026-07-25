namespace UmbracoMonolith.Monads;

/// <summary>
/// Represents a runtime error that wraps an underlying exception.
/// </summary>
/// <remarks>
/// The IRuntimeError interface extends <see cref="IError" /> to provide a contract for errors that originate from exceptions.
/// This allows runtime exceptions to be integrated into the error handling monad pattern.
/// </remarks>
public interface IRuntimeError : IError
{
    /// <summary>
    /// Gets the underlying exception associated with this runtime error.
    /// </summary>
    /// <value>
    /// The <see cref="Exception"/> that caused this runtime error.
    /// </value>
    Exception Exception { get; }
}
