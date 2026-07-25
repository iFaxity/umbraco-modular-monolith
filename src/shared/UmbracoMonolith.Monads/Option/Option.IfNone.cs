namespace UmbracoMonolith.Monads;

/// <summary>
/// Provides extension methods for <see cref="IOption{T}"/> monads.
/// </summary>
public static class OptionIfNoneExtensions
{
    extension<T>(IOption<T> option)
        where T : notnull
    {
        /// <summary>
        /// Executes the action if empty and returns the <see cref="IOption{T}"/>
        /// unchanged.
        /// </summary>
        /// <param name="action">
        /// A parameterless action to execute if the option is
        /// <see cref="INone"/>.
        /// </param>
        /// <returns>
        /// The current <see cref="IOption{T}"/> unchanged.
        /// </returns>
        public IOption<T> IfNone(Action action)
        {
            if (option is INone)
                action();

            return option;
        }

        /// <summary>
        /// Asynchronously executes the async action if empty and returns the
        /// <see cref="IOption{T}"/> unchanged.
        /// </summary>
        /// <param name="action">
        /// A parameterless async action to execute if the option is
        /// <see cref="INone"/>.
        /// </param>
        /// <returns>
        /// A task that yields the current <see cref="IOption{T}"/> unchanged.
        /// </returns>
        public async Task<IOption<T>> IfNone(Func<Task> action)
        {
            if (option is INone)
                await action();

            return option;
        }

        /// <inheritdoc cref="IfNone{T}(IOption{T}, Func{Task})"/>
        public async ValueTask<IOption<T>> IfNone(Func<ValueTask> action)
        {
            if (option is INone)
                await action();

            return option;
        }
    }

    extension<T>(Task<IOption<T>> optionTask)
        where T : notnull
    {
        /// <inheritdoc cref="IfNone{T}(IOption{T}, Action)"/>
        public async Task<IOption<T>> IfNone(Action action)
        {
            var option = await optionTask;

            return option.IfNone(action);
        }

        /// <inheritdoc cref="IfNone{T}(IOption{T}, Func{Task})"/>
        public async Task<IOption<T>> IfNone(Func<Task> action)
        {
            var option = await optionTask;

            return await option.IfNone(action);
        }

        /// <inheritdoc cref="IfNone{T}(IOption{T}, Func{ValueTask})"/>
        public async ValueTask<IOption<T>> IfNone(Func<ValueTask> action)
        {
            var option = await optionTask;

            return await option.IfNone(action);
        }
    }

    extension<T>(ValueTask<IOption<T>> optionTask)
        where T : notnull
    {
        /// <inheritdoc cref="IfNone{T}(IOption{T}, Action)"/>
        public async ValueTask<IOption<T>> IfNone(Action action)
        {
            var option = await optionTask;

            return option.IfNone(action);
        }

        /// <inheritdoc cref="IfNone{T}(IOption{T}, Func{Task})"/>
        public async ValueTask<IOption<T>> IfNone(Func<Task> action)
        {
            var option = await optionTask;

            return await option.IfNone(action);
        }

        /// <inheritdoc cref="IfNone{T}(IOption{T}, Func{ValueTask})"/>
        public async ValueTask<IOption<T>> IfNone(Func<ValueTask> action)
        {
            var option = await optionTask;

            return await option.IfNone(action);
        }
    }
}
