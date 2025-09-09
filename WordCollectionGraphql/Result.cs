namespace WQUIAPI.WordCollectionGraphql;

public class Result<T>
{
    public string? ErrorMessage { get; }
    public T Value { get; }
    
    public Result(T result, string? errorMessage = null)
    {
        this.Value = result;
        ErrorMessage = errorMessage;
    }
    
    public static Result<T> Ok(T value) => new(value, null);
    public static Result<T> Fail(string message) => new(default, message);
}