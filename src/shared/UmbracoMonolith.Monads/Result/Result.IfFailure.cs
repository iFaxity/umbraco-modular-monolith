namespace UmbracoMonolith.Monads;

/// <summary>
/// Provides extension methods for executing actions on failed <see cref="IResult"/>
/// types.
/// </summary>
public static class ResultIfFailureExtensions
{
    extension(IResult result)
    {
        /// <summary>
        /// Executes the action if the result is a failure and returns the
        /// result unchanged.
        /// </summary>
        /// <param name="action">The action to execute on failure.</param>
        /// <returns>The original <see cref="IResult"/> unchanged.</returns>
        public IResult IfFailure(Action action)
        {
            if (result is IFailure)
                action();

            return result;
        }

        /// <summary>
        /// Executes the action with the error if the result is a failure and
        /// returns the result unchanged.
        /// </summary>
        /// <param name="action">An action that receives the <see cref="IError"/> on failure.</param>
        /// <returns>The original <see cref="IResult"/> unchanged.</returns>
        public IResult IfFailure(Action<IError> action)
        {
            if (result is IFailure failure)
                action(failure.Error);

            return result;
        }

        /// <summary>
        /// Asynchronously executes the action if the result is a failure and
        /// returns the result unchanged.
        /// </summary>
        /// <param name="action">The async action to execute on failure.</param>
        /// <returns>A task that yields the original <see cref="IResult"/> unchanged.</returns>
        public async Task<IResult> IfFailure(Func<Task> action)
        {
            if (result is IFailure)
                await action();

            return result;
        }

        /// <summary>
        /// Asynchronously executes the action with the error if the result is a
        /// failure and returns the result unchanged.
        /// </summary>
        /// <param name="action">An async action that receives the <see cref="IError"/> on failure.</param>
        /// <returns>A task that yields the original <see cref="IResult"/> unchanged.</returns>
        public async Task<IResult> IfFailure(Func<IError, Task> action)
        {
            if (result is IFailure failure)
                await action(failure.Error);

            return result;
        }

        /// <inheritdoc cref="IfFailure(IResult, Func{Task})"/>
        public async ValueTask<IResult> IfFailure(Func<ValueTask> action)
        {
            if (result is IFailure)
                await action();

            return result;
        }

        /// <inheritdoc cref="IfFailure(IResult, Func{IError, Task})"/>
        public async ValueTask<IResult> IfFailure(Func<IError, ValueTask> action)
        {
            if (result is IFailure failure)
                await action(failure.Error);

            return result;
        }
    }

    extension<T>(IResult<T> result)
        where T : notnull
    {
        /// <summary>
        /// Executes the action if the result is a failure and returns the
        /// result unchanged.
        /// </summary>
        /// <param name="action">The action to execute on failure.</param>
        /// <returns>The original <see cref="IResult{T}"/> unchanged.</returns>
        public IResult<T> IfFailure(Action action)
        {
            if (result is IFailure)
                action();

            return result;
        }

        /// <summary>
        /// Executes the action with the error if the result is a failure and
        /// returns the result unchanged.
        /// </summary>
        /// <param name="action">An action that receives the <see cref="IError"/> on failure.</param>
        /// <returns>The original <see cref="IResult{T}"/> unchanged.</returns>
        public IResult<T> IfFailure(Action<IError> action)
        {
            if (result is IFailure failure)
                action(failure.Error);

            return result;
        }

        /// <summary>
        /// Asynchronously executes the action if the result is a failure and
        /// returns the result unchanged.
        /// </summary>
        /// <param name="action">The async action to execute on failure.</param>
        /// <returns>A task that yields the original <see cref="IResult{T}"/> unchanged.</returns>
        public async Task<IResult<T>> IfFailure(Func<Task> action)
        {
            if (result is IFailure)
                await action();

            return result;
        }

        /// <summary>
        /// Asynchronously executes the action with the error if the result is a
        /// failure and returns the result unchanged.
        /// </summary>
        /// <param name="action">An async action that receives the <see cref="IError"/> on failure.</param>
        /// <returns>A task that yields the original <see cref="IResult{T}"/> unchanged.</returns>
        public async Task<IResult<T>> IfFailure(Func<IError, Task> action)
        {
            if (result is IFailure failure)
                await action(failure.Error);

            return result;
        }

        /// <inheritdoc cref="IfFailure{T}(IResult{T}, Func{Task})"/>
        public async ValueTask<IResult<T>> IfFailure(Func<ValueTask> action)
        {
            if (result is IFailure)
                await action();

            return result;
        }

        /// <inheritdoc cref="IfFailure{T}(IResult{T}, Func{IError, Task})"/>
        public async ValueTask<IResult<T>> IfFailure(Func<IError, ValueTask> action)
        {
            if (result is IFailure failure)
                await action(failure.Error);

            return result;
        }
    }

