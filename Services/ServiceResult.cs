namespace _8_практическая_работа.Services;
public record ServiceResult<T>(bool Success, T? Value, string? Error = null, int StatusCode = 200)
{
    public static ServiceResult<T> Ok(T value) => new(true, value);
    public static ServiceResult<T> Fail(string error, int status = 404) => new(false, default, error, status);
}
public record PagedResult<T>(IReadOnlyList<T> Items, int TotalCount);
