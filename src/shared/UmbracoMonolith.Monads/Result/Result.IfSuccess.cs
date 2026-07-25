namespace UmbracoMonolith.Monads;

/// <summary>
/// Provides extension methods for executing actions on successful
/// <see cref="IResult"/> types.
/// </summary>
public static class ResultIfSuccessExtensions
{
    extension(IResult result)
    {
        /// <summary>
        /// Executes the action if the result is successful and returns the
        /// result unchanged.
        /// </summary>
        /// <param name="action">The action to execute on success.</param>
        /// <returns>The original <see cref="IResult"/> unchanged.</returns>
        public IResult IfSuccess(Action action)
        {
            if (result is ISuccess)
                action();

            return result;
        }

        /// <summary>
        /// Asynchronously executes the action if the result is successful and
        /// returns the result unchanged.
        /// </summary>
        /// <param name="action">The async action to execute on success.</param>
        /// <returns>A task that yields the original <see cref="IResult"/> unchanged.</returns>
        public async Task<IResult> IfSuccess(Func<Task> action)
        {
            if (result is ISuccess)
                await action();

            return result;
        }

        /// <inheritdoc cref="IfSuccess(IResult, Func{Task})"/>
        public async ValueTask<IResult> IfSuccess(Func<ValueTask> action)
        {
            if (result is ISuccess)
                await action();

            return result;
        }
    }

    extension<T>(IResult<T> result)
        where T : notnull
    {
        /// <summary>
        /// Executes the action if the result is successful and returns the
        /// result unchanged.
        /// </summary>
        /// <param name="action">The action to execute on success.</param>
        /// <returns>The original <see cref="IResult{T}"/> unchanged.</returns>
        public IResult<T> IfSuccess(Action action)
        {
            if (result is ISuccess<T>)
                action();

            return result;
        }

        /// <summary>
        /// Executes the action with the success value if the result is
        /// successful and returns the result unchanged.
        /// </summary>
        /// <param name="action">An action that receives the success value of type <typeparamref name="T"/>.</param>
        /// <returns>The original <see cref="IResult{T}"/> unchanged.</returns>
        public IResult<T> IfSuccess(Action<T> action)
        {
            if (result is ISuccess<T> success)
                action(success.Value);

            return result;
        }

        /// <summary>
        /// Asynchronously executes the action if the result is successful and
        /// returns the result unchanged.
        /// </summary>
        /// <param name="action">The async action to execute on success.</param>
        /// <returns>A task that yields the original <see cref="IResult{T}"/> unchanged.</returns>
        public async Task<IResult<T>> IfSuccess(Func<Task> action)
        {
            if (result is ISuccess<T>)
                await action();

            return result;
        }

        /// <summary>
        /// Asynchronously executes the action with the success value if the
        /// result is successful and returns the result unchanged.
        /// </summary>
        /// <param name="action">An async action that receives the success value of type <typeparamref name="T"/>.</param>
        /// <returns>A task that yields the original <see cref="IResult{T}"/> unchanged.</returns>
        public async Task<IResult<T>> IfSuccess(Func<T, Task> action)
        {
            if (result is ISuccess<T> success)
                await action(success.Value);

            return result;
        }

        /// <inheritdoc cref="IfSuccess{T}(IResult{T}, Func{Task})"/>
        public async ValueTask<IResult<T>> IfSuccess(Func<ValueTask> action)
        {
            if (result is ISuccess<T>)
                await action();

            return result;
        }

        /// <inheritdoc cref="IfSuccess{T}(IResult{T}, Func{T, Task})"/>
        public async ValueTask<IResult<T>> IfSuccess(Func<T, ValueTask> action)
        {
            if (result is ISuccess<T> success)
                await action(success.Value);

            return result;
        }
    }

    extension(Task<IResult> resultTask)
    {
        /// <summary>
        /// Asynchronously executes the action if the result is successful and
        /// returns the result unchanged.
        /// </summary>
        /// <param name="action">The action to execute on success.</param>
        /// <returns>A task that yields the original <see cref="IResult"/> unchanged.</returns>
        public async Task<IResult> IfSuccess(Action action)
        {
            var result = await resultTask;

            return result.IfSuccess(action);
        }

        /// <summary>
        /// Asynchronously executes the async action if the result is successful
        /// and returns the result unchanged.
        /// </summary>
        /// <param name="action">The async action to execute on success.</param>
        /// <returns>A task that yields the original <see cref="IResult"/> unchanged.</returns>
        public async Task<IResult> IfSuccess(Func<Task> action)
        {
            var result = await resultTask;

            return await result.IfSuccess(action);
        }

