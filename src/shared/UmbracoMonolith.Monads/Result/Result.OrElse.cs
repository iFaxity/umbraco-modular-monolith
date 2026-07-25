namespace UmbracoMonolith.Monads;

/// <summary>
/// Provides extension methods for fallback operations on failed <see cref="IResult"/>
/// types.
/// </summary>
public static class ResultOrElseExtensions
{
    extension(IResult result)
    {
        /// <summary>
        /// Returns the current result if successful; otherwise calls the
        /// functor and returns its result.
        /// </summary>
        /// <param name="functor">A function that produces a fallback <see cref="IResult"/> on failure.</param>
        /// <returns>
        /// The current <see cref="IResult"/> if successful; otherwise the
        /// result returned by <paramref name="functor"/>.
        /// </returns>
        public IResult OrElse(Func<IResult> functor) =>
            result switch
            {
                IFailure => functor(),
                ISuccess => result,
                _ => throw new InvalidOperationException(),
            };

        /// <summary>
        /// Returns the current result if successful; otherwise calls the
        /// functor with the error and returns its result.
        /// </summary>
        /// <param name="functor">A function that receives the <see cref="IError"/> and produces a fallback <see cref="IResult"/>.</param>
        /// <returns>
        /// The current <see cref="IResult"/> if successful; otherwise the
        /// result returned by <paramref name="functor"/>.
        /// </returns>
        public IResult OrElse(Func<IError, IResult> functor) =>
            result switch
            {
                IFailure failure => functor(failure.Error),
                ISuccess => result,
                _ => throw new InvalidOperationException(),
            };

        /// <summary>
        /// Returns the current result if successful; otherwise calls the async
        /// functor and returns its result.
        /// </summary>
        /// <param name="functor">An async function that produces a fallback <see cref="IResult"/> on failure.</param>
        /// <returns>
        /// A task that yields the current <see cref="IResult"/> if successful;
        /// otherwise the result returned by <paramref name="functor"/>.
        /// </returns>
        public Task<IResult> OrElse(Func<Task<IResult>> functor) =>
            result switch
            {
                IFailure => functor(),
                ISuccess => Task.FromResult(result),
                _ => throw new InvalidOperationException(),
            };

        /// <summary>
        /// Returns the current result if successful; otherwise calls the async
        /// functor with the error and returns its result.
        /// </summary>
        /// <param name="functor">An async function that receives the <see cref="IError"/> and produces a fallback <see cref="IResult"/>.</param>
        /// <returns>
        /// A task that yields the current <see cref="IResult"/> if successful;
        /// otherwise the result returned by <paramref name="functor"/>.
        /// </returns>
        public Task<IResult> OrElse(Func<IError, Task<IResult>> functor) =>
            result switch
            {
                IFailure failure => functor(failure.Error),
                ISuccess => Task.FromResult(result),
                _ => throw new InvalidOperationException(),
            };

        /// <inheritdoc cref="OrElse(IResult, Func{Task{IResult}})"/>
        public ValueTask<IResult> OrElse(Func<ValueTask<IResult>> functor) =>
            result switch
            {
                IFailure => functor(),
                ISuccess => ValueTask.FromResult(result),
                _ => throw new InvalidOperationException(),
            };

        /// <inheritdoc cref="OrElse(IResult, Func{IError, Task{IResult}})"/>
        public ValueTask<IResult> OrElse(Func<IError, ValueTask<IResult>> functor) =>
            result switch
            {
                IFailure failure => functor(failure.Error),
                ISuccess => ValueTask.FromResult(result),
                _ => throw new InvalidOperationException(),
            };
    }

