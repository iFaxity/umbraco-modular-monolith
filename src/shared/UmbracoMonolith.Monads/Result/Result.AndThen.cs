namespace UmbracoMonolith.Monads;

/// <summary>
/// Provides extension methods for monadic bind operations on <see cref="IResult"/>
/// types.
/// </summary>
public static class ResultAndThenExtensions
{
    extension(IResult result)
    {
        /// <summary>
        /// Returns the other <see cref="IResult"/> if successful; otherwise,
        /// returns a failure with the current error.
        /// </summary>
        /// <param name="other">
        /// The <see cref="IResult"/> to return if the current result is
        /// <see cref="ISuccess"/>.
        /// </param>
        /// <returns>
        /// The <paramref name="other"/> <see cref="IResult"/> if the current
        /// result is <see cref="ISuccess"/>; otherwise, a failed result with the
        /// current error.
        /// </returns>
        public IResult AndThen(IResult other) =>
            result switch
            {
                ISuccess => other,
                IFailure failure => failure,
                _ => throw new InvalidOperationException(),
            };

        /// <summary>
        /// Applies a monadic bind functor and flattens the result if successful.
        /// </summary>
        /// <param name="functor">
        /// A function that produces an <see cref="IResult"/> if the current
        /// result is <see cref="ISuccess"/>.
        /// </param>
        /// <returns>
        /// The result of applying the functor if successful; otherwise, a
        /// failed result with the current error.
        /// </returns>
        public IResult AndThen(Func<IResult> functor) =>
            result switch
            {
                ISuccess => functor(),
                IFailure failure => failure,
                _ => throw new InvalidOperationException(),
            };

        /// <summary>
        /// Asynchronously applies a monadic bind functor and flattens the
        /// result if successful.
        /// </summary>
        /// <param name="functor">
        /// An async function that produces a task yielding an
        /// <see cref="IResult"/> if the current result is <see cref="ISuccess"/>.
        /// </param>
        /// <returns>
        /// A task that yields the result of applying the async functor if
        /// successful; otherwise, a failed result with the current error.
        /// </returns>
        public async Task<IResult> AndThen(Func<Task<IResult>> functor)
        {
            if (result is IFailure failure)
                return failure;

            return await functor();
        }

        /// <inheritdoc cref="AndThen(IResult, Func{Task{IResult}})"/>
        public async ValueTask<IResult> AndThen(Func<ValueTask<IResult>> functor)
        {
            if (result is IFailure failure)
                return failure;

            return await functor();
        }

        /// <summary>
        /// Applies a monadic bind functor producing <see cref="IResult{T}"/>
        /// and flattens the result if successful.
        /// </summary>
        /// <typeparam name="T">The type of the success value; must be non-null.</typeparam>
        /// <param name="functor">
        /// A function that produces an <see cref="IResult{T}"/> if the current
        /// result is <see cref="ISuccess"/>.
        /// </param>
        /// <returns>
        /// The <see cref="IResult{T}"/> from applying the functor if
        /// successful; otherwise, a failed result with the current error.
        /// </returns>
        public IResult<T> AndThen<T>(Func<IResult<T>> functor)
            where T : notnull =>
            result switch
            {
                ISuccess => functor(),
                IFailure failure => Result.Failure<T>(failure.Error),
                _ => throw new InvalidOperationException(),
            };

        /// <summary>
        /// Asynchronously applies a monadic bind functor producing
        /// <see cref="IResult{T}"/> and flattens the result if successful.
        /// </summary>
        /// <typeparam name="T">The type of the success value; must be non-null.</typeparam>
        /// <param name="functor">
        /// An async function that produces a task yielding an
        /// <see cref="IResult{T}"/> if the current result is
        /// <see cref="ISuccess"/>.
        /// </param>
        /// <returns>
        /// A task that yields the <see cref="IResult{T}"/> from applying the
        /// async functor if successful; otherwise, a failed result with the
        /// current error.
        /// </returns>
        public async Task<IResult<T>> AndThen<T>(Func<Task<IResult<T>>> functor)
            where T : notnull
        {
            if (result is IFailure failure)
                return Result.Failure<T>(failure.Error);

            return await functor();
        }

