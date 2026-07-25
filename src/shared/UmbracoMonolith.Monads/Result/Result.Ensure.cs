namespace UmbracoMonolith.Monads;

/// <summary>
/// Provides extension methods for validating <see cref="IResult{T}"/> values
/// against predicates.
/// </summary>
public static class ResultEnsureExtensions
{
    extension<T>(IResult<T> result)
        where T : notnull
    {
        /// <summary>
        /// Returns the current result if the value satisfies the predicate;
        /// otherwise, returns a failure with the error.
        /// </summary>
        /// <param name="predicate">
        /// A function that returns <c>true</c> to keep the result; otherwise,
        /// <c>false</c>.
        /// </param>
        /// <param name="error">
        /// The <see cref="IError"/> to return if the predicate returns
        /// <c>false</c>.
        /// </param>
        /// <returns>
        /// The current result if the value satisfies the predicate; otherwise,
        /// a failed result with the error.
        /// </returns>
        public IResult<T> Ensure(Func<T, bool> predicate, IError error)
        {
            if (result is not ISuccess<T> success)
                return result;

            return predicate(success.Value) ? result : Result.Failure<T>(error);
        }

        /// <summary>
        /// Asynchronously returns the current result if the value satisfies the
        /// async predicate; otherwise, returns a failure with the error.
        /// </summary>
        /// <param name="predicate">
        /// An async function that returns <c>true</c> to keep the result;
        /// otherwise, <c>false</c>.
        /// </param>
        /// <param name="error">
        /// The <see cref="IError"/> to return if the predicate returns
        /// <c>false</c>.
        /// </param>
        /// <returns>
        /// A task that yields the current result if the value satisfies the
        /// predicate; otherwise, a failed result with the error.
        /// </returns>
        public async Task<IResult<T>> Ensure(Func<T, Task<bool>> predicate, IError error)
        {
            if (result is not ISuccess<T> success)
                return result;

            var match = await predicate(success.Value);

            return match ? result : Result.Failure<T>(error);
        }

        /// <summary>
        /// Returns the current result if the value satisfies the predicate;
        /// otherwise, returns a failure with the error from the selector.
        /// </summary>
        /// <param name="predicate">
        /// A function that returns <c>true</c> to keep the result; otherwise,
        /// <c>false</c>.
        /// </param>
        /// <param name="mapError">
        /// A function that produces an <see cref="IError"/> from the value if
        /// the predicate returns <c>false</c>.
        /// </param>
        /// <returns>
        /// The current result if the value satisfies the predicate; otherwise,
        /// a failed result with the error from the selector.
        /// </returns>
        public IResult<T> Ensure(Func<T, bool> predicate, Func<T, IError> mapError)
        {
            if (result is not ISuccess<T> success)
                return result;

            return predicate(success.Value) ? result : Result.Failure<T>(mapError(success.Value));
        }

        /// <summary>
        /// Asynchronously returns the current result if the value satisfies the
        /// async predicate; otherwise, returns a failure with the error from
        /// the selector.
        /// </summary>
        /// <param name="predicate">
        /// An async function that returns <c>true</c> to keep the result;
        /// otherwise, <c>false</c>.
        /// </param>
        /// <param name="mapError">
        /// A function that produces an <see cref="IError"/> from the value if
        /// the predicate returns <c>false</c>.
        /// </param>
        /// <returns>
        /// A task that yields the current result if the value satisfies the
        /// predicate; otherwise, a failed result with the error from the
        /// selector.
        /// </returns>
        public async Task<IResult<T>> Ensure(
            Func<T, Task<bool>> predicate,
            Func<T, IError> mapError
        )
        {
            if (result is not ISuccess<T> success)
                return result;

            var match = await predicate(success.Value);

            if (match)
                return result;

            var error = mapError(success.Value);

            return Result.Failure<T>(error);
        }

        /// <summary>
        /// Asynchronously returns the current result if the value satisfies the
        /// predicate; otherwise, returns a failure with the error from the
        /// async selector.
        /// </summary>
        /// <param name="predicate">
        /// A function that returns <c>true</c> to keep the result; otherwise,
        /// <c>false</c>.
        /// </param>
        /// <param name="mapError">
        /// An async function that produces an <see cref="IError"/> from the
        /// value if the predicate returns <c>false</c>.
        /// </param>
        /// <returns>
        /// A task that yields the current result if the value satisfies the
        /// predicate; otherwise, a failed result with the error from the async
        /// selector.
        /// </returns>
        public async Task<IResult<T>> Ensure(
            Func<T, bool> predicate,
            Func<T, Task<IError>> mapError
        )
        {
            if (result is not ISuccess<T> success)
                return result;

            if (predicate(success.Value))
                return result;

            var error = await mapError(success.Value);

            return Result.Failure<T>(error);
        }

        /// <summary>
        /// Asynchronously returns the current result if the value satisfies the
        /// async predicate; otherwise, returns a failure with the error from
        /// the async selector.
        /// </summary>
        /// <param name="predicate">
        /// An async function that returns <c>true</c> to keep the result;
        /// otherwise, <c>false</c>.
        /// </param>
        /// <param name="mapError">
        /// An async function that produces an <see cref="IError"/> from the
        /// value if the predicate returns <c>false</c>.
        /// </param>
        /// <returns>
        /// A task that yields the current result if the value satisfies the
        /// predicate; otherwise, a failed result with the error from the async
        /// selector.
        /// </returns>
        public async Task<IResult<T>> Ensure(
            Func<T, Task<bool>> predicate,
            Func<T, Task<IError>> mapError
        )
        {
            if (result is not ISuccess<T> success)
                return result;

            var match = await predicate(success.Value);

            if (match)
                return result;

            var error = await mapError(success.Value);

            return Result.Failure<T>(error);
        }

        /// <inheritdoc cref="Ensure{T}(IResult{T}, Func{T, Task{bool}}, IError)"/>
        public async ValueTask<IResult<T>> Ensure(Func<T, ValueTask<bool>> predicate, IError error)
        {
            if (result is not ISuccess<T> success)
                return result;

            var match = await predicate(success.Value);

            return match ? result : Result.Failure<T>(error);
        }

        /// <inheritdoc cref="Ensure{T}(IResult{T}, Func{T, Task{bool}}, Func{T, IError})"/>
        public async ValueTask<IResult<T>> Ensure(
            Func<T, ValueTask<bool>> predicate,
            Func<T, IError> mapError
        )
        {
            if (result is not ISuccess<T> success)
                return result;

            var match = await predicate(success.Value);

            return match ? result : Result.Failure<T>(mapError(success.Value));
        }

        /// <inheritdoc cref="Ensure{T}(IResult{T}, Func{T, bool}, Func{T, Task{IError}})"/>
        public async ValueTask<IResult<T>> Ensure(
            Func<T, bool> predicate,
            Func<T, ValueTask<IError>> mapError
        )
        {
            if (result is not ISuccess<T> success)
                return result;

            if (predicate(success.Value))
                return result;

            var error = await mapError(success.Value);

            return Result.Failure<T>(error);
        }

        /// <inheritdoc cref="Ensure{T}(IResult{T}, Func{T, Task{bool}}, Func{T, Task{IError}})"/>
        public async ValueTask<IResult<T>> Ensure(
            Func<T, ValueTask<bool>> predicate,
            Func<T, ValueTask<IError>> mapError
        )
        {
            if (result is not ISuccess<T> success)
                return result;

            var match = await predicate(success.Value);

            if (match)
                return result;

            var error = await mapError(success.Value);

            return Result.Failure<T>(error);
        }
    }

