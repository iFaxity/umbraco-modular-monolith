namespace UmbracoMonolith.Monads;

/// <summary>
/// Represents a void-like type with a single instance, used as a type argument
/// for monadic operations that carry no value.
/// </summary>
public sealed class Unit
{
    /// <summary>
    /// The singleton instance of <see cref="Unit"/>.
    /// </summary>
    public static readonly Unit Instance = new();

    private Unit() { }
}
