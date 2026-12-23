namespace MealPlanner.Application.Exceptions;

public class VendorNotFoundException(Guid id)
    : Exception($"Vendor with ID '{id}' was not found.");