        /// <inheritdoc cref="AndThen{T}(IResult, Func{Task{IResult{T}}})"/>
        public async ValueTask<IResult<T>> AndThen<T>(Func<ValueTask<IResult<T>>> functor)
            where T : notnull
        {
            if (result is IFailure failure)
                return Result.Failure<T>(failure.Error);

            return await functor();
        }
    }

    extension(Task<IResult> resultTask)
    {
        /// <summary>
        /// Asynchronously returns the other <see cref="IResult"/> if successful;
        /// otherwise, returns a failure with the current error.
        /// </summary>
        /// <param name="other">
        /// The <see cref="IResult"/> to return if the current result is
        /// <see cref="ISuccess"/>.
        /// </param>
        /// <returns>
        /// A task that yields the <paramref name="other"/> <see cref="IResult"/>
        /// if the current result is <see cref="ISuccess"/>; otherwise, a failed
        /// result with the current error.
        /// </returns>
        public async Task<IResult> AndThen(IResult other)
        {
            var result = await resultTask;

            return result.AndThen(other);
        }

        /// <summary>
        /// Asynchronously applies a monadic bind functor and flattens the
        /// result if successful.
        /// </summary>
        /// <param name="functor">
        /// A function that produces an <see cref="IResult"/> if the current
        /// result is <see cref="ISuccess"/>.
        /// </param>
        /// <returns>
        /// A task that yields the result of applying the functor if
        /// successful; otherwise, a failed result with the current error.
        /// </returns>
        public async Task<IResult> AndThen(Func<IResult> functor)
        {
            var result = await resultTask;

            return result.AndThen(functor);
        }

        /// <summary>
        /// Asynchronously applies an async monadic bind functor and flattens
        /// the result if successful.
        /// </summary>
        /// <param name="functor">
        /// An async function that produces a task yielding an
        /// <see cref="IResult"/> if the current result is <see cref="ISuccess"/>.
        /// </param>
        /// <returns>
        /// A task that yields the result of applying the async functor if
        /// successful; otherwise, a failed result with the current error.
        /// </returns>
        public async Task<IResult> AndThen(Func<Task<IResult>> functor)
        {
            var result = await resultTask;

            return await result.AndThen(functor);
        }

        /// <summary>
        /// Asynchronously applies a monadic bind functor producing
        /// <see cref="IResult{T}"/> and flattens the result if successful.
        /// </summary>
        /// <typeparam name="T">The type of the success value; must be non-null.</typeparam>
        /// <param name="functor">
        /// A function that produces an <see cref="IResult{T}"/> if the current
        /// result is <see cref="ISuccess"/>.
        /// </param>
        /// <returns>
        /// A task that yields the <see cref="IResult{T}"/> from applying the
        /// functor if successful; otherwise, a failed result with the current
        /// error.
        /// </returns>
        public async Task<IResult<T>> AndThen<T>(Func<IResult<T>> functor)
            where T : notnull
        {
            var result = await resultTask;

            return result.AndThen(functor);
        }

        /// <summary>
        /// Asynchronously applies an async monadic bind functor producing
        /// <see cref="IResult{T}"/> and flattens the result if successful.
        /// </summary>
        /// <typeparam name="T">The type of the success value; must be non-null.</typeparam>
        /// <param name="functor">
        /// An async function that produces a task yielding an
        /// <see cref="IResult{T}"/> if the current result is
        /// <see cref="ISuccess"/>.
        /// </param>
        /// <returns>
        /// A task that yields the <see cref="IResult{T}"/> from applying the
        /// async functor if successful; otherwise, a failed result with the
        /// current error.
        /// </returns>
        public async Task<IResult<T>> AndThen<T>(Func<Task<IResult<T>>> functor)
            where T : notnull
        {
            var result = await resultTask;

            return await result.AndThen(functor);
        }