    extension(Task<IResult> resultTask)
    {
        /// <summary>
        /// Asynchronously executes the action if the result is a failure and
        /// returns the result unchanged.
        /// </summary>
        /// <param name="action">The action to execute on failure.</param>
        /// <returns>A task that yields the original <see cref="IResult"/> unchanged.</returns>
        public async Task<IResult> IfFailure(Action action)
        {
            var result = await resultTask;

            return result.IfFailure(action);
        }

        /// <summary>
        /// Asynchronously executes the action with the error if the result is a
        /// failure and returns the result unchanged.
        /// </summary>
        /// <param name="action">An action that receives the <see cref="IError"/> on failure.</param>
        /// <returns>A task that yields the original <see cref="IResult"/> unchanged.</returns>
        public async Task<IResult> IfFailure(Action<IError> action)
        {
            var result = await resultTask;

            return result.IfFailure(action);
        }

        /// <summary>
        /// Asynchronously executes the async action if the result is a failure
        /// and returns the result unchanged.
        /// </summary>
        /// <param name="action">The async action to execute on failure.</param>
        /// <returns>A task that yields the original <see cref="IResult"/> unchanged.</returns>
        public async Task<IResult> IfFailure(Func<Task> action)
        {
            var result = await resultTask;

            return await result.IfFailure(action);
        }

        /// <summary>
        /// Asynchronously executes the async action with the error if the
        /// result is a failure and returns the result unchanged.
        /// </summary>
        /// <param name="action">An async action that receives the <see cref="IError"/> on failure.</param>
        /// <returns>A task that yields the original <see cref="IResult"/> unchanged.</returns>
        public async Task<IResult> IfFailure(Func<IError, Task> action)
        {
            var result = await resultTask;

            return await result.IfFailure(action);
        }

        /// <inheritdoc cref="IfFailure(IResult, Func{Task})"/>
        public async ValueTask<IResult> IfFailure(Func<ValueTask> action)
        {
            var result = await resultTask;

            return await result.IfFailure(action);
        }

        /// <inheritdoc cref="IfFailure(IResult, Func{IError, Task})"/>
        public async ValueTask<IResult> IfFailure(Func<IError, ValueTask> action)
        {
            var result = await resultTask;

            return await result.IfFailure(action);
        }
    }

    extension<T>(Task<IResult<T>> resultTask)
        where T : notnull
    {
        /// <summary>
        /// Asynchronously executes the action if the result is a failure and
        /// returns the result unchanged.
        /// </summary>
        /// <param name="action">The action to execute on failure.</param>
        /// <returns>A task that yields the original <see cref="IResult{T}"/> unchanged.</returns>
        public async Task<IResult<T>> IfFailure(Action action)
        {
            var result = await resultTask;

            return result.IfFailure(action);
        }

        /// <summary>
        /// Asynchronously executes the action with the error if the result is a
        /// failure and returns the result unchanged.
        /// </summary>
        /// <param name="action">An action that receives the <see cref="IError"/> on failure.</param>
        /// <returns>A task that yields the original <see cref="IResult{T}"/> unchanged.</returns>
        public async Task<IResult<T>> IfFailure(Action<IError> action)
        {
            var result = await resultTask;

            return result.IfFailure(action);
        }

        /// <summary>
        /// Asynchronously executes the async action if the result is a failure
        /// and returns the result unchanged.
        /// </summary>
        /// <param name="action">The async action to execute on failure.</param>
        /// <returns>A task that yields the original <see cref="IResult{T}"/> unchanged.</returns>
        public async Task<IResult<T>> IfFailure(Func<Task> action)
        {
            var result = await resultTask;

            return await result.IfFailure(action);
        }

        /// <summary>
        /// Asynchronously executes the async action with the error if the
        /// result is a failure and returns the result unchanged.
        /// </summary>
        /// <param name="action">An async action that receives the <see cref="IError"/> on failure.</param>
        /// <returns>A task that yields the original <see cref="IResult{T}"/> unchanged.</returns>
        public async Task<IResult<T>> IfFailure(Func<IError, Task> action)
        {
            var result = await resultTask;

            return await result.IfFailure(action);
        }

        /// <inheritdoc cref="IfFailure{T}(IResult{T}, Func{Task})"/>
        public async ValueTask<IResult<T>> IfFailure(Func<ValueTask> action)
        {
            var result = await resultTask;

            return await result.IfFailure(action);
        }

        /// <inheritdoc cref="IfFailure{T}(IResult{T}, Func{IError, Task})"/>
        public async ValueTask<IResult<T>> IfFailure(Func<IError, ValueTask> action)
        {
            var result = await resultTask;

            return await result.IfFailure(action);
        }
    }

