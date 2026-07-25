namespace UmbracoMonolith.Monads;

/// <summary>
/// Provides extension methods for mapping and transforming errors in
/// <see cref="IResult"/> types.
/// </summary>
public static class ResultMapErrorExtensions
{
    extension(IResult result)
    {
        /// <summary>
        /// Maps the error to a new error if failed; otherwise, returns the
        /// result unchanged.
        /// </summary>
        /// <param name="error">
        /// The <see cref="IError"/> to return if the result is
        /// <see cref="IFailure"/>.
        /// </param>
        /// <returns>
        /// A failed result with the new error if the result is
        /// <see cref="IFailure"/>; otherwise, the current result.
        /// </returns>
        public IResult MapError(IError error) =>
            result switch
            {
                IFailure => Result.Failure(error),
                ISuccess => result,
                _ => throw new InvalidOperationException(),
            };

        /// <summary>
        /// Maps the error using the provided function if failed; otherwise,
        /// returns the result unchanged.
        /// </summary>
        /// <param name="map">
        /// A function that produces an <see cref="IError"/> if the result is
        /// <see cref="IFailure"/>.
        /// </param>
        /// <returns>
        /// A failed result with the mapped error if the result is
        /// <see cref="IFailure"/>; otherwise, the current result.
        /// </returns>
        public IResult MapError(Func<IError> map) =>
            result switch
            {
                IFailure => Result.Failure(map()),
                ISuccess => result,
                _ => throw new InvalidOperationException(),
            };

        /// <summary>
        /// Maps the current error to a new error using the provided function if
        /// failed; otherwise, returns the result unchanged.
        /// </summary>
        /// <param name="map">
        /// A function that transforms the current <see cref="IError"/> to a new
        /// <see cref="IError"/> if the result is <see cref="IFailure"/>.
        /// </param>
        /// <returns>
        /// A failed result with the mapped error if the result is
        /// <see cref="IFailure"/>; otherwise, the current result.
        /// </returns>
        public IResult MapError(Func<IError, IError> map) =>
            result switch
            {
                IFailure failure => Result.Failure(map(failure.Error)),
                ISuccess => result,
                _ => throw new InvalidOperationException(),
            };

        /// <summary>
        /// Asynchronously maps the error using the async function if failed;
        /// otherwise, returns the result unchanged.
        /// </summary>
        /// <param name="map">
        /// An async function that produces a task yielding an
        /// <see cref="IError"/> if the result is <see cref="IFailure"/>.
        /// </param>
        /// <returns>
        /// A task that yields a failed result with the mapped error if the
        /// result is <see cref="IFailure"/>; otherwise, the current result.
        /// </returns>
        public async Task<IResult> MapError(Func<Task<IError>> map)
        {
            if (result is not IFailure)
                return result;

            var error = await map();

            return Result.Failure(error);
        }

        /// <summary>
        /// Asynchronously maps the current error to a new error using the async
        /// function if failed; otherwise, returns the result unchanged.
        /// </summary>
        /// <param name="map">
        /// An async function that transforms the current <see cref="IError"/>
        /// to a new <see cref="IError"/> if the result is <see cref="IFailure"/>.
        /// </param>
        /// <returns>
        /// A task that yields a failed result with the mapped error if the
        /// result is <see cref="IFailure"/>; otherwise, the current result.
        /// </returns>
        public async Task<IResult> MapError(Func<IError, Task<IError>> map)
        {
            if (result is not IFailure failure)
                return result;

            var error = await map(failure.Error);

            return Result.Failure(error);
        }

        /// <inheritdoc cref="MapError(IResult, Func{Task{IError}})"/>
        public async ValueTask<IResult> MapError(Func<ValueTask<IError>> map)
        {
            if (result is not IFailure)
                return result;

            var error = await map();

            return Result.Failure(error);
        }

        /// <inheritdoc cref="MapError(IResult, Func{IError, Task{IError}})"/>
        public async ValueTask<IResult> MapError(Func<IError, ValueTask<IError>> map)
        {
            if (result is not IFailure failure)
                return result;

            var error = await map(failure.Error);

            return Result.Failure(error);
        }
    }

