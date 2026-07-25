namespace UmbracoMonolith.Monads;

/// <summary>
/// Provides extension methods for running side effects on <see cref="IResult"/>
/// types without altering the result.
/// </summary>
public static class ResultTapExtensions
{
    extension(IResult result)
    {
        /// <summary>
        /// Runs the action unconditionally and returns the result unchanged.
        /// </summary>
        /// <param name="action">The action to run.</param>
        /// <returns>The original <see cref="IResult"/> unchanged.</returns>
        public IResult Tap(Action action)
        {
            action();

            return result;
        }

        /// <summary>
        /// Runs the action with the result as its argument and returns the
        /// result unchanged.
        /// </summary>
        /// <param name="action">An action that receives the current <see cref="IResult"/>.</param>
        /// <returns>The original <see cref="IResult"/> unchanged.</returns>
        public IResult Tap(Action<IResult> action)
        {
            action(result);

            return result;
        }

        /// <summary>
        /// Asynchronously runs the action unconditionally and returns the
        /// result unchanged.
        /// </summary>
        /// <param name="action">The async action to run.</param>
        /// <returns>A task that yields the original <see cref="IResult"/> unchanged.</returns>
        public async Task<IResult> Tap(Func<Task> action)
        {
            await action();

            return result;
        }

        /// <summary>
        /// Asynchronously runs the action with the result as its argument
        /// and returns the result unchanged.
        /// </summary>
        /// <param name="action">An async action that receives the current <see cref="IResult"/>.</param>
        /// <returns>A task that yields the original <see cref="IResult"/> unchanged.</returns>
        public async Task<IResult> Tap(Func<IResult, Task> action)
        {
            await action(result);

            return result;
        }

        /// <inheritdoc cref="Tap(IResult, Func{Task})"/>
        public async ValueTask<IResult> Tap(Func<ValueTask> action)
        {
            await action();

            return result;
        }

        /// <inheritdoc cref="Tap(IResult, Func{IResult, Task})"/>
        public async ValueTask<IResult> Tap(Func<IResult, ValueTask> action)
        {
            await action(result);

            return result;
        }
    }

    extension<T>(IResult<T> result)
        where T : notnull
    {
        /// <summary>
        /// Runs the action unconditionally and returns the result unchanged.
        /// </summary>
        /// <param name="action">The action to run.</param>
        /// <returns>The original <see cref="IResult{T}"/> unchanged.</returns>
        public IResult<T> Tap(Action action)
        {
            action();

            return result;
        }

        /// <summary>
        /// Runs the action with the result as its argument and returns the
        /// result unchanged.
        /// </summary>
        /// <param name="action">An action that receives the current <see cref="IResult{T}"/>.</param>
        /// <returns>The original <see cref="IResult{T}"/> unchanged.</returns>
        public IResult<T> Tap(Action<IResult<T>> action)
        {
            action(result);

            return result;
        }

        /// <summary>
        /// Asynchronously runs the action unconditionally and returns the
        /// result unchanged.
        /// </summary>
        /// <param name="action">The async action to run.</param>
        /// <returns>A task that yields the original <see cref="IResult{T}"/> unchanged.</returns>
        public async Task<IResult<T>> Tap(Func<Task> action)
        {
            await action();

            return result;
        }

        /// <summary>
        /// Asynchronously runs the action with the result as its argument
        /// and returns the result unchanged.
        /// </summary>
        /// <param name="action">An async action that receives the current <see cref="IResult{T}"/>.</param>
        /// <returns>A task that yields the original <see cref="IResult{T}"/> unchanged.</returns>
        public async Task<IResult<T>> Tap(Func<IResult<T>, Task> action)
        {
            await action(result);

            return result;
        }

        /// <inheritdoc cref="Tap{T}(IResult{T}, Func{Task})"/>
        public async ValueTask<IResult<T>> Tap(Func<ValueTask> action)
        {
            await action();

            return result;
        }

        /// <inheritdoc cref="Tap{T}(IResult{T}, Func{IResult{T}, Task})"/>
        public async ValueTask<IResult<T>> Tap(Func<IResult<T>, ValueTask> action)
        {
            await action(result);

            return result;
        }
    }

