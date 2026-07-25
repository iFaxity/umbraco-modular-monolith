namespace UmbracoMonolith.Monads;

/// <summary>
/// Provides extension methods for lazily unwrapping values from
/// <see cref="IResult{T}"/> with a fallback factory.
/// </summary>
public static class ResultUnwrapOrElseExtensions
{
    extension<T>(IResult<T> result)
        where T : notnull
    {
        /// <summary>
        /// Gets the success value if the result is successful; otherwise,
        /// invokes the factory and returns its value.
        /// </summary>
        /// <param name="factory">
        /// A factory invoked only when the result is <see cref="IFailure"/>.
        /// </param>
        /// <returns>
        /// The success value if the result is <see cref="ISuccess{T}"/>;
        /// otherwise, the value produced by the factory.
        /// </returns>
        public T UnwrapOrElse(Func<T> factory) =>
            result switch
            {
                ISuccess<T> success => success.Value,
                IFailure => factory(),
                _ => throw new InvalidOperationException(),
            };

        /// <summary>
        /// Gets the success value if the result is successful; otherwise,
        /// invokes the factory with the failure error and returns its value.
        /// </summary>
        /// <param name="factory">
        /// A factory that receives the <see cref="IError"/> and is invoked only
        /// when the result is <see cref="IFailure"/>.
        /// </param>
        /// <returns>
        /// The success value if the result is <see cref="ISuccess{T}"/>;
        /// otherwise, the value produced by the factory.
        /// </returns>
        public T UnwrapOrElse(Func<IError, T> factory) =>
            result switch
            {
                ISuccess<T> success => success.Value,
                IFailure failure => factory(failure.Error),
                _ => throw new InvalidOperationException(),
            };
    }

    extension<T>(Task<IResult<T>> resultTask)
        where T : notnull
    {
        /// <inheritdoc cref="UnwrapOrElse{T}(IResult{T}, Func{T})"/>
        public async Task<T> UnwrapOrElse(Func<T> factory)
        {
            var result = await resultTask;

            return result.UnwrapOrElse(factory);
        }

        /// <inheritdoc cref="UnwrapOrElse{T}(IResult{T}, Func{IError, T})"/>
        public async Task<T> UnwrapOrElse(Func<IError, T> factory)
        {
            var result = await resultTask;

            return result.UnwrapOrElse(factory);
        }

        /// <summary>
        /// Gets the success value if the result is successful; otherwise,
        /// asynchronously invokes the factory and returns its value.
        /// </summary>
        /// <param name="factory">
        /// An async factory invoked only when the result is <see cref="IFailure"/>.
        /// </param>
        /// <returns>
        /// A value task that yields the success value if the result is
        /// <see cref="ISuccess{T}"/>; otherwise, the value produced by the factory.
        /// </returns>
        public async ValueTask<T> UnwrapOrElse(Func<ValueTask<T>> factory)
        {
            var result = await resultTask;

            if (result is ISuccess<T> success)
                return success.Value;

            return await factory();
        }

        /// <summary>
        /// Gets the success value if the result is successful; otherwise,
        /// asynchronously invokes the factory with the failure error and returns
        /// its value.
        /// </summary>
        /// <param name="factory">
        /// An async factory that receives the <see cref="IError"/> and is invoked
        /// only when the result is <see cref="IFailure"/>.
        /// </param>
        /// <returns>
        /// A value task that yields the success value if the result is
        /// <see cref="ISuccess{T}"/>; otherwise, the value produced by the factory.
        /// </returns>
        public async ValueTask<T> UnwrapOrElse(Func<IError, ValueTask<T>> factory)
        {
            var result = await resultTask;

            if (result is ISuccess<T> success)
                return success.Value;

            if (result is IFailure failure)
                return await factory(failure.Error);

            throw new InvalidOperationException();
        }
    }

    extension<T>(ValueTask<IResult<T>> resultTask)
        where T : notnull
    {
        /// <inheritdoc cref="UnwrapOrElse{T}(IResult{T}, Func{T})"/>
        public async Task<T> UnwrapOrElse(Func<T> factory)
        {
            var result = await resultTask;

            return result.UnwrapOrElse(factory);
        }

        /// <inheritdoc cref="UnwrapOrElse{T}(IResult{T}, Func{IError, T})"/>
        public async Task<T> UnwrapOrElse(Func<IError, T> factory)
        {
            var result = await resultTask;

            return result.UnwrapOrElse(factory);
        }

        /// <inheritdoc cref="UnwrapOrElse{T}(Task{IResult{T}}, Func{ValueTask{T}})"/>
        public async ValueTask<T> UnwrapOrElse(Func<ValueTask<T>> factory)
        {
            var result = await resultTask;

            if (result is ISuccess<T> success)
                return success.Value;

            return await factory();
        }

        /// <inheritdoc cref="UnwrapOrElse{T}(Task{IResult{T}}, Func{IError, ValueTask{T}})"/>
        public async ValueTask<T> UnwrapOrElse(Func<IError, ValueTask<T>> factory)
        {
            var result = await resultTask;

            if (result is ISuccess<T> success)
                return success.Value;

            if (result is IFailure failure)
                return await factory(failure.Error);

            throw new InvalidOperationException();
        }
    }
}
