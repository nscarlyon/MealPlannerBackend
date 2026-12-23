using System.ComponentModel.DataAnnotations;

namespace MealPlanner.Api.DTOs.Requests;

public record PaginatedVendorRequest
{
    [Range(1, int.MaxValue)]
    public int PageNumber { get; init; } = 1;

    [AllowedValues(10, 20, 50, 100)]
    public int PageSize { get; init; } = 10;

    public string? SearchTerm { get; init; }

    public bool IsDescending { get; init; } = true;
}
