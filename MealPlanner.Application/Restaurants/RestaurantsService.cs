using MealPlanner.Application.Exceptions;
using MealPlanner.Infrastructure.Entities.Restaurants;
using MealPlanner.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace MealPlanner.Application.Restaurants;

public class RestaurantsService(MealPlannerDbContext context) : IRestaurantsService
{
    public async Task<Restaurant> GetRestaurantById(Guid id, CancellationToken cancellationToken)
    {
        Restaurant? restaurant = await context.Restaurants
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return restaurant ?? throw new RestaurantNotFoundException(id);
    }

    public async Task<(List<Restaurant> Restaurants, int TotalCount)> GetPaginatedRestaurants(
        RestaurantQuery query,
        CancellationToken cancellationToken)
    {
        IQueryable<Restaurant> restaurants = context.Restaurants.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query.SearchTerm))
        {
            string term = query.SearchTerm.Trim();
            restaurants = restaurants.Where(x => x.Name.Contains(term));
        }

        if (query.FilterByCuisineTypeList.Count != 0)
        {
            restaurants = restaurants.Where(x => query.FilterByCuisineTypeList.Contains(x.Cuisine));
        }

        restaurants = query.IsDescending
            ? restaurants.OrderByDescending(x => x.Name).ThenBy(x => x.Id)
            : restaurants.OrderBy(x => x.Name).ThenBy(x => x.Id);

        int totalCount = await restaurants.CountAsync(cancellationToken);
        List<Restaurant> page = await restaurants
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(cancellationToken);

        return (page, totalCount);
    }

    public async Task<Restaurant> CreateRestaurant(Restaurant restaurant, CancellationToken cancellationToken)
    {
        context.Restaurants.Add(restaurant);
        await context.SaveChangesAsync(cancellationToken);

        return restaurant;
    }

    public async Task<Restaurant> UpdateRestaurant(Guid id, Restaurant request, CancellationToken cancellationToken)
    {
        Restaurant? restaurant = await context.Restaurants.FindAsync([id], cancellationToken);
        if (restaurant == null)
        {
            throw new RestaurantNotFoundException(id);
        }

        restaurant.Name = request.Name;
        restaurant.Description = request.Description;
        restaurant.Cuisine = request.Cuisine;

        await context.SaveChangesAsync(cancellationToken);

        return restaurant;
    }

    public async Task DeleteRestaurant(Guid id, CancellationToken cancellationToken)
    {
        Restaurant? restaurant = await context.Restaurants.FindAsync([id], cancellationToken);
        if (restaurant == null)
        {
            throw new RestaurantNotFoundException(id);
        }

        context.Restaurants.Remove(restaurant);
        await context.SaveChangesAsync(cancellationToken);
    }
}