    extension(Task<IResult> resultTask)
    {
        /// <summary>
        /// Asynchronously runs the action unconditionally and returns the
        /// result unchanged.
        /// </summary>
        /// <param name="action">The action to run.</param>
        /// <returns>A task that yields the original <see cref="IResult"/> unchanged.</returns>
        public async Task<IResult> Tap(Action action)
        {
            var result = await resultTask;

            return result.Tap(action);
        }

        /// <summary>
        /// Asynchronously runs the action with the result as its argument
        /// and returns the result unchanged.
        /// </summary>
        /// <param name="action">An action that receives the current <see cref="IResult"/>.</param>
        /// <returns>A task that yields the original <see cref="IResult"/> unchanged.</returns>
        public async Task<IResult> Tap(Action<IResult> action)
        {
            var result = await resultTask;

            return result.Tap(action);
        }

        /// <summary>
        /// Asynchronously runs the async action unconditionally and returns
        /// the result unchanged.
        /// </summary>
        /// <param name="action">The async action to run.</param>
        /// <returns>A task that yields the original <see cref="IResult"/> unchanged.</returns>
        public async Task<IResult> Tap(Func<Task> action)
        {
            var result = await resultTask;

            return await result.Tap(action);
        }

        /// <summary>
        /// Asynchronously runs the async action with the result as its
        /// argument and returns the result unchanged.
        /// </summary>
        /// <param name="action">An async action that receives the current <see cref="IResult"/>.</param>
        /// <returns>A task that yields the original <see cref="IResult"/> unchanged.</returns>
        public async Task<IResult> Tap(Func<IResult, Task> action)
        {
            var result = await resultTask;

            return await result.Tap(action);
        }

        /// <inheritdoc cref="Tap(IResult, Func{ValueTask})"/>
        public async ValueTask<IResult> Tap(Func<ValueTask> action)
        {
            var result = await resultTask;

            return await result.Tap(action);
        }

        /// <inheritdoc cref="Tap(IResult, Func{IResult, ValueTask})"/>
        public async ValueTask<IResult> Tap(Func<IResult, ValueTask> action)
        {
            var result = await resultTask;

            return await result.Tap(action);
        }
    }

    extension<T>(Task<IResult<T>> resultTask)
        where T : notnull
    {
        /// <summary>
        /// Asynchronously runs the action unconditionally and returns the
        /// result unchanged.
        /// </summary>
        /// <param name="action">The action to run.</param>
        /// <returns>A task that yields the original <see cref="IResult{T}"/> unchanged.</returns>
        public async Task<IResult<T>> Tap(Action action)
        {
            var result = await resultTask;

            return result.Tap(action);
        }

        /// <summary>
        /// Asynchronously runs the action with the result as its argument
        /// and returns the result unchanged.
        /// </summary>
        /// <param name="action">An action that receives the current <see cref="IResult{T}"/>.</param>
        /// <returns>A task that yields the original <see cref="IResult{T}"/> unchanged.</returns>
        public async Task<IResult<T>> Tap(Action<IResult<T>> action)
        {
            var result = await resultTask;

            return result.Tap(action);
        }

        /// <summary>
        /// Asynchronously runs the async action unconditionally and returns
        /// the result unchanged.
        /// </summary>
        /// <param name="action">The async action to run.</param>
        /// <returns>A task that yields the original <see cref="IResult{T}"/> unchanged.</returns>
        public async Task<IResult<T>> Tap(Func<Task> action)
        {
            var result = await resultTask;

            return await result.Tap(action);
        }

        /// <summary>
        /// Asynchronously runs the async action with the result as its
        /// argument and returns the result unchanged.
        /// </summary>
        /// <param name="action">An async action that receives the current <see cref="IResult{T}"/>.</param>
        /// <returns>A task that yields the original <see cref="IResult{T}"/> unchanged.</returns>
        public async Task<IResult<T>> Tap(Func<IResult<T>, Task> action)
        {
            var result = await resultTask;

            return await result.Tap(action);
        }

        /// <inheritdoc cref="Tap{T}(IResult{T}, Func{ValueTask})"/>
        public async ValueTask<IResult<T>> Tap(Func<ValueTask> action)
        {
            var result = await resultTask;

            return await result.Tap(action);
        }

        /// <inheritdoc cref="Tap{T}(IResult{T}, Func{IResult{T}, ValueTask})"/>
        public async ValueTask<IResult<T>> Tap(Func<IResult<T>, ValueTask> action)
        {
            var result = await resultTask;

            return await result.Tap(action);
        }
    }

