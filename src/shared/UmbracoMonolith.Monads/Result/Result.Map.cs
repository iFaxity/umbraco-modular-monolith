namespace UmbracoMonolith.Monads;

/// <summary>
/// Provides extension methods for mapping and transforming <see cref="IResult"/>
/// types.
/// </summary>
public static class ResultMapExtensions
{
    extension(IResult result)
    {
        /// <summary>
        /// Maps the successful result using the provided function if successful;
        /// otherwise, returns a failure with the current error.
        /// </summary>
        /// <typeparam name="TValue">
        /// The type of the mapped value; must be non-nullable.
        /// </typeparam>
        /// <param name="mapValue">
        /// A function that produces a value of type <typeparamref name="TValue"/>
        /// if the result is <see cref="ISuccess"/>.
        /// </param>
        /// <returns>
        /// A successful <see cref="IResult{TValue}"/> containing the mapped
        /// value if successful; otherwise, a failed result with the current
        /// error.
        /// </returns>
        public IResult<TValue> Map<TValue>(Func<TValue> mapValue)
            where TValue : notnull =>
            result switch
            {
                ISuccess => Result.Success(mapValue()),
                IFailure failure => Result.Failure<TValue>(failure.Error),
                _ => throw new InvalidOperationException(),
            };

        /// <summary>
        /// Asynchronously maps the successful result using the async function if
        /// successful; otherwise, returns a failure with the current error.
        /// </summary>
        /// <typeparam name="TValue">
        /// The type of the mapped value; must be non-nullable.
        /// </typeparam>
        /// <param name="mapValue">
        /// An async function that produces a task yielding a value of type
        /// <typeparamref name="TValue"/> if the result is <see cref="ISuccess"/>.
        /// </param>
        /// <returns>
        /// A task that yields a successful <see cref="IResult{TValue}"/>
        /// containing the mapped value if successful; otherwise, a failed result
        /// with the current error.
        /// </returns>
        public async Task<IResult<TValue>> Map<TValue>(Func<Task<TValue>> mapValue)
            where TValue : notnull
        {
            if (result is IFailure failure)
                return Result.Failure<TValue>(failure.Error);

            var value = await mapValue();

            return Result.Success(value);
        }

        /// <inheritdoc cref="Map{TValue}(IResult, Func{Task{TValue}})"/>
        public async ValueTask<IResult<TValue>> Map<TValue>(Func<ValueTask<TValue>> mapValue)
            where TValue : notnull
        {
            if (result is IFailure failure)
                return Result.Failure<TValue>(failure.Error);

            var value = await mapValue();

            return Result.Success(value);
        }
    }

    extension(Task<IResult> resultTask)
    {
        /// <summary>
        /// Asynchronously maps the successful result using the provided function
        /// if successful; otherwise, returns a failure with the current error.
        /// </summary>
        /// <typeparam name="TValue">
        /// The type of the mapped value; must be non-nullable.
        /// </typeparam>
        /// <param name="mapValue">
        /// A function that produces a value of type <typeparamref name="TValue"/>
        /// if the result is <see cref="ISuccess"/>.
        /// </param>
        /// <returns>
        /// A task that yields a successful <see cref="IResult{TValue}"/>
        /// containing the mapped value if successful; otherwise, a failed result
        /// with the current error.
        /// </returns>
        public async Task<IResult<TValue>> Map<TValue>(Func<TValue> mapValue)
            where TValue : notnull
        {
            var result = await resultTask;

            return result.Map(mapValue);
        }

        /// <summary>
        /// Asynchronously maps the successful result using the async function if
        /// successful; otherwise, returns a failure with the current error.
        /// </summary>
        /// <typeparam name="TValue">
        /// The type of the mapped value; must be non-nullable.
        /// </typeparam>
        /// <param name="mapValue">
        /// An async function that produces a task yielding a value of type
        /// <typeparamref name="TValue"/> if the result is <see cref="ISuccess"/>.
        /// </param>
        /// <returns>
        /// A task that yields a successful <see cref="IResult{TValue}"/>
        /// containing the mapped value if successful; otherwise, a failed result
        /// with the current error.
        /// </returns>
        public async Task<IResult<TValue>> Map<TValue>(Func<Task<TValue>> mapValue)
            where TValue : notnull
        {
            var result = await resultTask;

            return await result.Map(mapValue);
        }

        /// <inheritdoc cref="Map{TValue}(IResult, Func{ValueTask{TValue}})"/>
        public async ValueTask<IResult<TValue>> Map<TValue>(Func<ValueTask<TValue>> mapValue)
            where TValue : notnull
        {
            var result = await resultTask;

            return await result.Map(mapValue);
        }
    }

    extension(ValueTask<IResult> resultTask)
    {
        /// <inheritdoc cref="Map{TValue}(IResult, Func{TValue})"/>
        public async ValueTask<IResult<TValue>> Map<TValue>(Func<TValue> mapValue)
            where TValue : notnull
        {
            var result = await resultTask;

            return result.Map(mapValue);
        }

        /// <inheritdoc cref="Map{TValue}(IResult, Func{Task{TValue}})"/>
        public async ValueTask<IResult<TValue>> Map<TValue>(Func<Task<TValue>> mapValue)
            where TValue : notnull
        {
            var result = await resultTask;

            return await result.Map(mapValue);
        }

        /// <inheritdoc cref="Map{TValue}(IResult, Func{ValueTask{TValue}})"/>
        public async ValueTask<IResult<TValue>> Map<TValue>(Func<ValueTask<TValue>> mapValue)
            where TValue : notnull
        {
            var result = await resultTask;

            return await result.Map(mapValue);
        }
    }

