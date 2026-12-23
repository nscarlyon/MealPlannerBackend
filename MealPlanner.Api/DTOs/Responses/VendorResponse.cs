namespace MealPlanner.Api.DTOs.Responses;

public record VendorResponse
{
    public required Guid Id { get; init; }

    public required string Name { get; init; }
}
