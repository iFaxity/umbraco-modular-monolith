# Monads

_Yet another functional library for C#_

A C# implementation of functional monads for railway-oriented programming.

## Table of Contents

- Getting Started
- Introduction to Monads
- Library Overview
- Result Monad
  - Complete API Reference
- IOption&lt;T&gt; Monad
  - Complete API Reference
- Pattern Matching with Switch Expressions
- Working with Collections
- Error Types and Management
- Async Programming with Monads

## Getting Started

### Your First Result Example

```csharp
using UmbracoMonolith.Monads;

public IResult<decimal> CalculateDiscount(int quantity, decimal unitPrice)
{
    return Result.Ensure(quantity > 0, () => new DomainError("INVALID_QTY", "Quantity must be positive"))
        .Map(() => quantity * unitPrice * 0.1m);
}

// Usage
var discount = CalculateDiscount(5, 100m);
var message = discount switch
{
    ISuccess<decimal> s => $"Discount: ${s.Value}",
    IFailure f => $"Error: {f.Error.Message}",
};
```

### Your First Option Example

```csharp
using UmbracoMonolith.Monads;

public IOption<string> ExtractUserEmail(Dictionary<string, string> userData)
{
    return userData.TryGetValue("email", out var email)
        ? Option.Some(email)
        : Option.None<string>();
}

// Usage
var emails = new Dictionary<string, string> { { "email", "user@example.com" } };
var email = ExtractUserEmail(emails);

var message = email switch
{
    ISome<string> some => $"Email: {some.Value}",
    INone => "Email not found",
};
```

## Introduction to Monads

Monads are a design pattern from functional programming that help you handle computations that might fail or return optional values in a clean, composable way.

**IResult**: Models operations that can fail, carrying either a success value or an `IError`.

**IOption&lt;T&gt;**: Models optional values, carrying either a value (`ISome<T>`) or nothing (`INone`).

## Library Overview

- **`IResult` / `IResult<T>` monads**: For operations that can fail with an `IError`
- **`IOption<T>` monad**: For optional values
- **`IError` hierarchy**: Built-in error types for common scenarios
- **Collection extensions**: Batch operations on `IEnumerable<IResult<T>>` and `IEnumerable<IOption<T>>`
- **Full async support**: All operations support async/await patterns
- **Pattern matching**: Work directly with `ISuccess<T>`, `IFailure`, `ISome<T>`, and `INone` in switch expressions

---

## Result Monad

`IResult` represents the outcome of an operation with no return value. `IResult<T>` carries a success value of type `T`.

### Creating Results

```csharp
// Success
IResult ok = Result.Success();
IResult<int> okWithValue = Result.Success(42);

// Failure
IResult fail = Result.Failure(new DomainError("ERR", "Something went wrong"));
IResult<int> failWithValue = Result.Failure(new DomainError("ERR", "Something went wrong"));

// Explicit construction required — no implicit conversions
IResult<int> explicitResult = Result.Success(42);

// From a boolean condition (lazy error factory)
IResult fromCondition = Result.Ensure(age >= 18, () => new DomainError("AGE", "Must be 18+"));

// From a predicate function (lazy condition and lazy error)
IResult fromPredicate = Result.Ensure(() => age >= 18, () => new DomainError("AGE", "Must be 18+"));

// From an async predicate
IResult fromAsync = await Result.EnsureAsync(async () => await CheckEligibilityAsync(), () => new DomainError("AGE", "Must be 18+"));

// Try/catch wrapper — catches exceptions and returns RuntimeError on failure
IResult safe = Result.Execute(() => riskyOperation());
IResult<string> safeWithValue = Result.Execute(() => riskyOperation());

// Try/catch with cancellation token support
IResult safeWithCt = await Result.Execute(async ct => await riskyAsync(ct), cancellationToken);

// Combine multiple Results — returns Success if all succeed, or AggregateError failure
IResult combined = Result.Combine(result1, result2, result3);
IResult combinedFromSeq = Result.Combine(new[] { result1, result2 });
```

### Complete Result&lt;T&gt; API Reference

#### Map&lt;TValue&gt;(Func&lt;T, TValue&gt; map)
Transforms the success value; propagates failure.

```csharp
IResult<int> result = Result.Success(42);
IResult<int> doubled = result.Map(x => x * 2); // Success(84)
```

#### MapError(Func&lt;IError, IError&gt; map)
Transforms the error on failure; leaves success untouched.