        /// <inheritdoc cref="AndThen(IResult, Func{ValueTask{IResult}})"/>
        public async ValueTask<IResult> AndThen(Func<ValueTask<IResult>> functor)
        {
            var result = await resultTask;

            return await result.AndThen(functor);
        }

        /// <inheritdoc cref="AndThen{T}(IResult, Func{ValueTask{IResult{T}}})"/>
        public async ValueTask<IResult<T>> AndThen<T>(Func<ValueTask<IResult<T>>> functor)
            where T : notnull
        {
            var result = await resultTask;

            return await result.AndThen(functor);
        }
    }

    extension(ValueTask<IResult> resultTask)
    {
        /// <inheritdoc cref="AndThen(IResult, IResult)"/>
        public async ValueTask<IResult> AndThen(IResult other)
        {
            var result = await resultTask;

            return result.AndThen(other);
        }

        /// <inheritdoc cref="AndThen(IResult, Func{IResult})"/>
        public async ValueTask<IResult> AndThen(Func<IResult> functor)
        {
            var result = await resultTask;

            return result.AndThen(functor);
        }

        /// <inheritdoc cref="AndThen(IResult, Func{Task{IResult}})"/>
        public async ValueTask<IResult> AndThen(Func<Task<IResult>> functor)
        {
            var result = await resultTask;

            return await result.AndThen(functor);
        }

        /// <inheritdoc cref="AndThen(IResult, Func{ValueTask{IResult}})"/>
        public async ValueTask<IResult> AndThen(Func<ValueTask<IResult>> functor)
        {
            var result = await resultTask;

            return await result.AndThen(functor);
        }

        /// <inheritdoc cref="AndThen{T}(IResult, Func{IResult{T}})"/>
        public async ValueTask<IResult<T>> AndThen<T>(Func<IResult<T>> functor)
            where T : notnull
        {
            var result = await resultTask;

            return result.AndThen(functor);
        }

        /// <inheritdoc cref="AndThen{T}(IResult, Func{Task{IResult{T}}})"/>
        public async ValueTask<IResult<T>> AndThen<T>(Func<Task<IResult<T>>> functor)
            where T : notnull
        {
            var result = await resultTask;

            return await result.AndThen(functor);
        }

        /// <inheritdoc cref="AndThen{T}(IResult, Func{ValueTask{IResult{T}}})"/>
        public async ValueTask<IResult<T>> AndThen<T>(Func<ValueTask<IResult<T>>> functor)
            where T : notnull
        {
            var result = await resultTask;

            return await result.AndThen(functor);
        }
    }

