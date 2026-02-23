namespace Pastisserie.Application.DTOs.Responses;

/// <summary>
/// Response genérico para operaciones
/// </summary>
public class OperationResponse<T>
{
    public bool Success { get; set; }
    public T? Data { get; set; }
    public string? Message { get; set; }
    public List<string>? Errors { get; set; }

    public static OperationResponse<T> SuccessResult(T data, string? message = null)
    {
        return new OperationResponse<T>
        {
            Success = true,
            Data = data,
            Message = message
        };
    }

    public static OperationResponse<T> ErrorResult(string message, List<string>? errors = null)
    {
        return new OperationResponse<T>
        {
            Success = false,
            Message = message,
            Errors = errors
        };
    }
}

/// <summary>
/// Request para paginación
/// </summary>
public class PaginationRequest
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? SortBy { get; set; }
    public bool SortDescending { get; set; } = false;
}

/// <summary>
/// Response para paginación
/// </summary>
public class PagedResponse<T>
{
    public List<T> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => PageSize > 0 ? (int)Math.Ceiling((double)TotalCount / PageSize) : 0;
    public bool HasPrevious => PageNumber > 1;
    public bool HasNext => PageNumber < TotalPages;
}
