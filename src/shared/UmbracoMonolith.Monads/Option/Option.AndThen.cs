namespace UmbracoMonolith.Monads;

/// <summary>
/// Provides extension methods for <see cref="IOption{T}"/> monads.
/// </summary>
public static class OptionAndThenExtensions
{
    extension<T>(IOption<T> option)
        where T : notnull
    {
        /// <summary>
        /// Applies a monadic bind functor and flattens the result.
        /// </summary>
        /// <typeparam name="TResult">
        /// The type of the value in the resulting <see cref="IOption{TResult}"/>
        /// monad; must be non-nullable.
        /// </typeparam>
        /// <param name="functor">
        /// A function that transforms the value to an
        /// <see cref="IOption{TResult}"/>.
        /// </param>
        /// <returns>
        /// The result of applying the functor if the option is
        /// <see cref="ISome{T}"/>; otherwise, <see cref="INone"/>.
        /// </returns>
        public IOption<TResult> AndThen<TResult>(Func<T, IOption<TResult>> functor)
            where TResult : notnull =>
            option switch
            {
                ISome<T> some => functor(some.Value),
                INone => Option.None<TResult>(),
                _ => throw new InvalidOperationException(),
            };

        /// <summary>
        /// Asynchronously applies a monadic bind functor and flattens the
        /// result.
        /// </summary>
        /// <typeparam name="TResult">
        /// The type of the value in the resulting <see cref="IOption{TResult}"/>
        /// monad; must be non-nullable.
        /// </typeparam>
        /// <param name="functor">
        /// An async function that transforms the value to a task producing an
        /// <see cref="IOption{TResult}"/>.
        /// </param>
        /// <returns>
        /// A task that yields the result of applying the functor if the option
        /// is <see cref="ISome{T}"/>; otherwise, a task that yields
        /// <see cref="INone"/>.
        /// </returns>
        public Task<IOption<TResult>> AndThen<TResult>(Func<T, Task<IOption<TResult>>> functor)
            where TResult : notnull =>
            option switch
            {
                ISome<T> some => functor(some.Value),
                INone => Task.FromResult(Option.None<TResult>()),
                _ => throw new InvalidOperationException(),
            };

        /// <inheritdoc cref="AndThen{T, TResult}(IOption{T}, Func{T, Task{IOption{TResult}}})"/>
        public ValueTask<IOption<TResult>> AndThen<TResult>(
            Func<T, ValueTask<IOption<TResult>>> functor
        )
            where TResult : notnull =>
            option switch
            {
                ISome<T> some => functor(some.Value),
                INone => ValueTask.FromResult(Option.None<TResult>()),
                _ => throw new InvalidOperationException(),
            };
    }

    extension<T>(Task<IOption<T>> optionTask)
        where T : notnull
    {
        /// <inheritdoc cref="AndThen{T, TResult}(IOption{T}, Func{T, IOption{TResult}})"/>
        public async Task<IOption<TResult>> AndThen<TResult>(Func<T, IOption<TResult>> functor)
            where TResult : notnull
        {
            var option = await optionTask;

            return option.AndThen(functor);
        }

        /// <inheritdoc cref="AndThen{T, TResult}(IOption{T}, Func{T, Task{IOption{TResult}}})"/>
        public async Task<IOption<TResult>> AndThen<TResult>(
            Func<T, Task<IOption<TResult>>> functor
        )
            where TResult : notnull
        {
            var option = await optionTask;

            return await option.AndThen(functor);
        }

        /// <inheritdoc cref="AndThen{T, TResult}(IOption{T}, Func{T, ValueTask{IOption{TResult}}})"/>
        public async ValueTask<IOption<TResult>> AndThen<TResult>(
            Func<T, ValueTask<IOption<TResult>>> functor
        )
            where TResult : notnull
        {
            var option = await optionTask;

            return await option.AndThen(functor);
        }
    }

    extension<T>(ValueTask<IOption<T>> optionTask)
        where T : notnull
    {
        /// <inheritdoc cref="AndThen{T, TResult}(IOption{T}, Func{T, IOption{TResult}})"/>
        public async ValueTask<IOption<TResult>> AndThen<TResult>(Func<T, IOption<TResult>> functor)
            where TResult : notnull
        {
            var option = await optionTask;

            return option.AndThen(functor);
        }

        /// <inheritdoc cref="AndThen{T, TResult}(IOption{T}, Func{T, Task{IOption{TResult}}})"/>
        public async ValueTask<IOption<TResult>> AndThen<TResult>(
            Func<T, Task<IOption<TResult>>> functor
        )
            where TResult : notnull
        {
            var option = await optionTask;

            return await option.AndThen(functor);
        }

        /// <inheritdoc cref="AndThen{T, TResult}(IOption{T}, Func{T, ValueTask{IOption{TResult}}})"/>
        public async ValueTask<IOption<TResult>> AndThen<TResult>(
            Func<T, ValueTask<IOption<TResult>>> functor
        )
            where TResult : notnull
        {
            var option = await optionTask;

            return await option.AndThen(functor);
        }
    }
}