    extension<T>(IResult<T> result)
        where T : notnull
    {
        /// <summary>
        /// Applies a monadic bind functor to the success value and flattens
        /// the result.
        /// </summary>
        /// <typeparam name="TValue">
        /// The type of the value in the resulting <see cref="IResult{TValue}"/>;
        /// must be non-null.
        /// </typeparam>
        /// <param name="functor">
        /// A function that transforms the success value to an
        /// <see cref="IResult{TValue}"/>.
        /// </param>
        /// <returns>
        /// The <see cref="IResult{TValue}"/> from applying the functor if
        /// successful; otherwise, a failed result with the current error.
        /// </returns>
        public IResult<TValue> AndThen<TValue>(Func<T, IResult<TValue>> functor)
            where TValue : notnull =>
            result switch
            {
                ISuccess<T> success => functor(success.Value),
                IFailure failure => Result.Failure<TValue>(failure.Error),
                _ => throw new InvalidOperationException(),
            };

        /// <summary>
        /// Asynchronously applies a monadic bind functor to the success value
        /// and flattens the result.
        /// </summary>
        /// <typeparam name="TValue">
        /// The type of the value in the resulting <see cref="IResult{TValue}"/>;
        /// must be non-null.
        /// </typeparam>
        /// <param name="functor">
        /// An async function that transforms the success value to a task
        /// producing an <see cref="IResult{TValue}"/>.
        /// </param>
        /// <returns>
        /// A task that yields the <see cref="IResult{TValue}"/> from applying
        /// the async functor if successful; otherwise, a failed result with the
        /// current error.
        /// </returns>
        public async Task<IResult<TValue>> AndThen<TValue>(Func<T, Task<IResult<TValue>>> functor)
            where TValue : notnull
        {
            if (result is IFailure failure)
                return Result.Failure<TValue>(failure.Error);

            if (result is ISuccess<T> success)
                return await functor(success.Value);

            throw new InvalidOperationException();
        }

        /// <summary>
        /// Applies a monadic bind functor to the success value and flattens
        /// the result.
        /// </summary>
        /// <param name="functor">
        /// A function that transforms the success value to an
        /// <see cref="IResult"/>.
        /// </param>
        /// <returns>
        /// The <see cref="IResult"/> from applying the functor if successful;
        /// otherwise, a failed result with the current error.
        /// </returns>
        public IResult AndThen(Func<T, IResult> functor) =>
            result switch
            {
                ISuccess<T> success => functor(success.Value),
                IFailure failure => failure,
                _ => throw new InvalidOperationException(),
            };

        /// <summary>
        /// Asynchronously applies a monadic bind functor to the success value
        /// and flattens the result.
        /// </summary>
        /// <param name="functor">
        /// An async function that transforms the success value to a task
        /// producing an <see cref="IResult"/>.
        /// </param>
        /// <returns>
        /// A task that yields the <see cref="IResult"/> from applying the
        /// async functor if successful; otherwise, a failed result with the
        /// current error.
        /// </returns>
        public async Task<IResult> AndThen(Func<T, Task<IResult>> functor)
        {
            if (result is IFailure failure)
                return failure;

            if (result is ISuccess<T> success)
            {
                return await functor(success.Value);
            }

            throw new InvalidOperationException();
        }

        /// <inheritdoc cref="AndThen{T, TValue}(IResult{T}, Func{T, Task{IResult{TValue}}})"/>
        public async ValueTask<IResult<TValue>> AndThen<TValue>(
            Func<T, ValueTask<IResult<TValue>>> functor
        )
            where TValue : notnull
        {
            if (result is IFailure failure)
                return Result.Failure<TValue>(failure.Error);

            if (result is ISuccess<T> success)
            {
                return await functor(success.Value);
            }

            throw new InvalidOperationException();
        }

        /// <inheritdoc cref="AndThen{T}(IResult{T}, Func{T, Task{IResult}})"/>
        public async ValueTask<IResult> AndThen(Func<T, ValueTask<IResult>> functor)
        {
            if (result is IFailure failure)
                return failure;

            if (result is ISuccess<T> success)
            {
                return await functor(success.Value);
            }

            throw new InvalidOperationException();
        }
    }