        /// <inheritdoc cref="IfSuccess(IResult, Func{Task})"/>
        public async ValueTask<IResult> IfSuccess(Func<ValueTask> action)
        {
            var result = await resultTask;

            return await result.IfSuccess(action);
        }
    }

    extension<T>(Task<IResult<T>> resultTask)
        where T : notnull
    {
        /// <summary>
        /// Asynchronously executes the action if the result is successful and
        /// returns the result unchanged.
        /// </summary>
        /// <param name="action">The action to execute on success.</param>
        /// <returns>A task that yields the original <see cref="IResult{T}"/> unchanged.</returns>
        public async Task<IResult<T>> IfSuccess(Action action)
        {
            var result = await resultTask;

            return result.IfSuccess(action);
        }

        /// <summary>
        /// Asynchronously executes the action with the success value if the
        /// result is successful and returns the result unchanged.
        /// </summary>
        /// <param name="action">An action that receives the success value of type <typeparamref name="T"/>.</param>
        /// <returns>A task that yields the original <see cref="IResult{T}"/> unchanged.</returns>
        public async Task<IResult<T>> IfSuccess(Action<T> action)
        {
            var result = await resultTask;

            return result.IfSuccess(action);
        }

        /// <summary>
        /// Asynchronously executes the async action if the result is successful
        /// and returns the result unchanged.
        /// </summary>
        /// <param name="action">The async action to execute on success.</param>
        /// <returns>A task that yields the original <see cref="IResult{T}"/> unchanged.</returns>
        public async Task<IResult<T>> IfSuccess(Func<Task> action)
        {
            var result = await resultTask;

            return await result.IfSuccess(action);
        }

        /// <summary>
        /// Asynchronously executes the async action with the success value if
        /// the result is successful and returns the result unchanged.
        /// </summary>
        /// <param name="action">An async action that receives the success value of type <typeparamref name="T"/>.</param>
        /// <returns>A task that yields the original <see cref="IResult{T}"/> unchanged.</returns>
        public async Task<IResult<T>> IfSuccess(Func<T, Task> action)
        {
            var result = await resultTask;

            return await result.IfSuccess(action);
        }

        /// <inheritdoc cref="IfSuccess{T}(IResult{T}, Func{Task})"/>
        public async ValueTask<IResult<T>> IfSuccess(Func<ValueTask> action)
        {
            var result = await resultTask;

            return await result.IfSuccess(action);
        }

        /// <inheritdoc cref="IfSuccess{T}(IResult{T}, Func{T, Task})"/>
        public async ValueTask<IResult<T>> IfSuccess(Func<T, ValueTask> action)
        {
            var result = await resultTask;

            return await result.IfSuccess(action);
        }
    }

    extension(ValueTask<IResult> resultTask)
    {
        /// <inheritdoc cref="IfSuccess(IResult, Action)"/>
        public async ValueTask<IResult> IfSuccess(Action action)
        {
            var result = await resultTask;

            return result.IfSuccess(action);
        }

        /// <inheritdoc cref="IfSuccess(IResult, Func{Task})"/>
        public async ValueTask<IResult> IfSuccess(Func<Task> action)
        {
            var result = await resultTask;

            return await result.IfSuccess(action);
        }

        /// <inheritdoc cref="IfSuccess(IResult, Func{Task})"/>
        public async ValueTask<IResult> IfSuccess(Func<ValueTask> action)
        {
            var result = await resultTask;

            return await result.IfSuccess(action);
        }
    }

    extension<T>(ValueTask<IResult<T>> resultTask)
        where T : notnull
    {
        /// <inheritdoc cref="IfSuccess{T}(IResult{T}, Action)"/>
        public async ValueTask<IResult<T>> IfSuccess(Action action)
        {
            var result = await resultTask;

            return result.IfSuccess(action);
        }

        /// <inheritdoc cref="IfSuccess{T}(IResult{T}, Action{T})"/>
        public async ValueTask<IResult<T>> IfSuccess(Action<T> action)
        {
            var result = await resultTask;

            return result.IfSuccess(action);
        }

        /// <inheritdoc cref="IfSuccess{T}(IResult{T}, Func{Task})"/>
        public async ValueTask<IResult<T>> IfSuccess(Func<Task> action)
        {
            var result = await resultTask;

            return await result.IfSuccess(action);
        }

        /// <inheritdoc cref="IfSuccess{T}(IResult{T}, Func{Task})"/>
        public async ValueTask<IResult<T>> IfSuccess(Func<ValueTask> action)
        {
            var result = await resultTask;

            return await result.IfSuccess(action);
        }

        /// <inheritdoc cref="IfSuccess{T}(IResult{T}, Func{T, Task})"/>
        public async ValueTask<IResult<T>> IfSuccess(Func<T, Task> action)
        {
            var result = await resultTask;

            return await result.IfSuccess(action);
        }

        /// <inheritdoc cref="IfSuccess{T}(IResult{T}, Func{T, Task})"/>
        public async ValueTask<IResult<T>> IfSuccess(Func<T, ValueTask> action)
        {
            var result = await resultTask;

            return await result.IfSuccess(action);
        }
    }

