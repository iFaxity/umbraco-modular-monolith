namespace UmbracoMonolith.Monads;

/// <summary>
/// Provides extension methods for zipping <see cref="IResult{T}"/> values into tuples.
/// </summary>
public static class ResultZipExtensions
{
    extension<T>(IResult<T> result)
        where T : notnull
    {
        /// <summary>
        /// Combines this result with another into a tuple if both succeed; if
        /// either fails, returns a failure. If both fail, the errors are
        /// collected into an <see cref="AggregateError"/>.
        /// </summary>
        /// <typeparam name="TOther">
        /// The type of the other success value; must be non-nullable.
        /// </typeparam>
        /// <param name="other">The result to zip with.</param>
        /// <returns>
        /// A <see cref="IResult{T}"/> containing a tuple of both values if both
        /// succeed; otherwise a <see cref="IFailure"/> with the collected errors.
        /// </returns>
        public IResult<(T, TOther)> Zip<TOther>(IResult<TOther> other)
            where TOther : notnull =>
            (result, other) switch
            {
                (ISuccess<T> left, ISuccess<TOther> right) => Result.Success(
                    (left.Value, right.Value)
                ),
                (IFailure left, IFailure right) => Result.Failure<(T, TOther)>(
                    new AggregateError([left.Error, right.Error])
                ),
                (IFailure left, ISuccess<TOther>) => Result.Failure<(T, TOther)>(left.Error),
                (ISuccess<T>, IFailure right) => Result.Failure<(T, TOther)>(right.Error),
                _ => throw new InvalidOperationException(),
            };
    }

    extension<T>(Task<IResult<T>> resultTask)
        where T : notnull
    {
        /// <inheritdoc cref="Zip{T, TOther}(IResult{T}, IResult{TOther})"/>
        public async Task<IResult<(T, TOther)>> Zip<TOther>(IResult<TOther> other)
            where TOther : notnull
        {
            var result = await resultTask;

            return result.Zip(other);
        }
    }

    extension<T>(ValueTask<IResult<T>> resultTask)
        where T : notnull
    {
        /// <inheritdoc cref="Zip{T, TOther}(IResult{T}, IResult{TOther})"/>
        public async ValueTask<IResult<(T, TOther)>> Zip<TOther>(IResult<TOther> other)
            where TOther : notnull
        {
            var result = await resultTask;

            return result.Zip(other);
        }
    }
}