    extension<T>(Task<IResult<T>> resultTask)
        where T : notnull
    {
        /// <summary>
        /// Asynchronously returns the current result if the value satisfies the
        /// predicate; otherwise, returns a failure with the error.
        /// </summary>
        /// <param name="predicate">
        /// A function that returns <c>true</c> to keep the result; otherwise,
        /// <c>false</c>.
        /// </param>
        /// <param name="error">
        /// The <see cref="IError"/> to return if the predicate returns
        /// <c>false</c>.
        /// </param>
        /// <returns>
        /// A task that yields the current result if the value satisfies the
        /// predicate; otherwise, a failed result with the error.
        /// </returns>
        public async Task<IResult<T>> Ensure(Func<T, bool> predicate, IError error)
        {
            var result = await resultTask;

            return result.Ensure(predicate, error);
        }

        /// <summary>
        /// Asynchronously returns the current result if the value satisfies the
        /// async predicate; otherwise, returns a failure with the error.
        /// </summary>
        /// <param name="predicate">
        /// An async function that returns <c>true</c> to keep the result;
        /// otherwise, <c>false</c>.
        /// </param>
        /// <param name="error">
        /// The <see cref="IError"/> to return if the predicate returns
        /// <c>false</c>.
        /// </param>
        /// <returns>
        /// A task that yields the current result if the value satisfies the
        /// predicate; otherwise, a failed result with the error.
        /// </returns>
        public async Task<IResult<T>> Ensure(Func<T, Task<bool>> predicate, IError error)
        {
            var result = await resultTask;

            return await result.Ensure(predicate, error);
        }

        /// <summary>
        /// Asynchronously returns the current result if the value satisfies the
        /// predicate; otherwise, returns a failure with the error from the
        /// selector.
        /// </summary>
        /// <param name="predicate">
        /// A function that returns <c>true</c> to keep the result; otherwise,
        /// <c>false</c>.
        /// </param>
        /// <param name="mapError">
        /// A function that produces an <see cref="IError"/> from the value if
        /// the predicate returns <c>false</c>.
        /// </param>
        /// <returns>
        /// A task that yields the current result if the value satisfies the
        /// predicate; otherwise, a failed result with the error from the
        /// selector.
        /// </returns>
        public async Task<IResult<T>> Ensure(Func<T, bool> predicate, Func<T, IError> mapError)
        {
            var result = await resultTask;

            return result.Ensure(predicate, mapError);
        }

        /// <summary>
        /// Asynchronously returns the current result if the value satisfies the
        /// async predicate; otherwise, returns a failure with the error from
        /// the selector.
        /// </summary>
        /// <param name="predicate">
        /// An async function that returns <c>true</c> to keep the result;
        /// otherwise, <c>false</c>.
        /// </param>
        /// <param name="mapError">
        /// A function that produces an <see cref="IError"/> from the value if
        /// the predicate returns <c>false</c>.
        /// </param>
        /// <returns>
        /// A task that yields the current result if the value satisfies the
        /// predicate; otherwise, a failed result with the error from the
        /// selector.
        /// </returns>
        public async Task<IResult<T>> Ensure(
            Func<T, Task<bool>> predicate,
            Func<T, IError> mapError
        )
        {
            var result = await resultTask;

            return await result.Ensure(predicate, mapError);
        }

        /// <summary>
        /// Asynchronously returns the current result if the value satisfies the
        /// predicate; otherwise, returns a failure with the error from the
        /// async selector.
        /// </summary>
        /// <param name="predicate">
        /// A function that returns <c>true</c> to keep the result; otherwise,
        /// <c>false</c>.
        /// </param>
        /// <param name="mapError">
        /// An async function that produces an <see cref="IError"/> from the
        /// value if the predicate returns <c>false</c>.
        /// </param>
        /// <returns>
        /// A task that yields the current result if the value satisfies the
        /// predicate; otherwise, a failed result with the error from the async
        /// selector.
        /// </returns>
        public async Task<IResult<T>> Ensure(
            Func<T, bool> predicate,
            Func<T, Task<IError>> mapError
        )
        {
            var result = await resultTask;

            return await result.Ensure(predicate, mapError);
        }

        /// <summary>
        /// Asynchronously returns the current result if the value satisfies the
        /// async predicate; otherwise, returns a failure with the error from
        /// the async selector.
        /// </summary>
        /// <param name="predicate">
        /// An async function that returns <c>true</c> to keep the result;
        /// otherwise, <c>false</c>.
        /// </param>
        /// <param name="mapError">
        /// An async function that produces an <see cref="IError"/> from the
        /// value if the predicate returns <c>false</c>.
        /// </param>
        /// <returns>
        /// A task that yields the current result if the value satisfies the
        /// predicate; otherwise, a failed result with the error from the async
        /// selector.
        /// </returns>
        public async Task<IResult<T>> Ensure(
            Func<T, Task<bool>> predicate,
            Func<T, Task<IError>> mapError
        )
        {
            var result = await resultTask;

            return await result.Ensure(predicate, mapError);
        }

        /// <inheritdoc cref="Ensure{T}(IResult{T}, Func{T, ValueTask{bool}}, IError)"/>
        public async ValueTask<IResult<T>> Ensure(Func<T, ValueTask<bool>> predicate, IError error)
        {
            var result = await resultTask;

            return await result.Ensure(predicate, error);
        }

        /// <inheritdoc cref="Ensure{T}(IResult{T}, Func{T, ValueTask{bool}}, Func{T, IError})"/>
        public async ValueTask<IResult<T>> Ensure(
            Func<T, ValueTask<bool>> predicate,
            Func<T, IError> mapError
        )
        {
            var result = await resultTask;

            return await result.Ensure(predicate, mapError);
        }

        /// <inheritdoc cref="Ensure{T}(IResult{T}, Func{T, bool}, Func{T, ValueTask{IError}})"/>
        public async ValueTask<IResult<T>> Ensure(
            Func<T, bool> predicate,
            Func<T, ValueTask<IError>> mapError
        )
        {
            var result = await resultTask;

            return await result.Ensure(predicate, mapError);
        }

        /// <inheritdoc cref="Ensure{T}(IResult{T}, Func{T, ValueTask{bool}}, Func{T, ValueTask{IError}})"/>
        public async ValueTask<IResult<T>> Ensure(
            Func<T, ValueTask<bool>> predicate,
            Func<T, ValueTask<IError>> mapError
        )
        {
            var result = await resultTask;

            return await result.Ensure(predicate, mapError);
        }
    }