```csharp
IResult<int> result = Result.Failure(new DomainError("ERR", "Original"));
IResult<int> mapped = result.MapError(e => new DomainError("WRAPPED", $"Wrapped: {e.Message}"));
```

#### MapError(IError error)
Replaces the error with a constant error.

```csharp
IResult<int> mapped = result.MapError(new DomainError("NEW", "New error"));
```

#### AndThen&lt;TValue&gt;(Func&lt;T, IResult&lt;TValue&gt;&gt; functor)
Chains operations that return `IResult<TValue>` (monadic bind).

```csharp
IResult<int> result = Result.Success(42);
IResult<string> chained = result.AndThen(x => x > 0
    ? Result.Success($"positive: {x}")
    : Result.Failure(new DomainError("NEG", "Must be positive")));
```

#### AndThen(Func&lt;T, IResult&gt; functor)
Chains to a valueless `IResult`.

```csharp
IResult<int> result = Result.Success(42);
IResult validated = result.AndThen(x => Result.Ensure(x > 0, () => new DomainError("NEG", "Negative")));
```

#### And&lt;TValue&gt;(IResult&lt;TValue&gt; other)
Returns `other` if this result is successful; otherwise propagates the current failure.

```csharp
IResult result = Result.Success();
IResult<int> next = result.And(Result.Success(42)); // Success(42)

IResult failed = Result.Failure(new DomainError("ERR", "Error"));
IResult<int> propagated = failed.And(Result.Success(42)); // Failure
```

#### Zip&lt;TOther&gt;(IResult&lt;TOther&gt; other)
Combines this result with another into a tuple if both succeed. If either fails, returns a failure. If both fail, the errors are collected into an `AggregateError`.

```csharp
IResult<int> a = Result.Success(1);
IResult<string> b = Result.Success("x");
IResult<(int, string)> zipped = a.Zip(b); // Success((1, "x"))

IResult<int> fail = Result.Failure(new DomainError("ERR", "Error"));
IResult<(int, string)> zipped = fail.Zip(b); // Failure
```

#### Or(IResult&lt;T&gt; other)
Returns this result if successful; otherwise returns `other`.

```csharp
IResult<int> failure = Result.Failure(new DomainError("ERR", "Error"));
IResult<int> fallback = failure.Or(Result.Success(0)); // Success(0)
```

#### OrElse(Func&lt;IResult&lt;T&gt;&gt; functor)
Returns this result if successful; otherwise calls the functor.

```csharp
IResult<int> fallback = failure.OrElse(() => Result.Success(0));
```

#### OrElse(Func&lt;IError, IResult&lt;T&gt;&gt; functor)
Returns this result if successful; otherwise calls the functor with the error.

```csharp
IResult<int> fallback = failure.OrElse(e =>
    e.Code == "E001" ? Result.Success(100) : Result.Success(0));
```

#### RecoverWith(T newValue)
Converts a failure to a success with a constant value.

```csharp
IResult<int> recovered = failure.RecoverWith(0); // Success(0)
```

#### RecoverWith(Func&lt;T&gt; mapValue)
Converts a failure to a success by calling a factory.

```csharp
IResult<int> recovered = failure.RecoverWith(() => GetDefaultValue());
```

#### RecoverWith(Func&lt;IError, T&gt; mapValue)
Converts a failure to a success using the error.

```csharp
IResult<int> recovered = failure.RecoverWith(e => e.Code == "E001" ? 100 : 0);
```

#### Ensure(Func&lt;T, bool&gt; predicate, IError error)
Fails with the given error if the success value does not satisfy the predicate.

```csharp
IResult<int> result = Result.Success(42);
IResult<int> validated = result.Ensure(x => x > 0, new DomainError("NEG", "Must be positive"));
```

#### Ensure(Func&lt;T, bool&gt; predicate, Func&lt;T, IError&gt; mapError)
Fails with an error derived from the value if the predicate fails.

```csharp
IResult<int> validated = result.Ensure(
    x => x > 0,
    x => new DomainError("NEG", $"{x} is not positive"));
```

#### IfSuccess(Action action)
Executes an action if successful; returns the result unchanged.

```csharp
result.IfSuccess(() => Console.WriteLine("Success!"));
```

#### IfSuccess(Action&lt;T&gt; action)
Executes an action with the success value; returns the result unchanged.

```csharp
result.IfSuccess(x => Console.WriteLine($"Value: {x}"));
```

#### IfFailure(Action action)
Executes an action if failed; returns the result unchanged.