    extension<T>(IResult<T> result)
        where T : notnull
    {
        /// <summary>
        /// Maps the error to a new error if failed; otherwise, returns the
        /// result unchanged.
        /// </summary>
        /// <param name="error">
        /// The <see cref="IError"/> to return if the result is
        /// <see cref="IFailure"/>.
        /// </param>
        /// <returns>
        /// A failed result with the new error if the result is
        /// <see cref="IFailure"/>; otherwise, the current result.
        /// </returns>
        public IResult<T> MapError(IError error) =>
            result switch
            {
                IFailure => Result.Failure<T>(error),
                ISuccess<T> => result,
                _ => throw new InvalidOperationException(),
            };

        /// <summary>
        /// Maps the error using the provided function if failed; otherwise,
        /// returns the result unchanged.
        /// </summary>
        /// <param name="map">
        /// A function that produces an <see cref="IError"/> if the result is
        /// <see cref="IFailure"/>.
        /// </param>
        /// <returns>
        /// A failed result with the mapped error if the result is
        /// <see cref="IFailure"/>; otherwise, the current result.
        /// </returns>
        public IResult<T> MapError(Func<IError> map) =>
            result switch
            {
                IFailure => Result.Failure<T>(map()),
                ISuccess<T> => result,
                _ => throw new InvalidOperationException(),
            };

        /// <summary>
        /// Maps the current error to a new error using the provided function if
        /// failed; otherwise, returns the result unchanged.
        /// </summary>
        /// <param name="map">
        /// A function that transforms the current <see cref="IError"/> to a new
        /// <see cref="IError"/> if the result is <see cref="IFailure"/>.
        /// </param>
        /// <returns>
        /// A failed result with the mapped error if the result is
        /// <see cref="IFailure"/>; otherwise, the current result.
        /// </returns>
        public IResult<T> MapError(Func<IError, IError> map) =>
            result switch
            {
                IFailure failure => Result.Failure<T>(map(failure.Error)),
                ISuccess<T> => result,
                _ => throw new InvalidOperationException(),
            };

        /// <summary>
        /// Asynchronously maps the error using the async function if failed;
        /// otherwise, returns the result unchanged.
        /// </summary>
        /// <param name="map">
        /// An async function that produces a task yielding an
        /// <see cref="IError"/> if the result is <see cref="IFailure"/>.
        /// </param>
        /// <returns>
        /// A task that yields a failed result with the mapped error if the
        /// result is <see cref="IFailure"/>; otherwise, the current result.
        /// </returns>
        public async Task<IResult<T>> MapError(Func<Task<IError>> map)
        {
            if (result is not IFailure)
                return result;

            var error = await map();

            return Result.Failure<T>(error);
        }

        /// <summary>
        /// Asynchronously maps the current error to a new error using the async
        /// function if failed; otherwise, returns the result unchanged.
        /// </summary>
        /// <param name="map">
        /// An async function that transforms the current <see cref="IError"/>
        /// to a new <see cref="IError"/> if the result is <see cref="IFailure"/>.
        /// </param>
        /// <returns>
        /// A task that yields a failed result with the mapped error if the
        /// result is <see cref="IFailure"/>; otherwise, the current result.
        /// </returns>
        public async Task<IResult<T>> MapError(Func<IError, Task<IError>> map)
        {
            if (result is not IFailure failure)
                return result;

            var error = await map(failure.Error);

            return Result.Failure<T>(error);
        }

        /// <inheritdoc cref="MapError{T}(IResult{T}, Func{Task{IError}})"/>
        public async ValueTask<IResult<T>> MapError(Func<ValueTask<IError>> map)
        {
            if (result is not IFailure)
                return result;

            var error = await map();

            return Result.Failure<T>(error);
        }

        /// <inheritdoc cref="MapError{T}(IResult{T}, Func{IError, Task{IError}})"/>
        public async ValueTask<IResult<T>> MapError(Func<IError, ValueTask<IError>> map)
        {
            if (result is not IFailure failure)
                return result;

            var error = await map(failure.Error);

            return Result.Failure<T>(error);
        }
    }

    extension(Task<IResult> resultTask)
    {
        /// <summary>
        /// Asynchronously maps the error to a new error if failed; otherwise,
        /// returns the result unchanged.
        /// </summary>
        /// <param name="error">
        /// The <see cref="IError"/> to return if the result is
        /// <see cref="IFailure"/>.
        /// </param>
        /// <returns>
        /// A task that yields a failed result with the new error if the result
        /// is <see cref="IFailure"/>; otherwise, the current result.
        /// </returns>
        public async Task<IResult> MapError(IError error)
        {
            var result = await resultTask;

            return result.MapError(error);
        }

        /// <summary>
        /// Asynchronously maps the error using the provided function if failed;
        /// otherwise, returns the result unchanged.
        /// </summary>
        /// <param name="map">
        /// A function that produces an <see cref="IError"/> if the result is
        /// <see cref="IFailure"/>.
        /// </param>
        /// <returns>
        /// A task that yields a failed result with the mapped error if the
        /// result is <see cref="IFailure"/>; otherwise, the current result.
        /// </returns>
        public async Task<IResult> MapError(Func<IError> map)
        {
            var result = await resultTask;

            return result.MapError(map);
        }

