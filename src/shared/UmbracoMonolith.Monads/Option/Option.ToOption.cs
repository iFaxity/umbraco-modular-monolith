namespace UmbracoMonolith.Monads;

/// <summary>
/// Provides extension methods for converting nullable values and tasks to
/// <see cref="IOption{T}"/> monads.
/// </summary>
public static class OptionToOptionExtensions
{
    extension<T>(T? obj)
        where T : notnull
    {
        /// <summary>
        /// Converts a nullable value to an <see cref="IOption{T}"/> monad.
        /// </summary>
        /// <returns>
        /// An <see cref="IOption{T}"/> in <see cref="ISome{T}"/> state if the
        /// value is not null; otherwise, <see cref="INone"/>.
        /// </returns>
        public IOption<T> ToOption() => Option.From(obj);
    }

    extension<T>(Task<T?> task)
        where T : notnull
    {
        /// <summary>
        /// Asynchronously converts a task result to an <see cref="IOption{T}"/>
        /// monad.
        /// </summary>
        /// <returns>
        /// A task that yields an <see cref="IOption{T}"/> in <see cref="ISome{T}"/>
        /// state if the awaited value is not null; otherwise,
        /// <see cref="INone"/>.
        /// </returns>
        public async Task<IOption<T>> ToOption()
        {
            var obj = await task;

            return Option.From(obj);
        }
    }

    extension<T>(ValueTask<T?> task)
        where T : notnull
    {
        /// <summary>
        /// Asynchronously converts a value-task result to an <see cref="IOption{T}"/>
        /// monad.
        /// </summary>
        /// <returns>
        /// A value task that yields an <see cref="IOption{T}"/> in <see cref="ISome{T}"/>
        /// state if the awaited value is not null; otherwise,
        /// <see cref="INone"/>.
        /// </returns>
        public async ValueTask<IOption<T>> ToOption()
        {
            var obj = await task;

            return Option.From(obj);
        }
    }
}
