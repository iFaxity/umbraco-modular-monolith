namespace UmbracoMonolith.Monads;

/// <summary>
/// Marker interface for an optional value of type <typeparamref name="T"/>.
/// </summary>
/// <typeparam name="T">The type of the optional value; must be non-nullable.</typeparam>
public interface IOption<out T>
    where T : notnull { }