        /// <summary>
        /// Asynchronously maps the current error to a new error using the
        /// provided function if failed; otherwise, returns the result unchanged.
        /// </summary>
        /// <param name="map">
        /// A function that transforms the current <see cref="IError"/> to a new
        /// <see cref="IError"/> if the result is <see cref="IFailure"/>.
        /// </param>
        /// <returns>
        /// A task that yields a failed result with the mapped error if the
        /// result is <see cref="IFailure"/>; otherwise, the current result.
        /// </returns>
        public async Task<IResult> MapError(Func<IError, IError> map)
        {
            var result = await resultTask;

            return result.MapError(map);
        }

        /// <summary>
        /// Asynchronously maps the error using the async function if failed;
        /// otherwise, returns the result unchanged.
        /// </summary>
        /// <param name="map">
        /// An async function that produces a task yielding an
        /// <see cref="IError"/> if the result is <see cref="IFailure"/>.
        /// </param>
        /// <returns>
        /// A task that yields a failed result with the mapped error if the
        /// result is <see cref="IFailure"/>; otherwise, the current result.
        /// </returns>
        public async Task<IResult> MapError(Func<Task<IError>> map)
        {
            var result = await resultTask;

            return await result.MapError(map);
        }

        /// <summary>
        /// Asynchronously maps the current error to a new error using the async
        /// function if failed; otherwise, returns the result unchanged.
        /// </summary>
        /// <param name="map">
        /// An async function that transforms the current <see cref="IError"/>
        /// to a new <see cref="IError"/> if the result is <see cref="IFailure"/>.
        /// </param>
        /// <returns>
        /// A task that yields a failed result with the mapped error if the
        /// result is <see cref="IFailure"/>; otherwise, the current result.
        /// </returns>
        public async Task<IResult> MapError(Func<IError, Task<IError>> map)
        {
            var result = await resultTask;

            return await result.MapError(map);
        }

        /// <inheritdoc cref="MapError(IResult, Func{ValueTask{IError}})"/>
        public async ValueTask<IResult> MapError(Func<ValueTask<IError>> map)
        {
            var result = await resultTask;

            return await result.MapError(map);
        }

        /// <inheritdoc cref="MapError(IResult, Func{IError, ValueTask{IError}})"/>
        public async ValueTask<IResult> MapError(Func<IError, ValueTask<IError>> map)
        {
            var result = await resultTask;

            return await result.MapError(map);
        }
    }

    extension<T>(Task<IResult<T>> resultTask)
        where T : notnull
    {
        /// <summary>
        /// Asynchronously maps the error to a new error if failed; otherwise,
        /// returns the result unchanged.
        /// </summary>
        /// <param name="error">
        /// The <see cref="IError"/> to return if the result is
        /// <see cref="IFailure"/>.
        /// </param>
        /// <returns>
        /// A task that yields a failed result with the new error if the result
        /// is <see cref="IFailure"/>; otherwise, the current result.
        /// </returns>
        public async Task<IResult<T>> MapError(IError error)
        {
            var result = await resultTask;

            return result.MapError(error);
        }

        /// <summary>
        /// Asynchronously maps the error using the provided function if failed;
        /// otherwise, returns the result unchanged.
        /// </summary>
        /// <param name="map">
        /// A function that produces an <see cref="IError"/> if the result is
        /// <see cref="IFailure"/>.
        /// </param>
        /// <returns>
        /// A task that yields a failed result with the mapped error if the
        /// result is <see cref="IFailure"/>; otherwise, the current result.
        /// </returns>
        public async Task<IResult<T>> MapError(Func<IError> map)
        {
            var result = await resultTask;

            return result.MapError(map);
        }

        /// <summary>
        /// Asynchronously maps the current error to a new error using the
        /// provided function if failed; otherwise, returns the result unchanged.
        /// </summary>
        /// <param name="map">
        /// A function that transforms the current <see cref="IError"/> to a new
        /// <see cref="IError"/> if the result is <see cref="IFailure"/>.
        /// </param>
        /// <returns>
        /// A task that yields a failed result with the mapped error if the
        /// result is <see cref="IFailure"/>; otherwise, the current result.
        /// </returns>
        public async Task<IResult<T>> MapError(Func<IError, IError> map)
        {
            var result = await resultTask;

            return result.MapError(map);
        }

        /// <summary>
        /// Asynchronously maps the error using the async function if failed;
        /// otherwise, returns the result unchanged.
        /// </summary>
        /// <param name="map">
        /// An async function that produces a task yielding an
        /// <see cref="IError"/> if the result is <see cref="IFailure"/>.
        /// </param>
        /// <returns>
        /// A task that yields a failed result with the mapped error if the
        /// result is <see cref="IFailure"/>; otherwise, the current result.
        /// </returns>
        public async Task<IResult<T>> MapError(Func<Task<IError>> map)
        {
            var result = await resultTask;

            return await result.MapError(map);
        }

        /// <summary>
        /// Asynchronously maps the current error to a new error using the async
        /// function if failed; otherwise, returns the result unchanged.
        /// </summary>
        /// <param name="map">
        /// An async function that transforms the current <see cref="IError"/>
        /// to a new <see cref="IError"/> if the result is <see cref="IFailure"/>.
        /// </param>
        /// <returns>
        /// A task that yields a failed result with the mapped error if the
        /// result is <see cref="IFailure"/>; otherwise, the current result.
        /// </returns>
        public async Task<IResult<T>> MapError(Func<IError, Task<IError>> map)
        {
            var result = await resultTask;

            return await result.MapError(map);
        }

        /// <inheritdoc cref="MapError{T}(IResult{T}, Func{ValueTask{IError}})"/>
        public async ValueTask<IResult<T>> MapError(Func<ValueTask<IError>> map)
        {
            var result = await resultTask;

            return await result.MapError(map);
        }

        /// <inheritdoc cref="MapError{T}(IResult{T}, Func{IError, ValueTask{IError}})"/>
        public async ValueTask<IResult<T>> MapError(Func<IError, ValueTask<IError>> map)
        {
            var result = await resultTask;

            return await result.MapError(map);
        }
    }

