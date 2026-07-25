namespace UmbracoMonolith.Monads;

/// <summary>
/// Provides extension methods for <see cref="IOption{T}"/> monads.
/// </summary>
public static class OptionIfSomeExtensions
{
    extension<T>(IOption<T> option)
        where T : notnull
    {
        /// <summary>
        /// Executes the action with the value if present and returns the
        /// <see cref="IOption{T}"/> unchanged.
        /// </summary>
        /// <param name="action">
        /// An action that receives the contained value if the option is
        /// <see cref="ISome{T}"/>.
        /// </param>
        /// <returns>
        /// The current <see cref="IOption{T}"/> unchanged.
        /// </returns>
        public IOption<T> IfSome(Action<T> action)
        {
            if (option is ISome<T> some)
                action(some.Value);

            return option;
        }

        /// <summary>
        /// Asynchronously executes the async action with the value if present
        /// and returns the <see cref="IOption{T}"/> unchanged.
        /// </summary>
        /// <param name="action">
        /// An async action that receives the contained value if the option is
        /// <see cref="ISome{T}"/>.
        /// </param>
        /// <returns>
        /// A task that yields the current <see cref="IOption{T}"/> unchanged.
        /// </returns>
        public async Task<IOption<T>> IfSome(Func<T, Task> action)
        {
            if (option is ISome<T> some)
                await action(some.Value);

            return option;
        }

        /// <summary>
        /// Executes the parameterless action if present and returns the
        /// <see cref="IOption{T}"/> unchanged.
        /// </summary>
        /// <param name="action">
        /// A parameterless action to execute if the option is
        /// <see cref="ISome{T}"/>.
        /// </param>
        /// <returns>
        /// The current <see cref="IOption{T}"/> unchanged.
        /// </returns>
        public IOption<T> IfSome(Action action)
        {
            if (option is ISome<T>)
                action();

            return option;
        }

        /// <summary>
        /// Asynchronously executes the parameterless async action if present
        /// and returns the <see cref="IOption{T}"/> unchanged.
        /// </summary>
        /// <param name="action">
        /// A parameterless async action to execute if the option is
        /// <see cref="ISome{T}"/>.
        /// </param>
        /// <returns>
        /// A task that yields the current <see cref="IOption{T}"/> unchanged.
        /// </returns>
        public async Task<IOption<T>> IfSome(Func<Task> action)
        {
            if (option is ISome<T>)
                await action();

            return option;
        }

        /// <inheritdoc cref="IfSome{T}(IOption{T}, Func{T, Task})"/>
        public async ValueTask<IOption<T>> IfSome(Func<T, ValueTask> action)
        {
            if (option is ISome<T> some)
                await action(some.Value);

            return option;
        }

        /// <inheritdoc cref="IfSome{T}(IOption{T}, Func{Task})"/>
        public async ValueTask<IOption<T>> IfSome(Func<ValueTask> action)
        {
            if (option is ISome<T>)
                await action();

            return option;
        }
    }

    extension<T>(Task<IOption<T>> optionTask)
        where T : notnull
    {
        /// <inheritdoc cref="IfSome{T}(IOption{T}, Action{T})"/>
        public async Task<IOption<T>> IfSome(Action<T> action)
        {
            var option = await optionTask;

            return option.IfSome(action);
        }

        /// <inheritdoc cref="IfSome{T}(IOption{T}, Func{T, Task})"/>
        public async Task<IOption<T>> IfSome(Func<T, Task> action)
        {
            var option = await optionTask;

            return await option.IfSome(action);
        }

        /// <inheritdoc cref="IfSome{T}(IOption{T}, Action)"/>
        public async Task<IOption<T>> IfSome(Action action)
        {
            var option = await optionTask;

            return option.IfSome(action);
        }

        /// <inheritdoc cref="IfSome{T}(IOption{T}, Func{Task})"/>
        public async Task<IOption<T>> IfSome(Func<Task> action)
        {
            var option = await optionTask;

            return await option.IfSome(action);
        }

        /// <inheritdoc cref="IfSome{T}(IOption{T}, Func{T, ValueTask})"/>
        public async ValueTask<IOption<T>> IfSome(Func<T, ValueTask> action)
        {
            var option = await optionTask;

            return await option.IfSome(action);
        }

        /// <inheritdoc cref="IfSome{T}(IOption{T}, Func{ValueTask})"/>
        public async ValueTask<IOption<T>> IfSome(Func<ValueTask> action)
        {
            var option = await optionTask;

            return await option.IfSome(action);
        }
    }

    extension<T>(ValueTask<IOption<T>> optionTask)
        where T : notnull
    {
        /// <inheritdoc cref="IfSome{T}(IOption{T}, Action{T})"/>
        public async ValueTask<IOption<T>> IfSome(Action<T> action)
        {
            var option = await optionTask;

            return option.IfSome(action);
        }

        /// <inheritdoc cref="IfSome{T}(IOption{T}, Func{T, Task})"/>
        public async ValueTask<IOption<T>> IfSome(Func<T, Task> action)
        {
            var option = await optionTask;

            return await option.IfSome(action);
        }

        /// <inheritdoc cref="IfSome{T}(IOption{T}, Func{T, ValueTask})"/>
        public async ValueTask<IOption<T>> IfSome(Func<T, ValueTask> action)
        {
            var option = await optionTask;

            return await option.IfSome(action);
        }

        /// <inheritdoc cref="IfSome{T}(IOption{T}, Action)"/>
        public async ValueTask<IOption<T>> IfSome(Action action)
        {
            var option = await optionTask;

            return option.IfSome(action);
        }

        /// <inheritdoc cref="IfSome{T}(IOption{T}, Func{Task})"/>
        public async ValueTask<IOption<T>> IfSome(Func<Task> action)
        {
            var option = await optionTask;

            return await option.IfSome(action);
        }

        /// <inheritdoc cref="IfSome{T}(IOption{T}, Func{ValueTask})"/>
        public async ValueTask<IOption<T>> IfSome(Func<ValueTask> action)
        {
            var option = await optionTask;

            return await option.IfSome(action);
        }
    }
}
