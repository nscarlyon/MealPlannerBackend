using MealPlanner.Infrastructure.Entities.Restaurants;

namespace MealPlanner.Application.Restaurants;

public interface IRestaurantsService
{
    Task<Restaurant> GetRestaurantById(Guid id, CancellationToken cancellationToken);
    Task<(List<Restaurant> Restaurants, int TotalCount)> GetPaginatedRestaurants(
        RestaurantQuery query,
        CancellationToken cancellationToken);
    Task<Restaurant> CreateRestaurant(Restaurant restaurant, CancellationToken cancellationToken);
    Task<Restaurant> UpdateRestaurant(Guid id, Restaurant request, CancellationToken cancellationToken);
    Task DeleteRestaurant(Guid id, CancellationToken cancellationToken);
}
