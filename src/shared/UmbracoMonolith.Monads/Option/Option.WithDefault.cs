namespace UmbracoMonolith.Monads;

/// <summary>
/// Provides extension methods for providing default values to <see cref="IOption{T}"/> monads.
/// </summary>
public static class OptionWithDefaultExtensions
{
    extension<T>(IOption<T> option)
        where T : notnull
    {
        /// <summary>
        /// Returns the current <see cref="IOption{T}"/> if present; otherwise, returns
        /// a new <see cref="IOption{T}"/> from the selector result.
        /// </summary>
        /// <param name="selector">
        /// A function that produces a default value if the option is <see cref="INone"/>.
        /// </param>
        /// <returns>
        /// The current <see cref="IOption{T}"/> if present; otherwise, a new
        /// <see cref="IOption{T}"/> from the selector.
        /// </returns>
        public IOption<T> WithDefault(Func<T> selector) =>
            option switch
            {
                ISome<T> => option,
                INone => Option.From(selector()),
                _ => throw new InvalidOperationException(),
            };

        /// <summary>
        /// Returns the current <see cref="IOption{T}"/> if present; otherwise, returns
        /// a new <see cref="IOption{T}"/> from the provided value.
        /// </summary>
        /// <param name="value">
        /// A default value to use if the option is <see cref="INone"/>.
        /// </param>
        /// <returns>
        /// The current <see cref="IOption{T}"/> if present; otherwise, a new
        /// <see cref="IOption{T}"/> from the value.
        /// </returns>
        public IOption<T> WithDefault(T value) =>
            option switch
            {
                ISome<T> => option,
                INone => Option.From(value),
                _ => throw new InvalidOperationException(),
            };

        /// <summary>
        /// Asynchronously returns the current <see cref="IOption{T}"/> if present;
        /// otherwise, returns a new <see cref="IOption{T}"/> from the selector result.
        /// </summary>
        /// <param name="selector">
        /// An async function that produces a default value if the option is <see cref="INone"/>.
        /// </param>
        /// <returns>
        /// A task that yields the current <see cref="IOption{T}"/> if present; otherwise,
        /// a task that yields a new <see cref="IOption{T}"/> from the selector.
        /// </returns>
        public async Task<IOption<T>> WithDefault(Func<Task<T>> selector)
        {
            if (option is ISome<T>)
                return option;

            var value = await selector();

            return Option.From(value);
        }

        /// <inheritdoc cref="WithDefault{T}(IOption{T}, Func{Task{T}})"/>
        public async ValueTask<IOption<T>> WithDefault(Func<ValueTask<T>> selector)
        {
            if (option is ISome<T>)
                return option;

            var value = await selector();

            return Option.From(value);
        }
    }

    extension<T>(Task<IOption<T>> optionTask)
        where T : notnull
    {
        /// <inheritdoc cref="WithDefault{T}(IOption{T}, Func{T})"/>
        public async Task<IOption<T>> WithDefault(Func<T> selector)
        {
            var option = await optionTask;

            return option.WithDefault(selector);
        }

        /// <inheritdoc cref="WithDefault{T}(IOption{T}, T)"/>
        public async Task<IOption<T>> WithDefault(T value)
        {
            var option = await optionTask;

            return option.WithDefault(value);
        }

        /// <inheritdoc cref="WithDefault{T}(IOption{T}, Func{Task{T}})"/>
        public async Task<IOption<T>> WithDefault(Func<Task<T>> selector)
        {
            var option = await optionTask;

            return await option.WithDefault(selector);
        }

        /// <inheritdoc cref="WithDefault{T}(IOption{T}, Func{ValueTask{T}})"/>
        public async ValueTask<IOption<T>> WithDefault(Func<ValueTask<T>> selector)
        {
            var option = await optionTask;

            return await option.WithDefault(selector);
        }
    }

    extension<T>(ValueTask<IOption<T>> optionTask)
        where T : notnull
    {
        /// <inheritdoc cref="WithDefault{T}(IOption{T}, Func{T})"/>
        public async ValueTask<IOption<T>> WithDefault(Func<T> selector)
        {
            var option = await optionTask;

            return option.WithDefault(selector);
        }

        /// <inheritdoc cref="WithDefault{T}(IOption{T}, T)"/>
        public async ValueTask<IOption<T>> WithDefault(T value)
        {
            var option = await optionTask;

            return option.WithDefault(value);
        }

        /// <inheritdoc cref="WithDefault{T}(IOption{T}, Func{Task{T}})"/>
        public async ValueTask<IOption<T>> WithDefault(Func<Task<T>> selector)
        {
            var option = await optionTask;

            return await option.WithDefault(selector);
        }

        /// <inheritdoc cref="WithDefault{T}(IOption{T}, Func{ValueTask{T}})"/>
        public async ValueTask<IOption<T>> WithDefault(Func<ValueTask<T>> selector)
        {
            var option = await optionTask;

            return await option.WithDefault(selector);
        }
    }
}
