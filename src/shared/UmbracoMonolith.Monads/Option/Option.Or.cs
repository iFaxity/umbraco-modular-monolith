namespace UmbracoMonolith.Monads;

/// <summary>
/// Provides extension methods for the <see cref="IOption{T}"/> type.
/// </summary>
public static class OptionOrExtensions
{
    extension<T>(IOption<T> option)
        where T : notnull
    {
        /// <summary>
        /// Returns the current <see cref="IOption{T}"/> if present; otherwise,
        /// returns the other <see cref="IOption{T}"/>.
        /// </summary>
        /// <param name="other">
        /// The alternative <see cref="IOption{T}"/> to return if the option is
        /// <see cref="INone"/>.
        /// </param>
        /// <returns>
        /// The current <see cref="IOption{T}"/> if in <see cref="ISome{T}"/>
        /// state; otherwise, the other <see cref="IOption{T}"/>.
        /// </returns>
        public IOption<T> Or(IOption<T> other) =>
            option switch
            {
                ISome<T> => option,
                INone => other,
                _ => throw new InvalidOperationException(),
            };
    }

    extension<T>(Task<IOption<T>> optionTask)
        where T : notnull
    {
        /// <inheritdoc cref="Or{T}(IOption{T}, IOption{T})"/>
        public async Task<IOption<T>> Or(IOption<T> other)
        {
            var option = await optionTask;

            return option.Or(other);
        }
    }

    extension<T>(ValueTask<IOption<T>> optionTask)
        where T : notnull
    {
        /// <inheritdoc cref="Or{T}(IOption{T}, IOption{T})"/>
        public async ValueTask<IOption<T>> Or(IOption<T> other)
        {
            var option = await optionTask;

            return option.Or(other);
        }
    }
}
