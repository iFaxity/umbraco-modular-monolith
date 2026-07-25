namespace UmbracoMonolith.Monads;

/// <summary>
/// Provides extension methods for converting <see cref="IResult{T}"/> monads to
/// <see cref="IOption{T}"/> monads.
/// </summary>
public static class ResultToOptionExtensions
{
    extension<T>(IResult<T> result)
        where T : notnull
    {
        /// <summary>
        /// Converts the <see cref="IResult{T}"/> to an <see cref="IOption{T}"/>.
        /// </summary>
        /// <returns>
        /// A <see cref="ISome{T}"/> containing the value if the result is
        /// <see cref="ISuccess{T}"/>; otherwise <see cref="INone"/>.
        /// </returns>
        public IOption<T> ToOption() =>
            result switch
            {
                ISuccess<T> success => Option.Some(success.Value),
                IFailure => Option.None<T>(),
                _ => throw new InvalidOperationException(),
            };
    }

    extension<T>(Task<IResult<T>> resultTask)
        where T : notnull
    {
        /// <inheritdoc cref="ToOption{T}(IResult{T})"/>
        public async Task<IOption<T>> ToOption()
        {
            var result = await resultTask;

            return result.ToOption();
        }
    }

    extension<T>(ValueTask<IResult<T>> resultTask)
        where T : notnull
    {
        /// <inheritdoc cref="ToOption{T}(IResult{T})"/>
        public async ValueTask<IOption<T>> ToOption()
        {
            var result = await resultTask;

            return result.ToOption();
        }
    }
}
