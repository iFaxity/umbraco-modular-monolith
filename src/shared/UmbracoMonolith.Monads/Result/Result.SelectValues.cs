namespace UmbracoMonolith.Monads;

/// <summary>
/// Provides extension methods for extracting values from sequences of
/// <see cref="IResult{T}"/> types.
/// </summary>
public static class ResultSelectValuesExtensions
{
    extension<T>(IEnumerable<IResult<T>> results)
        where T : notnull
    {
        /// <summary>
        /// Extracts all success values from results, discarding failed results.
        /// </summary>
        /// <returns>
        /// An <see cref="IEnumerable{T}"/> of values from all
        /// <see cref="ISuccess{T}"/> elements in the sequence.
        /// </returns>
        public IEnumerable<T> SelectValues()
        {
            foreach (var result in results)
            {
                if (result is not ISuccess<T> success)
                    continue;

                yield return success.Value;
            }
        }
    }

    extension<T>(Task<IEnumerable<IResult<T>>> resultsTask)
        where T : notnull
    {
        /// <summary>
        /// Asynchronously extracts all success values from results, discarding
        /// failed results.
        /// </summary>
        /// <returns>
        /// A task that yields an <see cref="IEnumerable{T}"/> of values from
        /// all <see cref="ISuccess{T}"/> elements in the sequence.
        /// </returns>
        public async Task<IEnumerable<T>> SelectValues()
        {
            var results = await resultsTask;

            return results.SelectValues();
        }
    }

    extension<T>(ValueTask<IEnumerable<IResult<T>>> resultsTask)
        where T : notnull
    {
        /// <inheritdoc cref="SelectValues{T}(IEnumerable{IResult{T}})"/>
        public async ValueTask<IEnumerable<T>> SelectValues()
        {
            var results = await resultsTask;

            return results.SelectValues();
        }
    }
}
