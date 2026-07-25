namespace UmbracoMonolith.Monads;

/// <summary>
/// Provides extension methods for recovering from failed <see cref="IResult{T}"/>
/// with success values.
/// </summary>
public static class ResultRecoverWithExtensions
{
    extension<T>(IResult<T> result)
        where T : notnull
    {
        /// <summary>
        /// Returns a successful result with the new value if failed; otherwise,
        /// returns the current result unchanged.
        /// </summary>
        /// <param name="mapValue">
        /// The value to wrap in a successful result if the current result is
        /// <see cref="IFailure"/>.
        /// </param>
        /// <returns>
        /// A successful <see cref="IResult{T}"/> with the new value if failed;
        /// otherwise, the current result.
        /// </returns>
        public IResult<T> RecoverWith(T mapValue) =>
            result switch
            {
                ISuccess<T> => result,
                IFailure => Result.Success(mapValue),
                _ => throw new InvalidOperationException(),
            };

        /// <summary>
        /// Returns a successful result with the value from the function if
        /// failed; otherwise, returns the current result unchanged.
        /// </summary>
        /// <param name="mapValue">
        /// A parameterless function that produces a value if the current result
        /// is <see cref="IFailure"/>.
        /// </param>
        /// <returns>
        /// A successful <see cref="IResult{T}"/> with the mapped value if
        /// failed; otherwise, the current result.
        /// </returns>
        public IResult<T> RecoverWith(Func<T> mapValue) =>
            result switch
            {
                ISuccess<T> => result,
                IFailure => Result.Success(mapValue()),
                _ => throw new InvalidOperationException(),
            };

        /// <summary>
        /// Returns a successful result with the value from the function applied
        /// to the error if failed; otherwise, returns the current result
        /// unchanged.
        /// </summary>
        /// <param name="mapValue">
        /// A function that receives the <see cref="IError"/> and produces a
        /// value if the current result is <see cref="IFailure"/>.
        /// </param>
        /// <returns>
        /// A successful <see cref="IResult{T}"/> with the mapped value if
        /// failed; otherwise, the current result.
        /// </returns>
        public IResult<T> RecoverWith(Func<IError, T> mapValue) =>
            result switch
            {
                ISuccess<T> => result,
                IFailure failure => Result.Success(mapValue(failure.Error)),
                _ => throw new InvalidOperationException(),
            };

        /// <summary>
        /// Asynchronously returns a successful result with the value from the
        /// async function if failed; otherwise, returns the current result
        /// unchanged.
        /// </summary>
        /// <param name="mapValue">
        /// An async function that produces a task yielding a value if the
        /// current result is <see cref="IFailure"/>.
        /// </param>
        /// <returns>
        /// A task that yields a successful <see cref="IResult{T}"/> with the
        /// mapped value if failed; otherwise, the current result.
        /// </returns>
        public async Task<IResult<T>> RecoverWith(Func<Task<T>> mapValue)
        {
            if (result is not IFailure)
                return result;

            var value = await mapValue();

            return Result.Success(value);
        }

        /// <summary>
        /// Asynchronously returns a successful result with the value from the
        /// async function applied to the error if failed; otherwise, returns
        /// the current result unchanged.
        /// </summary>
        /// <param name="mapValue">
        /// An async function that receives the <see cref="IError"/> and produces
        /// a task yielding a value if the current result is <see cref="IFailure"/>.
        /// </param>
        /// <returns>
        /// A task that yields a successful <see cref="IResult{T}"/> with the
        /// mapped value if failed; otherwise, the current result.
        /// </returns>
        public async Task<IResult<T>> RecoverWith(Func<IError, Task<T>> mapValue)
        {
            if (result is not IFailure failure)
                return result;

            var value = await mapValue(failure.Error);

            return Result.Success(value);
        }

        /// <inheritdoc cref="RecoverWith{T}(IResult{T}, Func{Task{T}})"/>
        public async ValueTask<IResult<T>> RecoverWith(Func<ValueTask<T>> mapValue)
        {
            if (result is not IFailure)
                return result;

            var value = await mapValue();

            return Result.Success(value);
        }

        /// <inheritdoc cref="RecoverWith{T}(IResult{T}, Func{IError, Task{T}})"/>
        public async ValueTask<IResult<T>> RecoverWith(Func<IError, ValueTask<T>> mapValue)
        {
            if (result is not IFailure failure)
                return result;

            var value = await mapValue(failure.Error);

            return Result.Success(value);
        }
    }

