namespace MealPlanner.Api.DTOs.Responses;

public record PaginatedVendorResponse
{
    public required List<VendorResponse> Vendors { get; init; }

    public int PageNumber { get; init; }

    public int PageSize { get; init; }

    public int TotalPages { get; init; }

    public int TotalCount { get; init; }

    public string? SearchTerm { get; init; }

    public bool IsDescending { get; init; }
}
