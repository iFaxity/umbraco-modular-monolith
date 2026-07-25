using System.Diagnostics.CodeAnalysis;

namespace UmbracoMonolith.Monads;

/// <summary>
/// Static factory class for creating <see cref="IOption{T}"/> instances.
/// </summary>
[SuppressMessage(
    "Microsoft.Naming",
    "CA1716:IdentifiersShouldNotMatchKeywords",
    Justification = "Option is the canonical monad name; renaming would be a breaking API change."
)]
public static class Option
{
    /// <summary>Returns a <see cref="IOption{T}"/> in the some state carrying the given value.</summary>
    /// <typeparam name="T">The type of the value; must be non-nullable.</typeparam>
    /// <param name="value">The value to wrap.</param>
    public static IOption<T> Some<T>(T value)
        where T : notnull
    {
        ArgumentNullException.ThrowIfNull(value);

        return new Some<T>(value);
    }

    /// <summary>
    /// Returns a <see cref="IOption{T}"/> in the some state carrying the value from the given
    /// <see cref="IOption{T}"/>. Throws <see cref="OptionNoneException"/> if the maybe  is INone.
    /// </summary>
    /// <typeparam name="T">The type of the value; must be non-nullable.</typeparam>
    /// <param name="maybe">The maybe whose value to extract.</param>
    public static IOption<T> Some<T>(IOption<T> maybe)
        where T : notnull
    {
        if (maybe is INone)
            throw new OptionNoneException();

        return new Some<T>(((ISome<T>)maybe).Value);
    }

    /// <summary>
    /// Returns a <see cref="IOption{T}"/> in the some state carrying the value from the factory;
    /// throws <see cref="OptionNoneException"/> if the factory returns null.
    /// </summary>
    /// <typeparam name="T">The type of the value; must be non-nullable.</typeparam>
    /// <param name="map">A function that produces a value.</param>
    public static IOption<T> Some<T>(Func<T?> map)
        where T : notnull => new Some<T>(map() ?? throw new OptionNoneException());

    /// <summary>Returns a <see cref="IOption{T}"/> in the none state.</summary>
    /// <typeparam name="T">The type of the absent value; must be non-nullable.</typeparam>
    public static IOption<T> None<T>()
        where T : notnull => Monads.None<T>.Instance;

    /// <summary>
    /// Creates a <see cref="IOption{T}"/> from a nullable value; returns
    /// <see cref="None{T}"/> when the value is null.
    /// </summary>
    /// <typeparam name="T">The type of the value; must be non-nullable.</typeparam>
    /// <param name="value">The nullable value to wrap.</param>
    /// <returns>
    /// A <see cref="ISome{T}"/> containing the value if non-null; otherwise
    /// <see cref="None{T}"/>.
    /// </returns>
    public static IOption<T> From<T>(T? value)
        where T : notnull => value is null ? None<T>() : new Some<T>(value);

    /// <summary>
    /// Creates a <see cref="IOption{T}"/> from an existing maybe; returns it unchanged.
    /// </summary>
    /// <typeparam name="T">The type of the value; must be non-nullable.</typeparam>
    /// <param name="maybe">The maybe to return.</param>
    public static IOption<T> From<T>(IOption<T> maybe)
        where T : notnull => maybe;

    /// <summary>
    /// Creates a <see cref="IOption{T}"/> by invoking the factory function;
    /// returns <see cref="None{T}"/> if the function returns null.
    /// </summary>
    /// <typeparam name="T">The type of the value; must be non-nullable.</typeparam>
    /// <param name="map">A function that produces a nullable value.</param>
    /// <returns>
    /// A <see cref="ISome{T}"/> containing the returned value if non-null;
    /// otherwise <see cref="None{T}"/>.
    /// </returns>
    public static IOption<T> From<T>(Func<T?> map)
        where T : notnull => From(map());
}