    extension<T>(Task<IResult<T>> resultTask)
        where T : notnull
    {
        /// <summary>
        /// Asynchronously returns a successful result with the new value if
        /// failed; otherwise, returns the current result unchanged.
        /// </summary>
        /// <param name="mapValue">
        /// The value to wrap in a successful result if the current result is
        /// <see cref="IFailure"/>.
        /// </param>
        /// <returns>
        /// A task that yields a successful <see cref="IResult{T}"/> with the
        /// new value if failed; otherwise, the current result.
        /// </returns>
        public async Task<IResult<T>> RecoverWith(T mapValue)
        {
            var result = await resultTask;

            return result.RecoverWith(mapValue);
        }

        /// <summary>
        /// Asynchronously returns a successful result with the value from the
        /// function if failed; otherwise, returns the current result unchanged.
        /// </summary>
        /// <param name="mapValue">
        /// A parameterless function that produces a value if the current result
        /// is <see cref="IFailure"/>.
        /// </param>
        /// <returns>
        /// A task that yields a successful <see cref="IResult{T}"/> with the
        /// mapped value if failed; otherwise, the current result.
        /// </returns>
        public async Task<IResult<T>> RecoverWith(Func<T> mapValue)
        {
            var result = await resultTask;

            return result.RecoverWith(mapValue);
        }

        /// <summary>
        /// Asynchronously returns a successful result with the value from the
        /// function applied to the error if failed; otherwise, returns the
        /// current result unchanged.
        /// </summary>
        /// <param name="mapValue">
        /// A function that receives the <see cref="IError"/> and produces a
        /// value if the current result is <see cref="IFailure"/>.
        /// </param>
        /// <returns>
        /// A task that yields a successful <see cref="IResult{T}"/> with the
        /// mapped value if failed; otherwise, the current result.
        /// </returns>
        public async Task<IResult<T>> RecoverWith(Func<IError, T> mapValue)
        {
            var result = await resultTask;

            return result.RecoverWith(mapValue);
        }

        /// <summary>
        /// Asynchronously returns a successful result with the value from the
        /// async function if failed; otherwise, returns the current result
        /// unchanged.
        /// </summary>
        /// <param name="mapValue">
        /// An async function that produces a task yielding a value if the
        /// current result is <see cref="IFailure"/>.
        /// </param>
        /// <returns>
        /// A task that yields a successful <see cref="IResult{T}"/> with the
        /// mapped value if failed; otherwise, the current result.
        /// </returns>
        public async Task<IResult<T>> RecoverWith(Func<Task<T>> mapValue)
        {
            var result = await resultTask;

            return await result.RecoverWith(mapValue);
        }

        /// <summary>
        /// Asynchronously returns a successful result with the value from the
        /// async function applied to the error if failed; otherwise, returns
        /// the current result unchanged.
        /// </summary>
        /// <param name="mapValue">
        /// An async function that receives the <see cref="IError"/> and produces
        /// a task yielding a value if the current result is <see cref="IFailure"/>.
        /// </param>
        /// <returns>
        /// A task that yields a successful <see cref="IResult{T}"/> with the
        /// mapped value if failed; otherwise, the current result.
        /// </returns>
        public async Task<IResult<T>> RecoverWith(Func<IError, Task<T>> mapValue)
        {
            var result = await resultTask;

            return await result.RecoverWith(mapValue);
        }

        /// <inheritdoc cref="RecoverWith{T}(IResult{T}, Func{ValueTask{T}})"/>
        public async ValueTask<IResult<T>> RecoverWith(Func<ValueTask<T>> mapValue)
        {
            var result = await resultTask;

            return await result.RecoverWith(mapValue);
        }

        /// <inheritdoc cref="RecoverWith{T}(IResult{T}, Func{IError, ValueTask{T}})"/>
        public async ValueTask<IResult<T>> RecoverWith(Func<IError, ValueTask<T>> mapValue)
        {
            var result = await resultTask;

            return await result.RecoverWith(mapValue);
        }
    }

    extension<T>(ValueTask<IResult<T>> resultTask)
        where T : notnull
    {
        /// <inheritdoc cref="RecoverWith{T}(IResult{T}, T)"/>
        public async ValueTask<IResult<T>> RecoverWith(T mapValue)
        {
            var result = await resultTask;

            return result.RecoverWith(mapValue);
        }

        /// <inheritdoc cref="RecoverWith{T}(IResult{T}, Func{T})"/>
        public async ValueTask<IResult<T>> RecoverWith(Func<T> mapValue)
        {
            var result = await resultTask;

            return result.RecoverWith(mapValue);
        }

        /// <inheritdoc cref="RecoverWith{T}(IResult{T}, Func{IError, T})"/>
        public async ValueTask<IResult<T>> RecoverWith(Func<IError, T> mapValue)
        {
            var result = await resultTask;

            return result.RecoverWith(mapValue);
        }

        /// <inheritdoc cref="RecoverWith{T}(IResult{T}, Func{Task{T}})"/>
        public async ValueTask<IResult<T>> RecoverWith(Func<Task<T>> mapValue)
        {
            var result = await resultTask;

            return await result.RecoverWith(mapValue);
        }

        /// <inheritdoc cref="RecoverWith{T}(IResult{T}, Func{IError, Task{T}})"/>
        public async ValueTask<IResult<T>> RecoverWith(Func<IError, Task<T>> mapValue)
        {
            var result = await resultTask;

            return await result.RecoverWith(mapValue);
        }

        /// <inheritdoc cref="RecoverWith{T}(IResult{T}, Func{ValueTask{T}})"/>
        public async ValueTask<IResult<T>> RecoverWith(Func<ValueTask<T>> mapValue)
        {
            var result = await resultTask;

            return await result.RecoverWith(mapValue);
        }

        /// <inheritdoc cref="RecoverWith{T}(IResult{T}, Func{IError, ValueTask{T}})"/>
        public async ValueTask<IResult<T>> RecoverWith(Func<IError, ValueTask<T>> mapValue)
        {
            var result = await resultTask;

            return await result.RecoverWith(mapValue);
        }
    }
}
