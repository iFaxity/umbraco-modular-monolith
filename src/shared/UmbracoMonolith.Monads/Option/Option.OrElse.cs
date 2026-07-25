namespace UmbracoMonolith.Monads;

/// <summary>
/// Provides extension methods for the <see cref="IOption{T}"/> type.
/// </summary>
public static class OptionOrElseExtensions
{
    extension<T>(IOption<T> option)
        where T : notnull
    {
        /// <summary>
        /// Returns the current <see cref="IOption{T}"/> if present; otherwise,
        /// returns the result of the lazy functor.
        /// </summary>
        /// <param name="functor">
        /// A function that produces an alternative <see cref="IOption{T}"/> if
        /// the option is <see cref="INone"/>.
        /// </param>
        /// <returns>
        /// The current <see cref="IOption{T}"/> if in <see cref="ISome{T}"/>
        /// state; otherwise, the <see cref="IOption{T}"/> from the functor.
        /// </returns>
        public IOption<T> OrElse(Func<IOption<T>> functor) =>
            option switch
            {
                ISome<T> => option,
                INone => functor(),
                _ => throw new InvalidOperationException(),
            };

        /// <summary>
        /// Asynchronously returns the current <see cref="IOption{T}"/> if
        /// present; otherwise, returns the result of the async lazy functor.
        /// </summary>
        /// <param name="functor">
        /// An async function that produces an alternative <see cref="IOption{T}"/>
        /// if the option is <see cref="INone"/>.
        /// </param>
        /// <returns>
        /// A task that yields the current <see cref="IOption{T}"/> if in
        /// <see cref="ISome{T}"/> state; otherwise, a task that yields the
        /// <see cref="IOption{T}"/> from the async functor.
        /// </returns>
        public Task<IOption<T>> OrElse(Func<Task<IOption<T>>> functor) =>
            option switch
            {
                ISome<T> => Task.FromResult(option),
                INone => functor(),
                _ => throw new InvalidOperationException(),
            };

        /// <inheritdoc cref="OrElse{T}(IOption{T}, Func{Task{IOption{T}}})"/>
        public ValueTask<IOption<T>> OrElse(Func<ValueTask<IOption<T>>> functor) =>
            option switch
            {
                ISome<T> => ValueTask.FromResult(option),
                INone => functor(),
                _ => throw new InvalidOperationException(),
            };
    }

    extension<T>(Task<IOption<T>> optionTask)
        where T : notnull
    {
        /// <inheritdoc cref="OrElse{T}(IOption{T}, Func{IOption{T}})"/>
        public async Task<IOption<T>> OrElse(Func<IOption<T>> functor)
        {
            var option = await optionTask;

            return option.OrElse(functor);
        }

        /// <inheritdoc cref="OrElse{T}(IOption{T}, Func{Task{IOption{T}}})"/>
        public async Task<IOption<T>> OrElse(Func<Task<IOption<T>>> functor)
        {
            var option = await optionTask;

            return await option.OrElse(functor);
        }

        /// <inheritdoc cref="OrElse{T}(IOption{T}, Func{ValueTask{IOption{T}}})"/>
        public async ValueTask<IOption<T>> OrElse(Func<ValueTask<IOption<T>>> functor)
        {
            var option = await optionTask;

            return await option.OrElse(functor);
        }
    }

    extension<T>(ValueTask<IOption<T>> optionTask)
        where T : notnull
    {
        /// <inheritdoc cref="OrElse{T}(IOption{T}, Func{IOption{T}})"/>
        public async ValueTask<IOption<T>> OrElse(Func<IOption<T>> functor)
        {
            var option = await optionTask;

            return option.OrElse(functor);
        }

        /// <inheritdoc cref="OrElse{T}(IOption{T}, Func{Task{IOption{T}}})"/>
        public async ValueTask<IOption<T>> OrElse(Func<Task<IOption<T>>> functor)
        {
            var option = await optionTask;

            return await option.OrElse(functor);
        }

        /// <inheritdoc cref="OrElse{T}(IOption{T}, Func{ValueTask{IOption{T}}})"/>
        public async ValueTask<IOption<T>> OrElse(Func<ValueTask<IOption<T>>> functor)
        {
            var option = await optionTask;

            return await option.OrElse(functor);
        }
    }
}
