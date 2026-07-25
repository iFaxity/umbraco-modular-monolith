namespace UmbracoMonolith.Monads;

/// <summary>
/// Provides extension methods for zipping <see cref="IOption{T}"/> values into tuples.
/// </summary>
public static class OptionZipExtensions
{
    extension<T>(IOption<T> option)
        where T : notnull
    {
        /// <summary>
        /// Combines this option with another into a tuple if both are present;
        /// otherwise returns <see cref="INone"/>.
        /// </summary>
        /// <typeparam name="TOther">
        /// The type of the other value; must be non-nullable.
        /// </typeparam>
        /// <param name="other">The option to zip with.</param>
        /// <returns>
        /// A <see cref="ISome{T}"/> containing a tuple of both values if both
        /// are present; otherwise <see cref="INone"/>.
        /// </returns>
        public IOption<(T, TOther)> Zip<TOther>(IOption<TOther> other)
            where TOther : notnull =>
            (option, other) switch
            {
                (Some<T> left, Some<TOther> right) => Option.Some((left.Value, right.Value)),
                (Some<T>, INone) => Option.None<(T, TOther)>(),
                (INone, Some<TOther>) => Option.None<(T, TOther)>(),
                (INone, INone) => Option.None<(T, TOther)>(),
                _ => throw new InvalidOperationException(),
            };
    }

    extension<T>(Task<IOption<T>> optionTask)
        where T : notnull
    {
        /// <inheritdoc cref="Zip{T, TOther}(IOption{T}, IOption{TOther})"/>
        public async Task<IOption<(T, TOther)>> Zip<TOther>(IOption<TOther> other)
            where TOther : notnull
        {
            var option = await optionTask;

            return option.Zip(other);
        }
    }

    extension<T>(ValueTask<IOption<T>> optionTask)
        where T : notnull
    {
        /// <inheritdoc cref="Zip{T, TOther}(IOption{T}, IOption{TOther})"/>
        public async ValueTask<IOption<(T, TOther)>> Zip<TOther>(IOption<TOther> other)
            where TOther : notnull
        {
            var option = await optionTask;

            return option.Zip(other);
        }
    }
}
