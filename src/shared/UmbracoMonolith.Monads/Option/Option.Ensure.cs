namespace UmbracoMonolith.Monads;

/// <summary>
/// Provides extension methods for <see cref="IOption{T}"/> monads.
/// </summary>
public static class OptionEnsureExtensions
{
    extension<T>(IOption<T> option)
        where T : notnull
    {
        /// <summary>
        /// Returns the current <see cref="IOption{T}"/> if the value satisfies
        /// the predicate; otherwise, returns <see cref="INone"/>.
        /// </summary>
        /// <param name="predicate">
        /// A function that returns <c>true</c> to keep the value; otherwise,
        /// <c>false</c>.
        /// </param>
        /// <returns>
        /// The current <see cref="IOption{T}"/> if the value satisfies the
        /// predicate; otherwise, <see cref="INone"/>.
        /// </returns>
        public IOption<T> Ensure(Func<T, bool> predicate)
        {
            if (option is not ISome<T> some)
                return option;

            return predicate(some.Value) ? option : Option.None<T>();
        }

        /// <summary>
        /// Asynchronously returns the current <see cref="IOption{T}"/> if the
        /// value satisfies the async predicate; otherwise, returns
        /// <see cref="INone"/>.
        /// </summary>
        /// <param name="predicate">
        /// An async function that returns <c>true</c> to keep the value;
        /// otherwise, <c>false</c>.
        /// </param>
        /// <returns>
        /// A task that yields the current <see cref="IOption{T}"/> if the value
        /// satisfies the predicate; otherwise, a task that yields
        /// <see cref="INone"/>.
        /// </returns>
        public async Task<IOption<T>> Ensure(Func<T, Task<bool>> predicate)
        {
            if (option is not ISome<T> some)
                return option;

            var match = await predicate(some.Value);

            return match ? option : Option.None<T>();
        }

        /// <inheritdoc cref="Ensure{T}(IOption{T}, Func{T, Task{bool}})"/>
        public async ValueTask<IOption<T>> Ensure(Func<T, ValueTask<bool>> predicate)
        {
            if (option is not ISome<T> some)
                return option;

            var match = await predicate(some.Value);

            return match ? option : Option.None<T>();
        }
    }

    extension<T>(Task<IOption<T>> optionTask)
        where T : notnull
    {
        /// <inheritdoc cref="Ensure{T}(IOption{T}, Func{T, bool})"/>
        public async Task<IOption<T>> Ensure(Func<T, bool> predicate)
        {
            var option = await optionTask;

            return option.Ensure(predicate);
        }

        /// <inheritdoc cref="Ensure{T}(IOption{T}, Func{T, Task{bool}})"/>
        public async Task<IOption<T>> Ensure(Func<T, Task<bool>> predicate)
        {
            var option = await optionTask;

            return await option.Ensure(predicate);
        }

        /// <inheritdoc cref="Ensure{T}(IOption{T}, Func{T, ValueTask{bool}})"/>
        public async ValueTask<IOption<T>> Ensure(Func<T, ValueTask<bool>> predicate)
        {
            var option = await optionTask;

            return await option.Ensure(predicate);
        }
    }

    extension<T>(ValueTask<IOption<T>> optionTask)
        where T : notnull
    {
        /// <inheritdoc cref="Ensure{T}(IOption{T}, Func{T, bool})"/>
        public async ValueTask<IOption<T>> Ensure(Func<T, bool> predicate)
        {
            var option = await optionTask;

            return option.Ensure(predicate);
        }

        /// <inheritdoc cref="Ensure{T}(IOption{T}, Func{T, Task{bool}})"/>
        public async ValueTask<IOption<T>> Ensure(Func<T, Task<bool>> predicate)
        {
            var option = await optionTask;

            return await option.Ensure(predicate);
        }

        /// <inheritdoc cref="Ensure{T}(IOption{T}, Func{T, ValueTask{bool}})"/>
        public async ValueTask<IOption<T>> Ensure(Func<T, ValueTask<bool>> predicate)
        {
            var option = await optionTask;

            return await option.Ensure(predicate);
        }
    }
}