    extension<T>(ValueTask<IResult<T>> resultTask)
        where T : notnull
    {
        /// <inheritdoc cref="Ensure{T}(IResult{T}, Func{T, bool}, IError)"/>
        public async ValueTask<IResult<T>> Ensure(Func<T, bool> predicate, IError error)
        {
            var result = await resultTask;

            return result.Ensure(predicate, error);
        }

        /// <inheritdoc cref="Ensure{T}(IResult{T}, Func{T, Task{bool}}, IError)"/>
        public async ValueTask<IResult<T>> Ensure(Func<T, Task<bool>> predicate, IError error)
        {
            var result = await resultTask;

            return await result.Ensure(predicate, error);
        }

        /// <inheritdoc cref="Ensure{T}(IResult{T}, Func{T, ValueTask{bool}}, IError)"/>
        public async ValueTask<IResult<T>> Ensure(Func<T, ValueTask<bool>> predicate, IError error)
        {
            var result = await resultTask;

            return await result.Ensure(predicate, error);
        }

        /// <inheritdoc cref="Ensure{T}(IResult{T}, Func{T, bool}, Func{T, IError})"/>
        public async ValueTask<IResult<T>> Ensure(Func<T, bool> predicate, Func<T, IError> mapError)
        {
            var result = await resultTask;

            return result.Ensure(predicate, mapError);
        }

        /// <inheritdoc cref="Ensure{T}(IResult{T}, Func{T, Task{bool}}, Func{T, IError})"/>
        public async ValueTask<IResult<T>> Ensure(
            Func<T, Task<bool>> predicate,
            Func<T, IError> mapError
        )
        {
            var result = await resultTask;

            return await result.Ensure(predicate, mapError);
        }

        /// <inheritdoc cref="Ensure{T}(IResult{T}, Func{T, ValueTask{bool}}, Func{T, IError})"/>
        public async ValueTask<IResult<T>> Ensure(
            Func<T, ValueTask<bool>> predicate,
            Func<T, IError> mapError
        )
        {
            var result = await resultTask;

            return await result.Ensure(predicate, mapError);
        }

        /// <inheritdoc cref="Ensure{T}(IResult{T}, Func{T, bool}, Func{T, Task{IError}})"/>
        public async ValueTask<IResult<T>> Ensure(
            Func<T, bool> predicate,
            Func<T, Task<IError>> mapError
        )
        {
            var result = await resultTask;

            return await result.Ensure(predicate, mapError);
        }

        /// <inheritdoc cref="Ensure{T}(IResult{T}, Func{T, bool}, Func{T, ValueTask{IError}})"/>
        public async ValueTask<IResult<T>> Ensure(
            Func<T, bool> predicate,
            Func<T, ValueTask<IError>> mapError
        )
        {
            var result = await resultTask;

            return await result.Ensure(predicate, mapError);
        }

        /// <inheritdoc cref="Ensure{T}(IResult{T}, Func{T, Task{bool}}, Func{T, Task{IError}})"/>
        public async ValueTask<IResult<T>> Ensure(
            Func<T, Task<bool>> predicate,
            Func<T, Task<IError>> mapError
        )
        {
            var result = await resultTask;

            return await result.Ensure(predicate, mapError);
        }

        /// <inheritdoc cref="Ensure{T}(IResult{T}, Func{T, ValueTask{bool}}, Func{T, ValueTask{IError}})"/>
        public async ValueTask<IResult<T>> Ensure(
            Func<T, ValueTask<bool>> predicate,
            Func<T, ValueTask<IError>> mapError
        )
        {
            var result = await resultTask;

            return await result.Ensure(predicate, mapError);
        }
    }
}
