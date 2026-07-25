namespace UmbracoMonolith.Monads;

/// <summary>
/// Exception thrown when attempting to access the value of a <see cref="INone"/> option.
/// </summary>
public class OptionNoneException() : InvalidOperationException(ERROR_MESSAGE)
{
    private const string ERROR_MESSAGE = "The value of a None Option can not be accessed.";
}
