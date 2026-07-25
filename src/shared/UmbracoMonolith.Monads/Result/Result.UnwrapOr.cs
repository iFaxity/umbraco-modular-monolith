using System.Diagnostics.CodeAnalysis;

namespace UmbracoMonolith.Monads;

/// <summary>
/// Provides extension methods for unwrapping values from <see cref="IResult{T}"/>
/// with a default fallback value.
/// </summary>
public static class ResultUnwrapOrExtensions
{
    extension<T>(IResult<T> result)
        where T : notnull
    {
        /// <summary>
        /// Gets the success value if the result is successful; otherwise,
        /// returns the default value.
        /// </summary>
        /// <param name="defaultValue">
        /// The value to return if the result is <see cref="IFailure"/>.
        /// </param>
        /// <returns>
        /// The success value if the result is <see cref="ISuccess{T}"/>;
        /// otherwise, the default value.
        /// </returns>
        [return: NotNullIfNotNull(nameof(defaultValue))]
        public T? UnwrapOr(T? defaultValue) =>
            result switch
            {
                ISuccess<T> success => success.Value,
                IFailure => defaultValue,
                _ => throw new InvalidOperationException(),
            };
    }

    extension<T>(Task<IResult<T>> resultTask)
        where T : notnull
    {
        /// <summary>
        /// Asynchronously gets the success value if the result is successful;
        /// otherwise, returns the default value.
        /// </summary>
        /// <param name="defaultValue">
        /// The value to return if the result is <see cref="IFailure"/>.
        /// </param>
        /// <returns>
        /// A task that yields the success value if the result is
        /// <see cref="ISuccess{T}"/>; otherwise, the default value.
        /// </returns>
        [return: NotNullIfNotNull(nameof(defaultValue))]
        public async Task<T?> UnwrapOr(T? defaultValue)
        {
            var result = await resultTask;

            return result.UnwrapOr(defaultValue);
        }
    }

    extension<T>(ValueTask<IResult<T>> resultTask)
        where T : notnull
    {
        /// <inheritdoc cref="UnwrapOr{T}(Task{IResult{T}}, T)"/>
        [return: NotNullIfNotNull(nameof(defaultValue))]
        public async ValueTask<T?> UnwrapOr(T? defaultValue)
        {
            var result = await resultTask;

            return result.UnwrapOr(defaultValue);
        }
    }
}