```csharp
result.IfFailure(() => Console.WriteLine("Failed!"));
```

#### IfFailure(Action&lt;IError&gt; action)
Executes an action with the error if failed; returns the result unchanged.

```csharp
result.IfFailure(e => Console.WriteLine($"Error: {e.Message}"));
```

#### Tap(Action action)
Executes an unconditional side-effect and returns the result unchanged.

```csharp
var result = Result.Success(42)
    .Tap(() => Console.WriteLine("Processing..."))
    .Map(x => x * 2);
```

#### Tap(Action&lt;IResult&lt;T&gt;&gt; action)
Executes a side-effect that receives the full result; returns the result unchanged.

```csharp
var result = Result.Success(42)
    .Tap(r => logger.LogDebug("Result: {Result}", r));
```

#### UnwrapOr(T? defaultValue)
Extracts the success value, or returns the default if failed.

```csharp
IResult<int> result = Result.Success(42);
int value = result.UnwrapOr(0); // 42

IResult<int> failure = Result.Failure(new DomainError("ERR", "Error"));
int fallback = failure.UnwrapOr(0); // 0
```

#### UnwrapOrElse(Func&lt;T&gt; factory)
Extracts the success value, or calls the factory if failed.

```csharp
int value = failure.UnwrapOrElse(() => GetDefaultValue());
```

#### UnwrapOrElse(Func&lt;IError, T&gt; factory)
Extracts the success value, or calls the factory with the error if failed.

```csharp
int value = failure.UnwrapOrElse(e => e.Code == "E001" ? 100 : 0);
```

#### ToOption()
Converts to `Option<T>`, discarding the error on failure.

```csharp
IOption<string> option = result.ToOption(); // Some(value) or None
```

#### SelectValues() (on IEnumerable&lt;IResult&lt;T&gt;&gt;)
Extracts all success values, discarding failures.

```csharp
var results = new IResult<string>[] {
    Result.Success("file1.txt"),
    Result.Failure(new DomainError("ERR", "Access denied")),
    Result.Success("file3.txt"),
};

IEnumerable<string> files = results.SelectValues(); // ["file1.txt", "file3.txt"]
```

#### SelectErrors() (on IEnumerable&lt;IResult&gt;)
Extracts all errors, discarding successes.

```csharp
var results = new IResult[] {
    Result.Success(),
    Result.Failure(new DomainError("ERR1", "Error 1")),
    Result.Failure(new DomainError("ERR2", "Error 2")),
};

IEnumerable<IError> errors = results.SelectErrors();
```

---

## IOption&lt;T&gt; Monad

`IOption<T>` represents a value that may or may not be present. It is either `ISome<T>` (carrying a value) or `INone`.

### Creating Options

```csharp
// Some
IOption<string> some = Option.Some("hello");
// Explicit construction required — no implicit conversions
IOption<string> explicitOption = Option.Some("hello");

// None
IOption<string> none = Option.None<string>();

// From a nullable value
IOption<string> fromNullable = Option.From(maybeNull); // None if null, Some otherwise

// From a factory function
IOption<string> fromFactory = Option.From(() => maybeNull);

// From a nullable via extension
IOption<string> fromExtension = maybeNull.ToOption();
```

### Complete Option&lt;T&gt; API Reference

#### Map&lt;TResult&gt;(Func&lt;T, TResult?&gt; map)
Transforms the value if present; propagates `None`.

```csharp
IOption<string> option = Option.Some("hello");
IOption<string> mapped = option.Map(s => s.ToUpper()); // Some("HELLO")
```

#### AndThen&lt;TResult&gt;(Func&lt;T, IOption&lt;TResult&gt;&gt; functor)
Chains operations that return `IOption<TResult>` (monadic bind).

```csharp
IOption<string> option = Option.Some("42");
IOption<int> chained = option.AndThen(s =>
    int.TryParse(s, out var n) ? Option.Some(n) : Option.None<int>());
```

#### And&lt;TResult&gt;(IOption&lt;TResult&gt; other)
Returns `other` if this option is `Some`; otherwise returns `None`.

```csharp
IOption<string> some = Option.Some("hello");
IOption<int> result = some.And(Option.Some(42)); // Some(42)

IOption<string> none = Option.None<string>();
IOption<int> result = none.And(Option.Some(42)); // None
```

#### Zip&lt;TOther&gt;(IOption&lt;TOther&gt; other)
Combines this option with another into a tuple if both are `Some`; otherwise returns `None`.