    extension(ValueTask<IResult> resultTask)
    {
        /// <inheritdoc cref="IfFailure(IResult, Action)"/>
        public async ValueTask<IResult> IfFailure(Action action)
        {
            var result = await resultTask;

            return result.IfFailure(action);
        }

        /// <inheritdoc cref="IfFailure(IResult, Action{IError})"/>
        public async ValueTask<IResult> IfFailure(Action<IError> action)
        {
            var result = await resultTask;

            return result.IfFailure(action);
        }

        /// <inheritdoc cref="IfFailure(IResult, Func{Task})"/>
        public async ValueTask<IResult> IfFailure(Func<Task> action)
        {
            var result = await resultTask;

            return await result.IfFailure(action);
        }

        /// <inheritdoc cref="IfFailure(IResult, Func{Task})"/>
        public async ValueTask<IResult> IfFailure(Func<ValueTask> action)
        {
            var result = await resultTask;

            return await result.IfFailure(action);
        }

        /// <inheritdoc cref="IfFailure(IResult, Func{IError, Task})"/>
        public async ValueTask<IResult> IfFailure(Func<IError, Task> action)
        {
            var result = await resultTask;

            return await result.IfFailure(action);
        }

        /// <inheritdoc cref="IfFailure(IResult, Func{IError, Task})"/>
        public async ValueTask<IResult> IfFailure(Func<IError, ValueTask> action)
        {
            var result = await resultTask;

            return await result.IfFailure(action);
        }
    }

    extension<T>(ValueTask<IResult<T>> resultTask)
        where T : notnull
    {
        /// <inheritdoc cref="IfFailure{T}(IResult{T}, Action)"/>
        public async ValueTask<IResult<T>> IfFailure(Action action)
        {
            var result = await resultTask;

            return result.IfFailure(action);
        }

        /// <inheritdoc cref="IfFailure{T}(IResult{T}, Action{IError})"/>
        public async ValueTask<IResult<T>> IfFailure(Action<IError> action)
        {
            var result = await resultTask;

            return result.IfFailure(action);
        }

        /// <inheritdoc cref="IfFailure{T}(IResult{T}, Func{Task})"/>
        public async ValueTask<IResult<T>> IfFailure(Func<Task> action)
        {
            var result = await resultTask;

            return await result.IfFailure(action);
        }

        /// <inheritdoc cref="IfFailure{T}(IResult{T}, Func{Task})"/>
        public async ValueTask<IResult<T>> IfFailure(Func<ValueTask> action)
        {
            var result = await resultTask;

            return await result.IfFailure(action);
        }

        /// <inheritdoc cref="IfFailure{T}(IResult{T}, Func{IError, Task})"/>
        public async ValueTask<IResult<T>> IfFailure(Func<IError, Task> action)
        {
            var result = await resultTask;

            return await result.IfFailure(action);
        }

        /// <inheritdoc cref="IfFailure{T}(IResult{T}, Func{IError, Task})"/>
        public async ValueTask<IResult<T>> IfFailure(Func<IError, ValueTask> action)
        {
            var result = await resultTask;

            return await result.IfFailure(action);
        }
    }

    extension(IEnumerable<IResult> results)
    {
        /// <summary>
        /// Executes the action for each failed result in the sequence and
        /// returns the sequence unchanged.
        /// </summary>
        /// <param name="action">The action to execute for each failed result.</param>
        /// <returns>The materialised sequence.</returns>
        public IEnumerable<IResult> IfFailure(Action action)
        {
            List<IResult> materialised = [.. results];

            foreach (var result in materialised)
                result.IfFailure(action);

            return materialised;
        }

        /// <summary>
        /// Executes the action with the error for each failed result in the
        /// sequence and returns the sequence unchanged.
        /// </summary>
        /// <param name="action">An action that receives the <see cref="IError"/> for each failed result.</param>
        /// <returns>The materialised sequence.</returns>
        public IEnumerable<IResult> IfFailure(Action<IError> action)
        {
            List<IResult> materialised = [.. results];

            foreach (var result in materialised)
                result.IfFailure(action);

            return materialised;
        }
    }