    extension<T>(IResult<T> result)
        where T : notnull
    {
        /// <summary>
        /// Returns the current result if successful; otherwise calls the
        /// functor and returns its result.
        /// </summary>
        /// <param name="functor">A function that produces a fallback <see cref="IResult{T}"/> on failure.</param>
        /// <returns>
        /// The current <see cref="IResult{T}"/> if successful; otherwise the
        /// result returned by <paramref name="functor"/>.
        /// </returns>
        public IResult<T> OrElse(Func<IResult<T>> functor) =>
            result switch
            {
                IFailure => functor(),
                ISuccess<T> => result,
                _ => throw new InvalidOperationException(),
            };

        /// <summary>
        /// Returns the current result if successful; otherwise calls the
        /// functor with the error and returns its result.
        /// </summary>
        /// <param name="functor">A function that receives the <see cref="IError"/> and produces a fallback <see cref="IResult{T}"/>.</param>
        /// <returns>
        /// The current <see cref="IResult{T}"/> if successful; otherwise the
        /// result returned by <paramref name="functor"/>.
        /// </returns>
        public IResult<T> OrElse(Func<IError, IResult<T>> functor) =>
            result switch
            {
                IFailure failure => functor(failure.Error),
                ISuccess<T> => result,
                _ => throw new InvalidOperationException(),
            };

        /// <summary>
        /// Returns the current result if successful; otherwise calls the async
        /// functor and returns its result.
        /// </summary>
        /// <param name="functor">An async function that produces a fallback <see cref="IResult{T}"/> on failure.</param>
        /// <returns>
        /// A task that yields the current <see cref="IResult{T}"/> if
        /// successful; otherwise the result returned by
        /// <paramref name="functor"/>.
        /// </returns>
        public Task<IResult<T>> OrElse(Func<Task<IResult<T>>> functor) =>
            result switch
            {
                IFailure => functor(),
                ISuccess<T> => Task.FromResult(result),
                _ => throw new InvalidOperationException(),
            };

        /// <summary>
        /// Returns the current result if successful; otherwise calls the async
        /// functor with the error and returns its result.
        /// </summary>
        /// <param name="functor">An async function that receives the <see cref="IError"/> and produces a fallback <see cref="IResult{T}"/>.</param>
        /// <returns>
        /// A task that yields the current <see cref="IResult{T}"/> if
        /// successful; otherwise the result returned by
        /// <paramref name="functor"/>.
        /// </returns>
        public Task<IResult<T>> OrElse(Func<IError, Task<IResult<T>>> functor) =>
            result switch
            {
                IFailure failure => functor(failure.Error),
                ISuccess<T> => Task.FromResult(result),
                _ => throw new InvalidOperationException(),
            };

        /// <inheritdoc cref="OrElse{T}(IResult{T}, Func{Task{IResult{T}}})"/>
        public ValueTask<IResult<T>> OrElse(Func<ValueTask<IResult<T>>> functor) =>
            result switch
            {
                IFailure => functor(),
                ISuccess<T> => ValueTask.FromResult(result),
                _ => throw new InvalidOperationException(),
            };

        /// <inheritdoc cref="OrElse{T}(IResult{T}, Func{IError, Task{IResult{T}}})"/>
        public ValueTask<IResult<T>> OrElse(Func<IError, ValueTask<IResult<T>>> functor) =>
            result switch
            {
                IFailure failure => functor(failure.Error),
                ISuccess<T> => ValueTask.FromResult(result),
                _ => throw new InvalidOperationException(),
            };
    }

    extension(Task<IResult> resultTask)
    {
        /// <summary>
        /// Asynchronously returns the current result if successful; otherwise
        /// calls the functor and returns its result.
        /// </summary>
        /// <param name="functor">A function that produces a fallback <see cref="IResult"/> on failure.</param>
        /// <returns>
        /// A task that yields the current <see cref="IResult"/> if successful;
        /// otherwise the result returned by <paramref name="functor"/>.
        /// </returns>
        public async Task<IResult> OrElse(Func<IResult> functor)
        {
            var result = await resultTask;

            return result.OrElse(functor);
        }

        /// <summary>
        /// Asynchronously returns the current result if successful; otherwise
        /// calls the functor with the error and returns its result.
        /// </summary>
        /// <param name="functor">A function that receives the <see cref="IError"/> and produces a fallback <see cref="IResult"/>.</param>
        /// <returns>
        /// A task that yields the current <see cref="IResult"/> if successful;
        /// otherwise the result returned by <paramref name="functor"/>.
        /// </returns>
        public async Task<IResult> OrElse(Func<IError, IResult> functor)
        {
            var result = await resultTask;

            return result.OrElse(functor);
        }