    extension(ValueTask<IResult> resultTask)
    {
        /// <inheritdoc cref="MapError(IResult, IError)"/>
        public async ValueTask<IResult> MapError(IError error)
        {
            var result = await resultTask;

            return result.MapError(error);
        }

        /// <inheritdoc cref="MapError(IResult, Func{IError})"/>
        public async ValueTask<IResult> MapError(Func<IError> map)
        {
            var result = await resultTask;

            return result.MapError(map);
        }

        /// <inheritdoc cref="MapError(IResult, Func{IError, IError})"/>
        public async ValueTask<IResult> MapError(Func<IError, IError> map)
        {
            var result = await resultTask;

            return result.MapError(map);
        }

        /// <inheritdoc cref="MapError(IResult, Func{Task{IError}})"/>
        public async ValueTask<IResult> MapError(Func<Task<IError>> map)
        {
            var result = await resultTask;

            return await result.MapError(map);
        }

        /// <inheritdoc cref="MapError(IResult, Func{IError, Task{IError}})"/>
        public async ValueTask<IResult> MapError(Func<IError, Task<IError>> map)
        {
            var result = await resultTask;

            return await result.MapError(map);
        }

        /// <inheritdoc cref="MapError(IResult, Func{ValueTask{IError}})"/>
        public async ValueTask<IResult> MapError(Func<ValueTask<IError>> map)
        {
            var result = await resultTask;

            return await result.MapError(map);
        }

        /// <inheritdoc cref="MapError(IResult, Func{IError, ValueTask{IError}})"/>
        public async ValueTask<IResult> MapError(Func<IError, ValueTask<IError>> map)
        {
            var result = await resultTask;

            return await result.MapError(map);
        }
    }

    extension<T>(ValueTask<IResult<T>> resultTask)
        where T : notnull
    {
        /// <inheritdoc cref="MapError{T}(IResult{T}, IError)"/>
        public async ValueTask<IResult<T>> MapError(IError error)
        {
            var result = await resultTask;

            return result.MapError(error);
        }

        /// <inheritdoc cref="MapError{T}(IResult{T}, Func{IError})"/>
        public async ValueTask<IResult<T>> MapError(Func<IError> map)
        {
            var result = await resultTask;

            return result.MapError(map);
        }

        /// <inheritdoc cref="MapError{T}(IResult{T}, Func{IError, IError})"/>
        public async ValueTask<IResult<T>> MapError(Func<IError, IError> map)
        {
            var result = await resultTask;

            return result.MapError(map);
        }

        /// <inheritdoc cref="MapError{T}(IResult{T}, Func{Task{IError}})"/>
        public async ValueTask<IResult<T>> MapError(Func<Task<IError>> map)
        {
            var result = await resultTask;

            return await result.MapError(map);
        }

        /// <inheritdoc cref="MapError{T}(IResult{T}, Func{IError, Task{IError}})"/>
        public async ValueTask<IResult<T>> MapError(Func<IError, Task<IError>> map)
        {
            var result = await resultTask;

            return await result.MapError(map);
        }

        /// <inheritdoc cref="MapError{T}(IResult{T}, Func{ValueTask{IError}})"/>
        public async ValueTask<IResult<T>> MapError(Func<ValueTask<IError>> map)
        {
            var result = await resultTask;

            return await result.MapError(map);
        }

        /// <inheritdoc cref="MapError{T}(IResult{T}, Func{IError, ValueTask{IError}})"/>
        public async ValueTask<IResult<T>> MapError(Func<IError, ValueTask<IError>> map)
        {
            var result = await resultTask;

            return await result.MapError(map);
        }
    }
}
