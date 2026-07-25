namespace UmbracoMonolith.Monads;

/// <summary>
/// Provides extension methods for the <see cref="IResult"/> type.
/// </summary>
public static class ResultAndExtensions
{
    extension(IResult result)
    {
        /// <summary>
        /// Returns the other <see cref="IResult{T}"/> if successful; otherwise,
        /// returns a failure with the current error.
        /// </summary>
        /// <typeparam name="T">The type of the success value; must be non-null.</typeparam>
        /// <param name="other">
        /// The <see cref="IResult{T}"/> to return if the current result is
        /// <see cref="ISuccess"/>.
        /// </param>
        /// <returns>
        /// The <paramref name="other"/> <see cref="IResult{T}"/> if the current
        /// result is <see cref="ISuccess"/>; otherwise, a failed result with the
        /// current error.
        /// </returns>
        public IResult<T> And<T>(IResult<T> other)
            where T : notnull =>
            result switch
            {
                ISuccess => other,
                IFailure failure => Result.Failure<T>(failure.Error),
                _ => throw new InvalidOperationException(),
            };
    }

    extension(Task<IResult> resultTask)
    {
        /// <summary>
        /// Asynchronously returns the other <see cref="IResult{T}"/> if
        /// successful; otherwise, returns a failure with the current error.
        /// </summary>
        /// <typeparam name="T">The type of the success value; must be non-null.</typeparam>
        /// <param name="other">
        /// The <see cref="IResult{T}"/> to return if the current result is
        /// <see cref="ISuccess"/>.
        /// </param>
        /// <returns>
        /// A task that yields the <paramref name="other"/>
        /// <see cref="IResult{T}"/> if the current result is
        /// <see cref="ISuccess"/>; otherwise, a failed result with the current
        /// error.
        /// </returns>
        public async Task<IResult<T>> And<T>(IResult<T> other)
            where T : notnull
        {
            var result = await resultTask;

            return result.And(other);
        }
    }

    extension(ValueTask<IResult> resultTask)
    {
        /// <inheritdoc cref="And{T}(IResult, IResult{T})"/>
        public async ValueTask<IResult<T>> And<T>(IResult<T> other)
            where T : notnull
        {
            var result = await resultTask;

            return result.And(other);
        }
    }
}