        /// <summary>
        /// Asynchronously returns the current result if successful; otherwise
        /// calls the async functor and returns its result.
        /// </summary>
        /// <param name="functor">An async function that produces a fallback <see cref="IResult"/> on failure.</param>
        /// <returns>
        /// A task that yields the current <see cref="IResult"/> if successful;
        /// otherwise the result returned by <paramref name="functor"/>.
        /// </returns>
        public async Task<IResult> OrElse(Func<Task<IResult>> functor)
        {
            var result = await resultTask;

            return await result.OrElse(functor);
        }

        /// <summary>
        /// Asynchronously returns the current result if successful; otherwise
        /// calls the async functor with the error and returns its result.
        /// </summary>
        /// <param name="functor">An async function that receives the <see cref="IError"/> and produces a fallback <see cref="IResult"/>.</param>
        /// <returns>
        /// A task that yields the current <see cref="IResult"/> if successful;
        /// otherwise the result returned by <paramref name="functor"/>.
        /// </returns>
        public async Task<IResult> OrElse(Func<IError, Task<IResult>> functor)
        {
            var result = await resultTask;

            return await result.OrElse(functor);
        }

        /// <inheritdoc cref="OrElse(IResult, Func{ValueTask{IResult}})"/>
        public async ValueTask<IResult> OrElse(Func<ValueTask<IResult>> functor)
        {
            var result = await resultTask;

            return await result.OrElse(functor);
        }

        /// <inheritdoc cref="OrElse(IResult, Func{IError, ValueTask{IResult}})"/>
        public async ValueTask<IResult> OrElse(Func<IError, ValueTask<IResult>> functor)
        {
            var result = await resultTask;

            return await result.OrElse(functor);
        }
    }

    extension<T>(Task<IResult<T>> resultTask)
        where T : notnull
    {
        /// <summary>
        /// Asynchronously returns the current result if successful; otherwise
        /// calls the functor and returns its result.
        /// </summary>
        /// <param name="functor">A function that produces a fallback <see cref="IResult{T}"/> on failure.</param>
        /// <returns>
        /// A task that yields the current <see cref="IResult{T}"/> if
        /// successful; otherwise the result returned by
        /// <paramref name="functor"/>.
        /// </returns>
        public async Task<IResult<T>> OrElse(Func<IResult<T>> functor)
        {
            var result = await resultTask;

            return result.OrElse(functor);
        }

        /// <summary>
        /// Asynchronously returns the current result if successful; otherwise
        /// calls the functor with the error and returns its result.
        /// </summary>
        /// <param name="functor">A function that receives the <see cref="IError"/> and produces a fallback <see cref="IResult{T}"/>.</param>
        /// <returns>
        /// A task that yields the current <see cref="IResult{T}"/> if
        /// successful; otherwise the result returned by
        /// <paramref name="functor"/>.
        /// </returns>
        public async Task<IResult<T>> OrElse(Func<IError, IResult<T>> functor)
        {
            var result = await resultTask;

            return result.OrElse(functor);
        }

        /// <summary>
        /// Asynchronously returns the current result if successful; otherwise
        /// calls the async functor and returns its result.
        /// </summary>
        /// <param name="functor">An async function that produces a fallback <see cref="IResult{T}"/> on failure.</param>
        /// <returns>
        /// A task that yields the current <see cref="IResult{T}"/> if
        /// successful; otherwise the result returned by
        /// <paramref name="functor"/>.
        /// </returns>
        public async Task<IResult<T>> OrElse(Func<Task<IResult<T>>> functor)
        {
            var result = await resultTask;

            return await result.OrElse(functor);
        }

        /// <summary>
        /// Asynchronously returns the current result if successful; otherwise
        /// calls the async functor with the error and returns its result.
        /// </summary>
        /// <param name="functor">An async function that receives the <see cref="IError"/> and produces a fallback <see cref="IResult{T}"/>.</param>
        /// <returns>
        /// A task that yields the current <see cref="IResult{T}"/> if
        /// successful; otherwise the result returned by
        /// <paramref name="functor"/>.
        /// </returns>
        public async Task<IResult<T>> OrElse(Func<IError, Task<IResult<T>>> functor)
        {
            var result = await resultTask;

            return await result.OrElse(functor);
        }

        /// <inheritdoc cref="OrElse{T}(IResult{T}, Func{ValueTask{IResult{T}}})"/>
        public async ValueTask<IResult<T>> OrElse(Func<ValueTask<IResult<T>>> functor)
        {
            var result = await resultTask;

            return await result.OrElse(functor);
        }

        /// <inheritdoc cref="OrElse{T}(IResult{T}, Func{IError, ValueTask{IResult{T}}})"/>
        public async ValueTask<IResult<T>> OrElse(Func<IError, ValueTask<IResult<T>>> functor)
        {
            var result = await resultTask;

            return await result.OrElse(functor);
        }
    }

