using ImportCostPro.Application.Common;

namespace ImportCostPro.Application.Common;

public class GenericResult<T> : Result
{
    public T? Value { get; }

    private GenericResult(bool isSuccess, T? value, string errorMessage) : base(isSuccess, errorMessage)
    {
        Value = value;
    }

    public static GenericResult<T> Success(T value) => new GenericResult<T>(true, value, string.Empty);
    public static new GenericResult<T> Failure(string errorMessage) => new GenericResult<T>(false, default, errorMessage);
}