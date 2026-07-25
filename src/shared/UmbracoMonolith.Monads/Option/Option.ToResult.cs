namespace UmbracoMonolith.Monads;

/// <summary>
/// Provides extension methods for converting <see cref="IOption{T}"/> monads to
/// <see cref="IResult{T}"/> monads.
/// </summary>
public static class OptionToResultExtensions
{
    extension<T>(IOption<T> option)
        where T : notnull
    {
        /// <summary>
        /// Converts the <see cref="IOption{T}"/> to an <see cref="IResult{T}"/>
        /// using <see cref="OptionNoneError.Default"/>.
        /// </summary>
        /// <returns>
        /// An <see cref="IResult{T}"/> in <see cref="ISuccess{T}"/> state if the
        /// option is <see cref="ISome{T}"/>; otherwise, <see cref="IFailure"/>
        /// with <see cref="OptionNoneError.Default"/>.
        /// </returns>
        public IResult<T> ToResult() =>
            option switch
            {
                ISome<T> some => Result.Success(some.Value),
                INone => Result.Failure<T>(OptionNoneError.Default),
                _ => throw new InvalidOperationException(),
            };

        /// <summary>
        /// Converts the <see cref="IOption{T}"/> to an <see cref="IResult{T}"/>
        /// using the provided error.
        /// </summary>
        /// <param name="error">
        /// The <see cref="IError"/> to use if the option is <see cref="INone"/>.
        /// </param>
        /// <returns>
        /// An <see cref="IResult{T}"/> in <see cref="ISuccess{T}"/> state if the
        /// option is <see cref="ISome{T}"/>; otherwise, <see cref="IFailure"/>
        /// with the provided error.
        /// </returns>
        public IResult<T> ToResult(IError error) =>
            option switch
            {
                ISome<T> some => Result.Success(some.Value),
                INone => Result.Failure<T>(error),
                _ => throw new InvalidOperationException(),
            };

        /// <summary>
        /// Converts the <see cref="IOption{T}"/> to an <see cref="IResult{T}"/>
        /// using a lazy error selector.
        /// </summary>
        /// <param name="selector">
        /// A function that produces an <see cref="IError"/> if the option is
        /// <see cref="INone"/>.
        /// </param>
        /// <returns>
        /// An <see cref="IResult{T}"/> in <see cref="ISuccess{T}"/> state if the
        /// option is <see cref="ISome{T}"/>; otherwise, <see cref="IFailure"/>
        /// with the error from the selector.
        /// </returns>
        public IResult<T> ToResult(Func<IError> selector) =>
            option switch
            {
                ISome<T> some => Result.Success(some.Value),
                INone => Result.Failure<T>(selector()),
                _ => throw new InvalidOperationException(),
            };

        /// <summary>
        /// Asynchronously converts the <see cref="IOption{T}"/> to an
        /// <see cref="IResult{T}"/> using an async error selector.
        /// </summary>
        /// <param name="selector">
        /// An async function that produces an <see cref="IError"/> if the option
        /// is <see cref="INone"/>.
        /// </param>
        /// <returns>
        /// A task that yields an <see cref="IResult{T}"/> in <see cref="ISuccess{T}"/>
        /// state if the option is <see cref="ISome{T}"/>; otherwise,
        /// <see cref="IFailure"/> with the error from the async selector.
        /// </returns>
        public async Task<IResult<T>> ToResult(Func<Task<IError>> selector)
        {
            if (option is ISome<T> some)
                return Result.Success(some.Value);

            var error = await selector();

            return Result.Failure<T>(error);
        }

        /// <inheritdoc cref="ToResult{T}(IOption{T}, Func{Task{IError}})"/>
        public async ValueTask<IResult<T>> ToResult(Func<ValueTask<IError>> selector)
        {
            if (option is ISome<T> some)
                return Result.Success(some.Value);

            var error = await selector();

            return Result.Failure<T>(error);
        }
    }

    extension<T>(Task<IOption<T>> optionTask)
        where T : notnull
    {
        /// <inheritdoc cref="ToResult{T}(IOption{T})"/>
        public async Task<IResult<T>> ToResult()
        {
            var option = await optionTask;

            return option.ToResult();
        }

        /// <inheritdoc cref="ToResult{T}(IOption{T}, IError)"/>
        public async Task<IResult<T>> ToResult(IError error)
        {
            var option = await optionTask;

            return option.ToResult(error);
        }

        /// <inheritdoc cref="ToResult{T}(IOption{T}, Func{IError})"/>
        public async Task<IResult<T>> ToResult(Func<IError> selector)
        {
            var option = await optionTask;

            return option.ToResult(selector);
        }

        /// <inheritdoc cref="ToResult{T}(IOption{T}, Func{Task{IError}})"/>
        public async Task<IResult<T>> ToResult(Func<Task<IError>> selector)
        {
            var option = await optionTask;

            return await option.ToResult(selector);
        }

        /// <inheritdoc cref="ToResult{T}(IOption{T}, Func{ValueTask{IError}})"/>
        public async ValueTask<IResult<T>> ToResult(Func<ValueTask<IError>> selector)
        {
            var option = await optionTask;

            return await option.ToResult(selector);
        }
    }

    extension<T>(ValueTask<IOption<T>> optionTask)
        where T : notnull
    {
        /// <inheritdoc cref="ToResult{T}(IOption{T})"/>
        public async ValueTask<IResult<T>> ToResult()
        {
            var option = await optionTask;

            return option.ToResult();
        }

        /// <inheritdoc cref="ToResult{T}(IOption{T}, IError)"/>
        public async ValueTask<IResult<T>> ToResult(IError error)
        {
            var option = await optionTask;

            return option.ToResult(error);
        }

        /// <inheritdoc cref="ToResult{T}(IOption{T}, Func{IError})"/>
        public async ValueTask<IResult<T>> ToResult(Func<IError> selector)
        {
            var option = await optionTask;

            return option.ToResult(selector);
        }

        /// <inheritdoc cref="ToResult{T}(IOption{T}, Func{Task{IError}})"/>
        public async ValueTask<IResult<T>> ToResult(Func<Task<IError>> selector)
        {
            var option = await optionTask;

            return await option.ToResult(selector);
        }

        /// <inheritdoc cref="ToResult{T}(IOption{T}, Func{ValueTask{IError}})"/>
        public async ValueTask<IResult<T>> ToResult(Func<ValueTask<IError>> selector)
        {
            var option = await optionTask;

            return await option.ToResult(selector);
        }
    }
}