    extension(ValueTask<IResult> resultTask)
    {
        /// <inheritdoc cref="Tap(IResult, Action)"/>
        public async ValueTask<IResult> Tap(Action action)
        {
            var result = await resultTask;

            return result.Tap(action);
        }

        /// <inheritdoc cref="Tap(IResult, Action{IResult})"/>
        public async ValueTask<IResult> Tap(Action<IResult> action)
        {
            var result = await resultTask;

            return result.Tap(action);
        }

        /// <inheritdoc cref="Tap(IResult, Func{Task})"/>
        public async ValueTask<IResult> Tap(Func<Task> action)
        {
            var result = await resultTask;

            return await result.Tap(action);
        }

        /// <inheritdoc cref="Tap(IResult, Func{IResult, Task})"/>
        public async ValueTask<IResult> Tap(Func<IResult, Task> action)
        {
            var result = await resultTask;

            return await result.Tap(action);
        }

        /// <inheritdoc cref="Tap(IResult, Func{ValueTask})"/>
        public async ValueTask<IResult> Tap(Func<ValueTask> action)
        {
            var result = await resultTask;

            return await result.Tap(action);
        }

        /// <inheritdoc cref="Tap(IResult, Func{IResult, ValueTask})"/>
        public async ValueTask<IResult> Tap(Func<IResult, ValueTask> action)
        {
            var result = await resultTask;

            return await result.Tap(action);
        }
    }

    extension<T>(ValueTask<IResult<T>> resultTask)
        where T : notnull
    {
        /// <inheritdoc cref="Tap{T}(IResult{T}, Action)"/>
        public async ValueTask<IResult<T>> Tap(Action action)
        {
            var result = await resultTask;

            return result.Tap(action);
        }

        /// <inheritdoc cref="Tap{T}(IResult{T}, Action{IResult{T}})"/>
        public async ValueTask<IResult<T>> Tap(Action<IResult<T>> action)
        {
            var result = await resultTask;

            return result.Tap(action);
        }

        /// <inheritdoc cref="Tap{T}(IResult{T}, Func{Task})"/>
        public async ValueTask<IResult<T>> Tap(Func<Task> action)
        {
            var result = await resultTask;

            return await result.Tap(action);
        }

        /// <inheritdoc cref="Tap{T}(IResult{T}, Func{IResult{T}, Task})"/>
        public async ValueTask<IResult<T>> Tap(Func<IResult<T>, Task> action)
        {
            var result = await resultTask;

            return await result.Tap(action);
        }

        /// <inheritdoc cref="Tap{T}(IResult{T}, Func{ValueTask})"/>
        public async ValueTask<IResult<T>> Tap(Func<ValueTask> action)
        {
            var result = await resultTask;

            return await result.Tap(action);
        }

        /// <inheritdoc cref="Tap{T}(IResult{T}, Func{IResult{T}, ValueTask})"/>
        public async ValueTask<IResult<T>> Tap(Func<IResult<T>, ValueTask> action)
        {
            var result = await resultTask;

            return await result.Tap(action);
        }
    }
}