    extension<T>(Task<IResult<T>> resultTask)
        where T : notnull
    {
        /// <summary>
        /// Asynchronously applies a monadic bind functor to the success value
        /// and flattens the result.
        /// </summary>
        /// <typeparam name="TValue">
        /// The type of the value in the resulting <see cref="IResult{TValue}"/>;
        /// must be non-null.
        /// </typeparam>
        /// <param name="functor">
        /// A function that transforms the success value to an
        /// <see cref="IResult{TValue}"/>.
        /// </param>
        /// <returns>
        /// A task that yields the <see cref="IResult{TValue}"/> from applying
        /// the functor if successful; otherwise, a failed result with the
        /// current error.
        /// </returns>
        public async Task<IResult<TValue>> AndThen<TValue>(Func<T, IResult<TValue>> functor)
            where TValue : notnull
        {
            var result = await resultTask;

            return result.AndThen(functor);
        }

        /// <summary>
        /// Asynchronously applies an async monadic bind functor to the success
        /// value and flattens the result.
        /// </summary>
        /// <typeparam name="TValue">
        /// The type of the value in the resulting <see cref="IResult{TValue}"/>;
        /// must be non-null.
        /// </typeparam>
        /// <param name="functor">
        /// An async function that transforms the success value to a task
        /// producing an <see cref="IResult{TValue}"/>.
        /// </param>
        /// <returns>
        /// A task that yields the <see cref="IResult{TValue}"/> from applying
        /// the async functor if successful; otherwise, a failed result with the
        /// current error.
        /// </returns>
        public async Task<IResult<TValue>> AndThen<TValue>(Func<T, Task<IResult<TValue>>> functor)
            where TValue : notnull
        {
            var result = await resultTask;

            return await result.AndThen(functor);
        }

        /// <summary>
        /// Asynchronously applies a monadic bind functor to the success value
        /// and flattens the result.
        /// </summary>
        /// <param name="functor">
        /// An async function that transforms the success value to a task
        /// producing an <see cref="IResult"/>.
        /// </param>
        /// <returns>
        /// A task that yields the <see cref="IResult"/> from applying the
        /// async functor if successful; otherwise, a failed result with the
        /// current error.
        /// </returns>
        public async Task<IResult> AndThen(Func<T, Task<IResult>> functor)
        {
            var result = await resultTask;

            return await result.AndThen(functor);
        }

        /// <inheritdoc cref="AndThen{T}(IResult{T}, Func{T, IResult})"/>
        public async Task<IResult> AndThen(Func<T, IResult> functor)
        {
            var result = await resultTask;

            return result.AndThen(functor);
        }

        /// <inheritdoc cref="AndThen{T, TValue}(IResult{T}, Func{T, ValueTask{IResult{TValue}}})"/>
        public async ValueTask<IResult<TValue>> AndThen<TValue>(
            Func<T, ValueTask<IResult<TValue>>> functor
        )
            where TValue : notnull
        {
            var result = await resultTask;

            return await result.AndThen(functor);
        }

        /// <inheritdoc cref="AndThen{T}(IResult{T}, Func{T, ValueTask{IResult}})"/>
        public async ValueTask<IResult> AndThen(Func<T, ValueTask<IResult>> functor)
        {
            var result = await resultTask;

            return await result.AndThen(functor);
        }
    }

    extension<T>(ValueTask<IResult<T>> resultTask)
        where T : notnull
    {
        /// <inheritdoc cref="AndThen{T, TValue}(IResult{T}, Func{T, IResult{TValue}})"/>
        public async ValueTask<IResult<TValue>> AndThen<TValue>(Func<T, IResult<TValue>> functor)
            where TValue : notnull
        {
            var result = await resultTask;

            return result.AndThen(functor);
        }

        /// <inheritdoc cref="AndThen{T, TValue}(IResult{T}, Func{T, Task{IResult{TValue}}})"/>
        public async ValueTask<IResult<TValue>> AndThen<TValue>(
            Func<T, Task<IResult<TValue>>> functor
        )
            where TValue : notnull
        {
            var result = await resultTask;

            return await result.AndThen(functor);
        }

        /// <inheritdoc cref="AndThen{T, TValue}(IResult{T}, Func{T, ValueTask{IResult{TValue}}})"/>
        public async ValueTask<IResult<TValue>> AndThen<TValue>(
            Func<T, ValueTask<IResult<TValue>>> functor
        )
            where TValue : notnull
        {
            var result = await resultTask;

            return await result.AndThen(functor);
        }

        /// <inheritdoc cref="AndThen{T}(IResult{T}, Func{T, IResult})"/>
        public async ValueTask<IResult> AndThen(Func<T, IResult> functor)
        {
            var result = await resultTask;

            return result.AndThen(functor);
        }

        /// <inheritdoc cref="AndThen{T}(IResult{T}, Func{T, Task{IResult}})"/>
        public async ValueTask<IResult> AndThen(Func<T, Task<IResult>> functor)
        {
            var result = await resultTask;

            return await result.AndThen(functor);
        }

        /// <inheritdoc cref="AndThen{T}(IResult{T}, Func{T, ValueTask{IResult}})"/>
        public async ValueTask<IResult> AndThen(Func<T, ValueTask<IResult>> functor)
        {
            var result = await resultTask;

            return await result.AndThen(functor);
        }
    }
}
