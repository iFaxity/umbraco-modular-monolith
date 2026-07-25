namespace UmbracoMonolith.Monads;

/// <summary>
/// Provides extension methods for mapping and transforming <see cref="IOption{T}"/> monads.
/// </summary>
public static class OptionMapExtensions
{
    extension<T>(IOption<T> option)
        where T : notnull
    {
        /// <summary>
        /// Maps the contained value using the provided function.
        /// </summary>
        /// <typeparam name="TResult">
        /// The type of the result value; must be non-nullable.
        /// </typeparam>
        /// <param name="map">
        /// A function that transforms the value to a nullable
        /// <typeparamref name="TResult"/>.
        /// </param>
        /// <returns>
        /// An <see cref="IOption{TResult}"/> with the mapped value if present
        /// and the function returns a non-null value; otherwise,
        /// <see cref="INone"/>.
        /// </returns>
        public IOption<TResult> Map<TResult>(Func<T, TResult?> map)
            where TResult : notnull =>
            option switch
            {
                ISome<T> some => Option.From(map(some.Value)),
                INone => Option.None<TResult>(),
                _ => throw new InvalidOperationException(),
            };

        /// <summary>
        /// Asynchronously maps the contained value using the provided async
        /// function.
        /// </summary>
        /// <typeparam name="TResult">
        /// The type of the result value; must be non-nullable.
        /// </typeparam>
        /// <param name="map">
        /// An async function that transforms the value to a task producing a
        /// nullable <typeparamref name="TResult"/>.
        /// </param>
        /// <returns>
        /// A task that yields an <see cref="IOption{TResult}"/> with the mapped
        /// value if present and the async function returns a non-null value;
        /// otherwise, <see cref="INone"/>.
        /// </returns>
        public async Task<IOption<TResult>> Map<TResult>(Func<T, Task<TResult?>> map)
            where TResult : notnull
        {
            if (option is not ISome<T> some)
                return Option.None<TResult>();

            var value = await map(some.Value);

            return Option.From(value);
        }

        /// <inheritdoc cref="Map{T, TResult}(IOption{T}, Func{T, Task{TResult}})"/>
        public async ValueTask<IOption<TResult>> Map<TResult>(Func<T, ValueTask<TResult?>> map)
            where TResult : notnull
        {
            if (option is not ISome<T> some)
                return Option.None<TResult>();

            var value = await map(some.Value);

            return Option.From(value);
        }
    }

    extension<T>(Task<IOption<T>> optionTask)
        where T : notnull
    {
        /// <inheritdoc cref="Map{T, TResult}(IOption{T}, Func{T, TResult})"/>
        public async Task<IOption<TResult>> Map<TResult>(Func<T, TResult?> map)
            where TResult : notnull
        {
            var option = await optionTask;

            return option.Map(map);
        }

        /// <inheritdoc cref="Map{T, TResult}(IOption{T}, Func{T, Task{TResult}})"/>
        public async Task<IOption<TResult>> Map<TResult>(Func<T, Task<TResult?>> map)
            where TResult : notnull
        {
            var option = await optionTask;

            return await option.Map(map);
        }

        /// <inheritdoc cref="Map{T, TResult}(IOption{T}, Func{T, ValueTask{TResult}})"/>
        public async ValueTask<IOption<TResult>> Map<TResult>(Func<T, ValueTask<TResult?>> map)
            where TResult : notnull
        {
            var option = await optionTask;

            return await option.Map(map);
        }
    }

    extension<T>(ValueTask<IOption<T>> optionTask)
        where T : notnull
    {
        /// <inheritdoc cref="Map{T, TResult}(IOption{T}, Func{T, TResult})"/>
        public async ValueTask<IOption<TResult>> Map<TResult>(Func<T, TResult?> map)
            where TResult : notnull
        {
            var option = await optionTask;

            return option.Map(map);
        }

        /// <inheritdoc cref="Map{T, TResult}(IOption{T}, Func{T, Task{TResult}})"/>
        public async ValueTask<IOption<TResult>> Map<TResult>(Func<T, Task<TResult?>> map)
            where TResult : notnull
        {
            var option = await optionTask;

            return await option.Map(map);
        }

        /// <inheritdoc cref="Map{T, TResult}(IOption{T}, Func{T, ValueTask{TResult}})"/>
        public async ValueTask<IOption<TResult>> Map<TResult>(Func<T, ValueTask<TResult?>> map)
            where TResult : notnull
        {
            var option = await optionTask;

            return await option.Map(map);
        }
    }
}
