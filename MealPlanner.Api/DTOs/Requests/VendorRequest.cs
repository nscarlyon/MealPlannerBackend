using System.ComponentModel.DataAnnotations;

namespace MealPlanner.Api.DTOs.Requests;

public record VendorRequest
{
    [StringLength(100)]
    public required string Name { get; init; }
}