    extension(ValueTask<IResult> resultTask)
    {
        /// <inheritdoc cref="OrElse(IResult, Func{IResult})"/>
        public async ValueTask<IResult> OrElse(Func<IResult> functor)
        {
            var result = await resultTask;

            return result.OrElse(functor);
        }

        /// <inheritdoc cref="OrElse(IResult, Func{IError, IResult})"/>
        public async ValueTask<IResult> OrElse(Func<IError, IResult> functor)
        {
            var result = await resultTask;

            return result.OrElse(functor);
        }

        /// <inheritdoc cref="OrElse(IResult, Func{Task{IResult}})"/>
        public async ValueTask<IResult> OrElse(Func<Task<IResult>> functor)
        {
            var result = await resultTask;

            return await result.OrElse(functor);
        }

        /// <inheritdoc cref="OrElse(IResult, Func{ValueTask{IResult}})"/>
        public async ValueTask<IResult> OrElse(Func<ValueTask<IResult>> functor)
        {
            var result = await resultTask;

            return await result.OrElse(functor);
        }

        /// <inheritdoc cref="OrElse(IResult, Func{IError, Task{IResult}})"/>
        public async ValueTask<IResult> OrElse(Func<IError, Task<IResult>> functor)
        {
            var result = await resultTask;

            return await result.OrElse(functor);
        }

        /// <inheritdoc cref="OrElse(IResult, Func{IError, ValueTask{IResult}})"/>
        public async ValueTask<IResult> OrElse(Func<IError, ValueTask<IResult>> functor)
        {
            var result = await resultTask;

            return await result.OrElse(functor);
        }
    }

    extension<T>(ValueTask<IResult<T>> resultTask)
        where T : notnull
    {
        /// <inheritdoc cref="OrElse{T}(IResult{T}, Func{IResult{T}})"/>
        public async ValueTask<IResult<T>> OrElse(Func<IResult<T>> functor)
        {
            var result = await resultTask;

            return result.OrElse(functor);
        }

        /// <inheritdoc cref="OrElse{T}(IResult{T}, Func{IError, IResult{T}})"/>
        public async ValueTask<IResult<T>> OrElse(Func<IError, IResult<T>> functor)
        {
            var result = await resultTask;

            return result.OrElse(functor);
        }

        /// <inheritdoc cref="OrElse{T}(IResult{T}, Func{Task{IResult{T}}})"/>
        public async ValueTask<IResult<T>> OrElse(Func<Task<IResult<T>>> functor)
        {
            var result = await resultTask;

            return await result.OrElse(functor);
        }

        /// <inheritdoc cref="OrElse{T}(IResult{T}, Func{ValueTask{IResult{T}}})"/>
        public async ValueTask<IResult<T>> OrElse(Func<ValueTask<IResult<T>>> functor)
        {
            var result = await resultTask;

            return await result.OrElse(functor);
        }

        /// <inheritdoc cref="OrElse{T}(IResult{T}, Func{IError, Task{IResult{T}}})"/>
        public async ValueTask<IResult<T>> OrElse(Func<IError, Task<IResult<T>>> functor)
        {
            var result = await resultTask;

            return await result.OrElse(functor);
        }

        /// <inheritdoc cref="OrElse{T}(IResult{T}, Func{IError, ValueTask{IResult{T}}})"/>
        public async ValueTask<IResult<T>> OrElse(Func<IError, ValueTask<IResult<T>>> functor)
        {
            var result = await resultTask;

            return await result.OrElse(functor);
        }
    }
}
