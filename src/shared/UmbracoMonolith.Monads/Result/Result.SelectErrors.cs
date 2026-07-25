namespace UmbracoMonolith.Monads;

/// <summary>
/// Provides extension methods for extracting errors from sequences of
/// <see cref="IResult"/> types.
/// </summary>
public static class ResultSelectErrorsExtensions
{
    extension(IEnumerable<IResult> results)
    {
        /// <summary>
        /// Extracts all errors from failed results, discarding successful
        /// results.
        /// </summary>
        /// <returns>
        /// An <see cref="IEnumerable{T}"/> of <see cref="IError"/> from all
        /// <see cref="IFailure"/> elements in the sequence.
        /// </returns>
        public IEnumerable<IError> SelectErrors()
        {
            foreach (var result in results)
            {
                if (result is not IFailure failure)
                    continue;

                yield return failure.Error;
            }
        }
    }

    extension<T>(IEnumerable<IResult<T>> results)
        where T : notnull
    {
        /// <summary>
        /// Extracts all errors from failed results, discarding successful
        /// results.
        /// </summary>
        /// <returns>
        /// An <see cref="IEnumerable{T}"/> of <see cref="IError"/> from all
        /// <see cref="IFailure"/> elements in the sequence.
        /// </returns>
        public IEnumerable<IError> SelectErrors()
        {
            foreach (var result in results)
            {
                if (result is not IFailure failure)
                    continue;

                yield return failure.Error;
            }
        }
    }

    extension(Task<IEnumerable<IResult>> resultsTask)
    {
        /// <summary>
        /// Asynchronously extracts all errors from failed results, discarding
        /// successful results.
        /// </summary>
        /// <returns>
        /// A task that yields an <see cref="IEnumerable{T}"/> of
        /// <see cref="IError"/> from all <see cref="IFailure"/> elements in the
        /// sequence.
        /// </returns>
        public async Task<IEnumerable<IError>> SelectErrors()
        {
            var results = await resultsTask;

            return results.SelectErrors();
        }
    }

    extension<T>(Task<IEnumerable<IResult<T>>> resultsTask)
        where T : notnull
    {
        /// <summary>
        /// Asynchronously extracts all errors from failed results, discarding
        /// successful results.
        /// </summary>
        /// <returns>
        /// A task that yields an <see cref="IEnumerable{T}"/> of
        /// <see cref="IError"/> from all <see cref="IFailure"/> elements in the
        /// sequence.
        /// </returns>
        public async Task<IEnumerable<IError>> SelectErrors()
        {
            var results = await resultsTask;

            return results.SelectErrors();
        }
    }

    extension(ValueTask<IEnumerable<IResult>> resultsTask)
    {
        /// <inheritdoc cref="SelectErrors(IEnumerable{IResult})"/>
        public async ValueTask<IEnumerable<IError>> SelectErrors()
        {
            var results = await resultsTask;

            return results.SelectErrors();
        }
    }

    extension<T>(ValueTask<IEnumerable<IResult<T>>> resultsTask)
        where T : notnull
    {
        /// <inheritdoc cref="SelectErrors{T}(IEnumerable{IResult{T}})"/>
        public async ValueTask<IEnumerable<IError>> SelectErrors()
        {
            var results = await resultsTask;

            return results.SelectErrors();
        }
    }
}