    extension<T>(IResult<T> result)
        where T : notnull
    {
        /// <summary>
        /// Maps the success value to a new value if successful; otherwise,
        /// returns a failure with the current error.
        /// </summary>
        /// <typeparam name="TValue">
        /// The type of the mapped value; must be non-nullable.
        /// </typeparam>
        /// <param name="mapValue">
        /// A function that transforms the success value to a value of type
        /// <typeparamref name="TValue"/>.
        /// </param>
        /// <returns>
        /// A successful <see cref="IResult{TValue}"/> containing the mapped
        /// value if successful; otherwise, a failed result with the current
        /// error.
        /// </returns>
        public IResult<TValue> Map<TValue>(Func<T, TValue> mapValue)
            where TValue : notnull =>
            result switch
            {
                ISuccess<T> success => Result.Success(mapValue(success.Value)),
                IFailure failure => Result.Failure<TValue>(failure.Error),
                _ => throw new InvalidOperationException(),
            };

        /// <summary>
        /// Asynchronously maps the success value to a new value if successful;
        /// otherwise, returns a failure with the current error.
        /// </summary>
        /// <typeparam name="TValue">
        /// The type of the mapped value; must be non-nullable.
        /// </typeparam>
        /// <param name="mapValue">
        /// An async function that transforms the success value to a task
        /// yielding a value of type <typeparamref name="TValue"/>.
        /// </param>
        /// <returns>
        /// A task that yields a successful <see cref="IResult{TValue}"/>
        /// containing the mapped value if successful; otherwise, a failed result
        /// with the current error.
        /// </returns>
        public async Task<IResult<TValue>> Map<TValue>(Func<T, Task<TValue>> mapValue)
            where TValue : notnull
        {
            if (result is IFailure failure)
                return Result.Failure<TValue>(failure.Error);

            if (result is ISuccess<T> success)
            {
                var value = await mapValue(success.Value);

                return Result.Success(value);
            }

            throw new InvalidOperationException();
        }

        /// <inheritdoc cref="Map{T, TValue}(IResult{T}, Func{T, Task{TValue}})"/>
        public async ValueTask<IResult<TValue>> Map<TValue>(Func<T, ValueTask<TValue>> mapValue)
            where TValue : notnull
        {
            if (result is IFailure failure)
                return Result.Failure<TValue>(failure.Error);

            if (result is ISuccess<T> success)
            {
                var value = await mapValue(success.Value);

                return Result.Success(value);
            }

            throw new InvalidOperationException();
        }
    }

    extension<T>(Task<IResult<T>> resultTask)
        where T : notnull
    {
        /// <summary>
        /// Asynchronously maps the success value to a new value if successful;
        /// otherwise, returns a failure with the current error.
        /// </summary>
        /// <typeparam name="TValue">
        /// The type of the mapped value; must be non-nullable.
        /// </typeparam>
        /// <param name="mapValue">
        /// A function that transforms the success value to a value of type
        /// <typeparamref name="TValue"/>.
        /// </param>
        /// <returns>
        /// A task that yields a successful <see cref="IResult{TValue}"/>
        /// containing the mapped value if successful; otherwise, a failed result
        /// with the current error.
        /// </returns>
        public async Task<IResult<TValue>> Map<TValue>(Func<T, TValue> mapValue)
            where TValue : notnull
        {
            var result = await resultTask;

            return result.Map(mapValue);
        }

        /// <summary>
        /// Asynchronously maps the success value to a new value if successful;
        /// otherwise, returns a failure with the current error.
        /// </summary>
        /// <typeparam name="TValue">
        /// The type of the mapped value; must be non-nullable.
        /// </typeparam>
        /// <param name="mapValue">
        /// An async function that transforms the success value to a task
        /// yielding a value of type <typeparamref name="TValue"/>.
        /// </param>
        /// <returns>
        /// A task that yields a successful <see cref="IResult{TValue}"/>
        /// containing the mapped value if successful; otherwise, a failed result
        /// with the current error.
        /// </returns>
        public async Task<IResult<TValue>> Map<TValue>(Func<T, Task<TValue>> mapValue)
            where TValue : notnull
        {
            var result = await resultTask;

            return await result.Map(mapValue);
        }

        /// <inheritdoc cref="Map{T, TValue}(IResult{T}, Func{T, ValueTask{TValue}})"/>
        public async ValueTask<IResult<TValue>> Map<TValue>(Func<T, ValueTask<TValue>> mapValue)
            where TValue : notnull
        {
            var result = await resultTask;

            return await result.Map(mapValue);
        }
    }

    extension<T>(ValueTask<IResult<T>> resultTask)
        where T : notnull
    {
        /// <inheritdoc cref="Map{T, TValue}(IResult{T}, Func{T, TValue})"/>
        public async ValueTask<IResult<TValue>> Map<TValue>(Func<T, TValue> mapValue)
            where TValue : notnull
        {
            var result = await resultTask;

            return result.Map(mapValue);
        }

        /// <inheritdoc cref="Map{T, TValue}(IResult{T}, Func{T, Task{TValue}})"/>
        public async ValueTask<IResult<TValue>> Map<TValue>(Func<T, Task<TValue>> mapValue)
            where TValue : notnull
        {
            var result = await resultTask;

            return await result.Map(mapValue);
        }

        /// <inheritdoc cref="Map{T, TValue}(IResult{T}, Func{T, ValueTask{TValue}})"/>
        public async ValueTask<IResult<TValue>> Map<TValue>(Func<T, ValueTask<TValue>> mapValue)
            where TValue : notnull
        {
            var result = await resultTask;

            return await result.Map(mapValue);
        }
    }
}
