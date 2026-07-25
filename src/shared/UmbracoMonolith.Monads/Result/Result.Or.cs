namespace UmbracoMonolith.Monads;

/// <summary>
/// Provides extension methods for fallback operations on <see cref="IResult"/>
/// types.
/// </summary>
public static class ResultOrExtensions
{
    extension(IResult result)
    {
        /// <summary>
        /// Returns the current result if successful; otherwise, returns the
        /// other result.
        /// </summary>
        public IResult Or(IResult other) =>
            result switch
            {
                ISuccess => result,
                IFailure => other,
                _ => throw new InvalidOperationException(),
            };
    }

    extension<T>(IResult<T> result)
        where T : notnull
    {
        /// <summary>
        /// Returns the current result if successful; otherwise, returns the
        /// other result.
        /// </summary>
        public IResult<T> Or(IResult<T> other) =>
            result switch
            {
                ISuccess<T> => result,
                IFailure => other,
                _ => throw new InvalidOperationException(),
            };
    }

    extension(Task<IResult> resultTask)
    {
        /// <summary>
        /// Asynchronously returns the current result if successful; otherwise,
        /// returns the other result.
        /// </summary>
        public async Task<IResult> Or(IResult other)
        {
            var result = await resultTask;

            return result.Or(other);
        }
    }

    extension<T>(Task<IResult<T>> resultTask)
        where T : notnull
    {
        /// <summary>
        /// Asynchronously returns the current result if successful; otherwise,
        /// returns the other result.
        /// </summary>
        public async Task<IResult<T>> Or(IResult<T> other)
        {
            var result = await resultTask;

            return result.Or(other);
        }
    }

    extension(ValueTask<IResult> resultTask)
    {
        /// <inheritdoc cref="Or(IResult, IResult)"/>
        public async ValueTask<IResult> Or(IResult other)
        {
            var result = await resultTask;

            return result.Or(other);
        }
    }

    extension<T>(ValueTask<IResult<T>> resultTask)
        where T : notnull
    {
        /// <inheritdoc cref="Or{T}(IResult{T}, IResult{T})"/>
        public async ValueTask<IResult<T>> Or(IResult<T> other)
        {
            var result = await resultTask;

            return result.Or(other);
        }
    }
}
