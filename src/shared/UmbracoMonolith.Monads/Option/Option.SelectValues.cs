namespace UmbracoMonolith.Monads;

/// <summary>
/// Provides extension methods for extracting values from sequences of
/// <see cref="IOption{T}"/> monads.
/// </summary>
public static class OptionSelectValuesExtensions
{
    extension<T>(IEnumerable<IOption<T>> options)
        where T : notnull
    {
        /// <summary>
        /// Extracts all contained values from <see cref="ISome{T}"/> instances,
        /// discarding <see cref="INone"/> instances.
        /// </summary>
        /// <returns>
        /// An <see cref="IEnumerable{T}"/> containing values from
        /// <see cref="ISome{T}"/> instances only.
        /// </returns>
        public IEnumerable<T> SelectValues()
        {
            foreach (var option in options)
            {
                if (option is not ISome<T> success)
                    continue;

                yield return success.Value;
            }
        }
    }

    extension<T>(Task<IEnumerable<IOption<T>>> optionsTask)
        where T : notnull
    {
        /// <summary>
        /// Asynchronously extracts all contained values from
        /// <see cref="ISome{T}"/> instances, discarding <see cref="INone"/>
        /// instances.
        /// </summary>
        /// <returns>
        /// A task that yields an <see cref="IEnumerable{T}"/> containing values
        /// from <see cref="ISome{T}"/> instances only.
        /// </returns>
        public async Task<IEnumerable<T>> SelectValues()
        {
            var options = await optionsTask;

            return options.SelectValues();
        }
    }

    extension<T>(ValueTask<IEnumerable<IOption<T>>> optionsTask)
        where T : notnull
    {
        /// <inheritdoc cref="SelectValues{T}(IEnumerable{IOption{T}})"/>
        public async ValueTask<IEnumerable<T>> SelectValues()
        {
            var options = await optionsTask;

            return options.SelectValues();
        }
    }
}