```csharp
IOption<int> a = Option.Some(1);
IOption<string> b = Option.Some("x");
IOption<(int, string)> zipped = a.Zip(b); // Some((1, "x"))

IOption<int> none = Option.None<int>();
IOption<(int, string)> zipped = none.Zip(b); // None
```

#### Or(IOption&lt;T&gt; other)
Returns this option if `Some`; otherwise returns `other`.

```csharp
IOption<string> none = Option.None<string>();
IOption<string> result = none.Or(Option.Some("default")); // Some("default")
```

#### OrElse(Func&lt;IOption&lt;T&gt;&gt; functor)
Returns this option if `Some`; otherwise calls the functor.

```csharp
IOption<string> result = none.OrElse(() => Option.Some("default"));
```

#### WithDefault(T value)
Returns this option if `Some`; otherwise wraps the value in `Some`.

```csharp
IOption<string> result = none.WithDefault("default"); // Some("default")
```

#### WithDefault(Func&lt;T&gt; selector)
Returns this option if `Some`; otherwise lazily produces a `Some`.

```csharp
IOption<string> result = none.WithDefault(() => ComputeDefault());
```

#### Ensure(Func&lt;T, bool&gt; predicate)
Returns `None` if the predicate fails; otherwise returns this option unchanged.

```csharp
IOption<int> option = Option.Some(42);
IOption<int> valid = option.Ensure(x => x > 0); // Some(42)
IOption<int> invalid = option.Ensure(x => x < 0); // None
```

#### IfSome(Action&lt;T&gt; action)
Executes an action with the value if present; returns the option unchanged.

```csharp
option.IfSome(s => Console.WriteLine($"Value: {s}"));
```

#### IfSome(Action action)
Executes a parameterless action if present; returns the option unchanged.

```csharp
option.IfSome(() => Console.WriteLine("Has value"));
```

#### IfNone(Action action)
Executes an action if `None`; returns the option unchanged.

```csharp
option.IfNone(() => Console.WriteLine("No value"));
```

#### Tap(Action action)
Executes an unconditional side-effect and returns the option unchanged.

```csharp
var option = Option.Some(42)
    .Tap(() => Console.WriteLine("Processing..."))
    .Map(x => x * 2);
```

#### Tap(Action&lt;IOption&lt;T&gt;&gt; action)
Executes a side-effect that receives the full option; returns the option unchanged.

```csharp
var option = Option.Some(42)
    .Tap(o => logger.LogDebug("Option: {Option}", o));
```

#### UnwrapOr(T? defaultValue)
Extracts the value if `Some`; returns the default if `None`.

```csharp
IOption<string> none = Option.None<string>();
string value = none.UnwrapOr("default"); // "default"

IOption<string> some = Option.Some("hello");
string value = some.UnwrapOr("default"); // "hello"
```

#### UnwrapOrElse(Func&lt;T&gt; factory)
Extracts the value if `Some`; calls the factory if `None`.

```csharp
string value = none.UnwrapOrElse(() => ComputeDefault());
```

#### ToResult()
Converts to `IResult<T>`, using `OptionNoneError` as the failure error.

```csharp
IResult<string> result = option.ToResult();
```

#### ToResult(IError error)
Converts to `IResult<T>`, using the supplied error on `None`.

```csharp
IResult<string> result = option.ToResult(new DomainError("MISSING", "Value required"));
```

#### SelectValues() (on IEnumerable&lt;IOption&lt;T&gt;&gt;)
Extracts all `Some` values, discarding `None` elements.

```csharp
var options = new IOption<int>[] { Option.Some(1), Option.None<int>(), Option.Some(3) };
IEnumerable<int> values = options.SelectValues(); // [1, 3]
```

---

## Pattern Matching with Switch Expressions

Since `IResult`, `IResult<T>`, and `IOption<T>` are interface-based monad types, you match directly on `ISuccess`, `ISuccess<T>`, `IFailure`, `ISome<T>`, and `INone`:

### Matching Results

```csharp
IResult<int> result = Result.Success(42);

var message = result switch
{
    ISuccess<int> s => $"Success: {s.Value}",
    IFailure f => $"Error: {f.Error.Message}",
};
```

#### Matching with Guards

```csharp
IResult<int> result = Result.Success(100);

var label = result switch
{
    ISuccess<int> s when s.Value > 50 => "Large",
    ISuccess<int> s when s.Value > 0 => "Small",
    ISuccess<int> => "Zero or negative",
    IFailure f => $"Failed: {f.Error.Code}",
};
```

