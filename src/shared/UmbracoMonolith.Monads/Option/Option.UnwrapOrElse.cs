namespace UmbracoMonolith.Monads;

/// <summary>
/// Provides extension methods for lazily unwrapping values from
/// <see cref="IOption{T}"/> monads with a fallback factory.
/// </summary>
public static class OptionUnwrapOrElseExtensions
{
    extension<T>(IOption<T> option)
        where T : notnull
    {
        /// <summary>
        /// Extracts the value if present; otherwise, invokes the factory and
        /// returns its value.
        /// </summary>
        /// <param name="factory">
        /// A factory invoked only when the option is <see cref="INone"/>.
        /// </param>
        /// <returns>
        /// The contained value if the option is <see cref="ISome{T}"/>; otherwise,
        /// the value produced by the factory.
        /// </returns>
        public T UnwrapOrElse(Func<T> factory) =>
            option switch
            {
                ISome<T> some => some.Value,
                INone => factory(),
                _ => throw new InvalidOperationException(),
            };
    }

    extension<T>(Task<IOption<T>> optionTask)
        where T : notnull
    {
        /// <inheritdoc cref="UnwrapOrElse{T}(IOption{T}, Func{T})"/>
        public async Task<T> UnwrapOrElse(Func<T> factory)
        {
            var option = await optionTask;

            return option.UnwrapOrElse(factory);
        }

        /// <summary>
        /// Extracts the value if present; otherwise, asynchronously invokes the
        /// factory and returns its value.
        /// </summary>
        /// <param name="factory">
        /// An async factory invoked only when the option is <see cref="INone"/>.
        /// </param>
        /// <returns>
        /// A value task that yields the contained value if the option is
        /// <see cref="ISome{T}"/>; otherwise, the value produced by the factory.
        /// </returns>
        public async ValueTask<T> UnwrapOrElse(Func<ValueTask<T>> factory)
        {
            var option = await optionTask;

            if (option is ISome<T> some)
                return some.Value;

            return await factory();
        }
    }

    extension<T>(ValueTask<IOption<T>> optionTask)
        where T : notnull
    {
        /// <inheritdoc cref="UnwrapOrElse{T}(IOption{T}, Func{T})"/>
        public async Task<T> UnwrapOrElse(Func<T> factory)
        {
            var option = await optionTask;

            return option.UnwrapOrElse(factory);
        }

        /// <inheritdoc cref="UnwrapOrElse{T}(Task{IOption{T}}, Func{ValueTask{T}})"/>
        public async ValueTask<T> UnwrapOrElse(Func<ValueTask<T>> factory)
        {
            var option = await optionTask;

            if (option is ISome<T> some)
                return some.Value;

            return await factory();
        }
    }
}
