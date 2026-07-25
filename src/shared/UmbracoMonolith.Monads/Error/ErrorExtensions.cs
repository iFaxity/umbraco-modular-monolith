namespace UmbracoMonolith.Monads;

/// <summary>
/// Provides extension methods for the <see cref="IError"/> interface.
/// </summary>
public static class ErrorExtensions
{
    extension(IError error)
    {
        /// <summary>
        /// Extracts the underlying exception from a <see cref="IRuntimeError"/>
        /// if present.
        /// </summary>
        /// <returns>
        /// The underlying <see cref="Exception"/> if the error is a
        /// <see cref="IRuntimeError"/>; otherwise, <c>null</c>.
        /// </returns>
        public Exception? GetException() =>
            error is IRuntimeError runtimeError ? runtimeError.Exception : null;
    }
}
