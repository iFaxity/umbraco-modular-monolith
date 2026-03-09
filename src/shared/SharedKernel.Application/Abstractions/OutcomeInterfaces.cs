namespace SharedKernel.Application;

public interface IError
{
    string Code { get; }
    string Message { get; }
}

public interface IResult
{
    bool IsSuccess { get; }
    bool IsFailure { get; }
}

public interface IResult<out T> : IResult
    where T : notnull
{
}

public interface ISuccess : IResult
{
}

public interface ISuccess<out T> : IResult<T>
    where T : notnull
{
    T Value { get; }
}

public interface IFailure : IResult
{
    IError Error { get; }
}

public interface IFailure<out T> : IFailure, IResult<T>
    where T : notnull
{
}

public interface IMaybe
{
    bool IsSome { get; }
    bool IsNone { get; }
}

public interface IMaybe<out T> : IMaybe
    where T : notnull
{
}

public interface ISome<out T> : IMaybe<T>
    where T : notnull
{
    T Value { get; }
}

public interface INone : IMaybe
{
}
