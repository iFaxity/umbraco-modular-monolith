namespace UmbracoMonolith.Monads;

/// <summary>
/// Provides extension methods for <see cref="IOption{T}"/> monads.
/// </summary>
public static class OptionTapExtensions
{
    extension<T>(IOption<T> option)
        where T : notnull
    {
        /// <summary>
        /// Executes the parameterless action for side effects and returns the
        /// <see cref="IOption{T}"/> unchanged.
        /// </summary>
        /// <param name="action">
        /// A parameterless action to execute for side effects.
        /// </param>
        /// <returns>
        /// The current <see cref="IOption{T}"/> unchanged.
        /// </returns>
        public IOption<T> Tap(Action action)
        {
            action();

            return option;
        }

        /// <summary>
        /// Executes the action with the <see cref="IOption{T}"/> for side effects
        /// and returns it unchanged.
        /// </summary>
        /// <param name="action">
        /// An action that receives the current <see cref="IOption{T}"/> for side
        /// effects.
        /// </param>
        /// <returns>
        /// The current <see cref="IOption{T}"/> unchanged.
        /// </returns>
        public IOption<T> Tap(Action<IOption<T>> action)
        {
            action(option);

            return option;
        }

        /// <summary>
        /// Asynchronously executes the parameterless async action for side
        /// effects and returns the <see cref="IOption{T}"/> unchanged.
        /// </summary>
        /// <param name="action">
        /// A parameterless async action to execute for side effects.
        /// </param>
        /// <returns>
        /// A task that yields the current <see cref="IOption{T}"/> unchanged.
        /// </returns>
        public async Task<IOption<T>> Tap(Func<Task> action)
        {
            await action();

            return option;
        }

        /// <summary>
        /// Asynchronously executes the async action with the
        /// <see cref="IOption{T}"/> for side effects and returns it unchanged.
        /// </summary>
        /// <param name="action">
        /// An async action that receives the current <see cref="IOption{T}"/>
        /// for side effects.
        /// </param>
        /// <returns>
        /// A task that yields the current <see cref="IOption{T}"/> unchanged.
        /// </returns>
        public async Task<IOption<T>> Tap(Func<IOption<T>, Task> action)
        {
            await action(option);

            return option;
        }

        /// <inheritdoc cref="Tap{T}(IOption{T}, Func{Task})"/>
        public async ValueTask<IOption<T>> Tap(Func<ValueTask> action)
        {
            await action();

            return option;
        }

        /// <inheritdoc cref="Tap{T}(IOption{T}, Func{IOption{T}, Task})"/>
        public async ValueTask<IOption<T>> Tap(Func<IOption<T>, ValueTask> action)
        {
            await action(option);

            return option;
        }
    }

    extension<T>(Task<IOption<T>> optionTask)
        where T : notnull
    {
        /// <inheritdoc cref="Tap{T}(IOption{T}, Action)"/>
        public async Task<IOption<T>> Tap(Action action)
        {
            var option = await optionTask;

            return option.Tap(action);
        }

        /// <inheritdoc cref="Tap{T}(IOption{T}, Action{IOption{T}})"/>
        public async Task<IOption<T>> Tap(Action<IOption<T>> action)
        {
            var option = await optionTask;

            return option.Tap(action);
        }

        /// <inheritdoc cref="Tap{T}(IOption{T}, Func{Task})"/>
        public async Task<IOption<T>> Tap(Func<Task> action)
        {
            var option = await optionTask;

            return await option.Tap(action);
        }

        /// <inheritdoc cref="Tap{T}(IOption{T}, Func{IOption{T}, Task})"/>
        public async Task<IOption<T>> Tap(Func<IOption<T>, Task> action)
        {
            var option = await optionTask;

            return await option.Tap(action);
        }

        /// <inheritdoc cref="Tap{T}(IOption{T}, Func{ValueTask})"/>
        public async ValueTask<IOption<T>> Tap(Func<ValueTask> action)
        {
            var option = await optionTask;

            return await option.Tap(action);
        }

        /// <inheritdoc cref="Tap{T}(IOption{T}, Func{IOption{T}, ValueTask})"/>
        public async ValueTask<IOption<T>> Tap(Func<IOption<T>, ValueTask> action)
        {
            var option = await optionTask;

            return await option.Tap(action);
        }
    }

    extension<T>(ValueTask<IOption<T>> optionTask)
        where T : notnull
    {
        /// <inheritdoc cref="Tap{T}(IOption{T}, Action)"/>
        public async ValueTask<IOption<T>> Tap(Action action)
        {
            var option = await optionTask;

            return option.Tap(action);
        }

        /// <inheritdoc cref="Tap{T}(IOption{T}, Action{IOption{T}})"/>
        public async ValueTask<IOption<T>> Tap(Action<IOption<T>> action)
        {
            var option = await optionTask;

            return option.Tap(action);
        }

        /// <inheritdoc cref="Tap{T}(IOption{T}, Func{Task})"/>
        public async ValueTask<IOption<T>> Tap(Func<Task> action)
        {
            var option = await optionTask;

            return await option.Tap(action);
        }

        /// <inheritdoc cref="Tap{T}(IOption{T}, Func{IOption{T}, Task})"/>
        public async ValueTask<IOption<T>> Tap(Func<IOption<T>, Task> action)
        {
            var option = await optionTask;

            return await option.Tap(action);
        }

        /// <inheritdoc cref="Tap{T}(IOption{T}, Func{ValueTask})"/>
        public async ValueTask<IOption<T>> Tap(Func<ValueTask> action)
        {
            var option = await optionTask;

            return await option.Tap(action);
        }

        /// <inheritdoc cref="Tap{T}(IOption{T}, Func{IOption{T}, ValueTask})"/>
        public async ValueTask<IOption<T>> Tap(Func<IOption<T>, ValueTask> action)
        {
            var option = await optionTask;

            return await option.Tap(action);
        }
    }
}
