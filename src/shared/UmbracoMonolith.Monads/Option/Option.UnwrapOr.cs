using System.Diagnostics.CodeAnalysis;

namespace UmbracoMonolith.Monads;

/// <summary>
/// Provides extension methods for extracting values from <see cref="IOption{T}"/>
/// monads with fallback values.
/// </summary>
public static class OptionUnwrapOrExtensions
{
    extension<T>(IOption<T> option)
        where T : notnull
    {
        /// <summary>
        /// Extracts the value if present; otherwise, returns the default value.
        /// </summary>
        /// <param name="defaultValue">
        /// The fallback value to return if the option is <see cref="INone"/>.
        /// </param>
        /// <returns>
        /// The contained value if the option is <see cref="ISome{T}"/>; otherwise,
        /// the default value.
        /// </returns>
        [return: NotNullIfNotNull(nameof(defaultValue))]
        public T? UnwrapOr(T? defaultValue) =>
            option switch
            {
                ISome<T> some => some.Value,
                INone => defaultValue,
                _ => throw new InvalidOperationException(),
            };
    }

    extension<T>(Task<IOption<T>> optionTask)
        where T : notnull
    {
        /// <inheritdoc cref="UnwrapOr{T}(IOption{T}, T)"/>
        [return: NotNullIfNotNull(nameof(defaultValue))]
        public async Task<T?> UnwrapOr(T? defaultValue)
        {
            var option = await optionTask;

            return option.UnwrapOr(defaultValue);
        }
    }

    extension<T>(ValueTask<IOption<T>> optionTask)
        where T : notnull
    {
        /// <inheritdoc cref="UnwrapOr{T}(IOption{T}, T)"/>
        [return: NotNullIfNotNull(nameof(defaultValue))]
        public async ValueTask<T?> UnwrapOr(T? defaultValue)
        {
            var option = await optionTask;

            return option.UnwrapOr(defaultValue);
        }
    }
}
