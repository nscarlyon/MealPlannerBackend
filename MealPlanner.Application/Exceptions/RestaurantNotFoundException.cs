namespace MealPlanner.Application.Exceptions;

public class RestaurantNotFoundException(Guid id)
    : Exception($"Restaurant with ID '{id}' was not found.");
