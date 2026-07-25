namespace UmbracoMonolith.Monads;

/// <summary>
/// Provides extension methods for <see cref="IOption{T}"/> monads.
/// </summary>
public static class OptionAndExtensions
{
    extension<T>(IOption<T> option)
        where T : notnull
    {
        /// <summary>
        /// Returns the other <see cref="IOption{TResult}"/> if present; otherwise,
        /// returns <see cref="INone"/>.
        /// </summary>
        /// <typeparam name="TResult">
        /// The type of the value in the other monad; must be non-nullable.
        /// </typeparam>
        /// <param name="other">
        /// The <see cref="IOption{TResult}"/> to return if the current option is
        /// <see cref="ISome{T}"/>.
        /// </param>
        /// <returns>
        /// The <paramref name="other"/> <see cref="IOption{TResult}"/> if the
        /// current option is <see cref="ISome{T}"/>; otherwise,
        /// <see cref="INone"/>.
        /// </returns>
        public IOption<TResult> And<TResult>(IOption<TResult> other)
            where TResult : notnull =>
            option switch
            {
                ISome<T> => other,
                INone => Option.None<TResult>(),
                _ => throw new InvalidOperationException(),
            };
    }

    extension<T>(Task<IOption<T>> optionTask)
        where T : notnull
    {
        /// <inheritdoc cref="And{T, TResult}(IOption{T}, IOption{TResult})"/>
        public async Task<IOption<TResult>> And<TResult>(IOption<TResult> other)
            where TResult : notnull
        {
            var option = await optionTask;

            return option.And(other);
        }
    }

    extension<T>(ValueTask<IOption<T>> optionTask)
        where T : notnull
    {
        /// <inheritdoc cref="And{T, TResult}(IOption{T}, IOption{TResult})"/>
        public async ValueTask<IOption<TResult>> And<TResult>(IOption<TResult> other)
            where TResult : notnull
        {
            var option = await optionTask;

            return option.And(other);
        }
    }
}