#### Matching Specific Error Types

```csharp
var response = result switch
{
    ISuccess<int> s => $"ok: {s.Value}",
    Failure { Error: DomainError d } => $"domain error: {d.Code}",
    Failure { Error: RuntimeError r } => $"runtime error: {r.Exception.Message}",
    IFailure f => $"error: {f.Error.Message}",
};
```

### Matching Options

```csharp
IOption<string> option = Option.Some("hello");

var message = option switch
{
    ISome<string> some => $"Value: {some.Value}",
    INone => "No value",
};
```

#### Matching with Guards

```csharp
IOption<int> age = Option.Some(25);

var category = age switch
{
    ISome<int> { Value: >= 18 } => "Adult",
    ISome<int> { Value: >= 13 } => "Teen",
    ISome<int> => "Child",
    INone => "Unknown",
};
```

---

## Working with Collections

### IEnumerable&lt;IResult&lt;T&gt;&gt; Extensions

```csharp
var results = new IResult<int>[] {
    Result.Success(10),
    Result.Success(20),
    Result.Failure(new DomainError("ERR", "Invalid")),
    Result.Success(30),
};

// Extract successful values
var values = results.SelectValues(); // [10, 20, 30]

// Extract errors
var errors = results.SelectErrors(); // [DomainError]
```

### IEnumerable&lt;IOption&lt;T&gt;&gt; Extensions

```csharp
var options = new IOption<int>[] {
    Option.Some(10),
    Option.None<int>(),
    Option.Some(20),
    Option.None<int>(),
};

// Extract values (None discarded)
var values = options.SelectValues(); // [10, 20]
```

---

## Error Types and Management

### Built-in Error Types

#### DomainError
Sealed record for application-level errors. Identified by a `Code` string.

```csharp
var error = new DomainError("INVALID_INPUT", "Input was not valid");
IResult<string> result = Result.Failure(error);
```

#### RuntimeError
Wraps an `Exception` caught during execution.

```csharp
IResult<string> safe = Result.Execute(() => riskyOperation());
// On exception, wraps it as: Result.Failure(new RuntimeError(ex))
```

#### AggregateError
Combines multiple errors.

```csharp
var errors = new IError[] {
    new DomainError("V001", "Name is required"),
    new DomainError("V002", "Email is invalid"),
};
var aggregate = new AggregateError(errors);
```

#### OptionNoneError
Produced by `IOption<T>.ToResult()` when the option is `None`.

### Custom Error Types

Implement `IError` directly:

```csharp
public record ValidationError(string Field, string Message) : IError
{
    public string Code => $"VALIDATION_{Field.ToUpper()}";
    public string Message { get; } = Message;
}

// Usage
IResult<int> result = Result.Failure(new ValidationError("Age", "Must be 18+"));
```

---

## Async Programming with Monads

All operations support async/await. Extension methods are provided for both `Task<IResult<T>>` and `Task<IOption<T>>` receivers so chains can be written without intermediate `await`s.

### Async Result Operations

```csharp
// Async Map
IResult<string> result = await Result.Execute(async () => await File.ReadAllTextAsync("data.json"));

// Async chain
IResult<User> user = await Result.Execute(() => GetUserId())
    .AndThen(async id => await FetchUserAsync(id));

// Async side effects
await Result.Success(42)
    .IfSuccess(async x => await LogToServerAsync($"Value: {x}"))
    .IfFailure(async e => await AlertAdminAsync(e));

// Async recover
IResult<int> recovered = await Result.Failure(new DomainError("ERR", "Error"))
    .RecoverWith(async () => await GetCachedValueAsync());

// Async tap
await Result.Success(42)
    .Tap(async () => await TrackEventAsync("processed"));
```

### Async Option Operations

```csharp
// Async Map
IOption<string> name = await Option.Some("userId")
    .Map(async id => await FetchUserNameAsync(id));

// Async bind
IOption<User> user = await Option.Some("email")
    .AndThen(async email => await LookupUserByEmailAsync(email));

// Async side effects
await Option.Some(42)
    .IfSome(async x => await ProcessValueAsync(x))
    .IfNone(async () => await HandleMissingAsync());
```

---

**License**: MIT

**Inspiration**: This library was inspired by [Bogoware.Monads](https://www.nuget.org/packages/Bogoware.Monads/).