    extension(IEnumerable<IResult> results)
    {
        /// <summary>
        /// Executes the action for each successful result in the sequence and
        /// returns the sequence unchanged.
        /// </summary>
        /// <param name="action">The action to execute for each successful result.</param>
        /// <returns>The materialised sequence.</returns>
        public IEnumerable<IResult> IfSuccess(Action action)
        {
            List<IResult> materialised = [.. results];

            foreach (var result in materialised)
                result.IfSuccess(action);

            return materialised;
        }
    }

    extension<T>(IEnumerable<IResult<T>> results)
        where T : notnull
    {
        /// <summary>
        /// Executes the action for each successful result in the sequence and
        /// returns the sequence unchanged.
        /// </summary>
        /// <param name="action">The action to execute for each successful result.</param>
        /// <returns>The materialised sequence.</returns>
        public IEnumerable<IResult<T>> IfSuccess(Action action)
        {
            List<IResult<T>> materialised = [.. results];

            foreach (var result in materialised)
                result.IfSuccess(action);

            return materialised;
        }

        /// <summary>
        /// Executes the action with the success value for each successful
        /// result in the sequence and returns the sequence unchanged.
        /// </summary>
        /// <param name="action">An action that receives the success value of type <typeparamref name="T"/>.</param>
        /// <returns>The materialised sequence.</returns>
        public IEnumerable<IResult<T>> IfSuccess(Action<T> action)
        {
            List<IResult<T>> materialised = [.. results];

            foreach (var result in materialised)
                result.IfSuccess(action);

            return materialised;
        }
    }

    extension(Task<IEnumerable<IResult>> resultsTask)
    {
        /// <summary>
        /// Asynchronously executes the action for each successful result in the
        /// sequence and returns the sequence unchanged.
        /// </summary>
        /// <param name="action">The action to execute for each successful result.</param>
        /// <returns>A task that yields the original sequence unchanged.</returns>
        public async Task<IEnumerable<IResult>> IfSuccess(Action action)
        {
            var results = await resultsTask;

            return results.IfSuccess(action);
        }
    }

    extension<T>(Task<IEnumerable<IResult<T>>> resultsTask)
        where T : notnull
    {
        /// <summary>
        /// Asynchronously executes the action for each successful result in the
        /// sequence and returns the sequence unchanged.
        /// </summary>
        /// <param name="action">The action to execute for each successful result.</param>
        /// <returns>A task that yields the original sequence unchanged.</returns>
        public async Task<IEnumerable<IResult<T>>> IfSuccess(Action action)
        {
            var results = await resultsTask;

            return results.IfSuccess(action);
        }

        /// <summary>
        /// Asynchronously executes the action with the success value for each
        /// successful result in the sequence and returns the sequence unchanged.
        /// </summary>
        /// <param name="action">An action that receives the success value of type <typeparamref name="T"/>.</param>
        /// <returns>A task that yields the original sequence unchanged.</returns>
        public async Task<IEnumerable<IResult<T>>> IfSuccess(Action<T> action)
        {
            var results = await resultsTask;

            return results.IfSuccess(action);
        }
    }

    extension(ValueTask<IEnumerable<IResult>> resultsTask)
    {
        /// <inheritdoc cref="IfSuccess(IEnumerable{IResult}, Action)"/>
        public async ValueTask<IEnumerable<IResult>> IfSuccess(Action action)
        {
            var results = await resultsTask;

            return results.IfSuccess(action);
        }
    }

    extension<T>(ValueTask<IEnumerable<IResult<T>>> resultsTask)
        where T : notnull
    {
        /// <inheritdoc cref="IfSuccess{T}(IEnumerable{IResult{T}}, Action)"/>
        public async ValueTask<IEnumerable<IResult<T>>> IfSuccess(Action action)
        {
            var results = await resultsTask;

            return results.IfSuccess(action);
        }

        /// <inheritdoc cref="IfSuccess{T}(IEnumerable{IResult{T}}, Action{T})"/>
        public async ValueTask<IEnumerable<IResult<T>>> IfSuccess(Action<T> action)
        {
            var results = await resultsTask;

            return results.IfSuccess(action);
        }
    }
}