    extension<T>(IEnumerable<IResult<T>> results)
        where T : notnull
    {
        /// <summary>
        /// Executes the action for each failed result in the sequence and
        /// returns the sequence unchanged.
        /// </summary>
        /// <param name="action">The action to execute for each failed result.</param>
        /// <returns>The materialised sequence.</returns>
        public IEnumerable<IResult<T>> IfFailure(Action action)
        {
            List<IResult<T>> materialised = [.. results];

            foreach (var result in materialised)
                result.IfFailure(action);

            return materialised;
        }

        /// <summary>
        /// Executes the action with the error for each failed result in the
        /// sequence and returns the sequence unchanged.
        /// </summary>
        /// <param name="action">An action that receives the <see cref="IError"/> for each failed result.</param>
        /// <returns>The materialised sequence.</returns>
        public IEnumerable<IResult<T>> IfFailure(Action<IError> action)
        {
            List<IResult<T>> materialised = [.. results];

            foreach (var result in materialised)
                result.IfFailure(action);

            return materialised;
        }
    }

    extension(Task<IEnumerable<IResult>> resultsTask)
    {
        /// <summary>
        /// Asynchronously executes the action for each failed result in the
        /// sequence and returns the sequence unchanged.
        /// </summary>
        /// <param name="action">The action to execute for each failed result.</param>
        /// <returns>A task that yields the original sequence unchanged.</returns>
        public async Task<IEnumerable<IResult>> IfFailure(Action action)
        {
            var results = await resultsTask;

            return results.IfFailure(action);
        }

        /// <summary>
        /// Asynchronously executes the action with the error for each failed
        /// result in the sequence and returns the sequence unchanged.
        /// </summary>
        /// <param name="action">An action that receives the <see cref="IError"/> for each failed result.</param>
        /// <returns>A task that yields the original sequence unchanged.</returns>
        public async Task<IEnumerable<IResult>> IfFailure(Action<IError> action)
        {
            var results = await resultsTask;

            return results.IfFailure(action);
        }
    }

    extension<T>(Task<IEnumerable<IResult<T>>> resultsTask)
        where T : notnull
    {
        /// <summary>
        /// Asynchronously executes the action for each failed result in the
        /// sequence and returns the sequence unchanged.
        /// </summary>
        /// <param name="action">The action to execute for each failed result.</param>
        /// <returns>A task that yields the original sequence unchanged.</returns>
        public async Task<IEnumerable<IResult<T>>> IfFailure(Action action)
        {
            var results = await resultsTask;

            return results.IfFailure(action);
        }

        /// <summary>
        /// Asynchronously executes the action with the error for each failed
        /// result in the sequence and returns the sequence unchanged.
        /// </summary>
        /// <param name="action">An action that receives the <see cref="IError"/> for each failed result.</param>
        /// <returns>A task that yields the original sequence unchanged.</returns>
        public async Task<IEnumerable<IResult<T>>> IfFailure(Action<IError> action)
        {
            var results = await resultsTask;

            return results.IfFailure(action);
        }
    }

    extension(ValueTask<IEnumerable<IResult>> resultsTask)
    {
        /// <inheritdoc cref="IfFailure(IEnumerable{IResult}, Action)"/>
        public async ValueTask<IEnumerable<IResult>> IfFailure(Action action)
        {
            var results = await resultsTask;

            return results.IfFailure(action);
        }

        /// <inheritdoc cref="IfFailure(IEnumerable{IResult}, Action{IError})"/>
        public async ValueTask<IEnumerable<IResult>> IfFailure(Action<IError> action)
        {
            var results = await resultsTask;

            return results.IfFailure(action);
        }
    }

    extension<T>(ValueTask<IEnumerable<IResult<T>>> resultsTask)
        where T : notnull
    {
        /// <inheritdoc cref="IfFailure{T}(IEnumerable{IResult{T}}, Action)"/>
        public async ValueTask<IEnumerable<IResult<T>>> IfFailure(Action action)
        {
            var results = await resultsTask;

            return results.IfFailure(action);
        }

        /// <inheritdoc cref="IfFailure{T}(IEnumerable{IResult{T}}, Action{IError})"/>
        public async ValueTask<IEnumerable<IResult<T>>> IfFailure(Action<IError> action)
        {
            var results = await resultsTask;

            return results.IfFailure(action);
        }
    }
}
