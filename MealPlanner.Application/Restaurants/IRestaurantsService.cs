using MealPlanner.Infrastructure.Entities.Restaurants;

namespace MealPlanner.Application.Restaurants;

public interface IRestaurantsService
{
    Task<Restaurant> GetRestaurantById(Guid id);
    Task<(List<Restaurant> Restaurants, int TotalCount)> GetPaginatedRestaurants(RestaurantQuery query);
    Task<Restaurant> CreateRestaurant(Restaurant restaurant);
    Task<Restaurant> UpdateRestaurant(Guid id, Restaurant request);
    Task DeleteRestaurant(Guid id);
}
