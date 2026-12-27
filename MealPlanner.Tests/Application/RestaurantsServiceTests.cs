using MealPlanner.Application.Exceptions;
using MealPlanner.Application.Restaurants;
using MealPlanner.Infrastructure.Entities.Meals;
using MealPlanner.Infrastructure.Entities.Restaurants;
using MealPlanner.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

using MockQueryable.Moq;

using Moq;

using Xunit;

namespace MealPlanner.Tests.Application;

public class RestaurantsServiceTests
{
    private static readonly Guid RestaurantAId = new("1f3a2c58-7f0e-4a57-8a0d-2a7f9f3f1a01");
    private static readonly Guid RestaurantBId = new("1f3a2c58-7f0e-4a57-8a0d-2a7f9f3f1a02");
    private static readonly Guid RestaurantCId = new("1f3a2c58-7f0e-4a57-8a0d-2a7f9f3f1a03");
    private static readonly Guid MissingId = new("1f3a2c58-7f0e-4a57-8a0d-2a7f9f3f1aff");
    private readonly Mock<MealPlannerDbContext> _db;
    private readonly Mock<DbSet<Restaurant>> _mockRestaurants;
    private readonly RestaurantsService _service;

    public RestaurantsServiceTests()
    {
        List<Restaurant> restaurants = [
            new() { Id = RestaurantBId, Name = "Bistro", Cuisine = CuisineType.American },
            new()
            {
                Id = RestaurantAId, Name = "Amalfi", Description = "Seafood", Cuisine = CuisineType.Italian
            },
            new() { Id = RestaurantCId, Name = "Cantina", Cuisine = CuisineType.Mexican }
        ];

        _mockRestaurants = restaurants.BuildMockDbSet();
        _mockRestaurants.Setup(x => x.FindAsync(It.IsAny<object[]>(), It.IsAny<CancellationToken>()))
            .Returns<object[], CancellationToken>((ids, _) =>
                ValueTask.FromResult(restaurants.FirstOrDefault(r => r.Id == (Guid)ids[0])));

        _db = new Mock<MealPlannerDbContext>(new DbContextOptions<MealPlannerDbContext>());
        _db.Setup(x => x.Restaurants).Returns(_mockRestaurants.Object);
        _service = new RestaurantsService(_db.Object);
    }

    [Fact]
    public async Task GetRestaurantById_ReturnsRestaurant()
    {
        // Act
        Restaurant result = await _service.GetRestaurantById(RestaurantAId, TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(RestaurantAId, result.Id);
        Assert.Equal("Amalfi", result.Name);
    }

    [Fact]
    public async Task GetRestaurantById_NotFound_ThrowsRestaurantNotFoundException()
    {
        // Act
        RestaurantNotFoundException ex =
            await Assert.ThrowsAsync<RestaurantNotFoundException>(() =>
                _service.GetRestaurantById(MissingId, TestContext.Current.CancellationToken));

        // Assert
        Assert.Contains(MissingId.ToString(), ex.Message);
    }

    [Theory]
    [InlineData(false, 1, new[] { "Amalfi", "Bistro" })]
    [InlineData(false, 2, new[] { "Cantina" })]
    [InlineData(true, 1, new[] { "Cantina", "Bistro" })]
    public async Task GetPaginatedRestaurants_SortsAndPages(bool isDescending, int pageNumber, string[] expectedNames)
    {
        // Arrange
        RestaurantQuery query = new() { PageNumber = pageNumber, PageSize = 2, IsDescending = isDescending };

        // Act
        (List<Restaurant> restaurants, int totalCount) =
            await _service.GetPaginatedRestaurants(query, TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(expectedNames, restaurants.Select(x => x.Name));
        Assert.Equal(3, totalCount);
    }

    [Fact]
    public async Task GetPaginatedRestaurants_FiltersByTrimmedSearchTerm()
    {
        // Act
        (List<Restaurant> restaurants, int totalCount) =
            await _service.GetPaginatedRestaurants(new RestaurantQuery { SearchTerm = "  Cant " }, TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(RestaurantCId, Assert.Single(restaurants).Id);
        Assert.Equal(1, totalCount);
    }

    [Fact]
    public async Task GetPaginatedRestaurants_FiltersByCuisine()
    {
        // Act
        (List<Restaurant> restaurants, int totalCount) = await _service.GetPaginatedRestaurants(
            new RestaurantQuery { FilterByCuisineTypeList = [CuisineType.Italian] }, TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(RestaurantAId, Assert.Single(restaurants).Id);
        Assert.Equal(1, totalCount);
    }

    [Fact]
    public async Task CreateRestaurant_AddsRestaurantAndSaves()
    {
        // Arrange
        Restaurant restaurant = new() { Name = "Athena", Description = "Gyros", Cuisine = CuisineType.Greek };

        // Act
        Restaurant result = await _service.CreateRestaurant(restaurant, TestContext.Current.CancellationToken);

        // Assert
        Assert.Same(restaurant, result);
        _mockRestaurants.Verify(x => x.Add(restaurant), Times.Once);
        VerifySaved(Times.Once());
    }

    [Fact]
    public async Task UpdateRestaurant_UpdatesFieldsAndSaves()
    {
        // Arrange
        Restaurant request = new() { Name = "Athena", Description = "Gyros", Cuisine = CuisineType.Greek };

        // Act
        Restaurant result =
            await _service.UpdateRestaurant(RestaurantAId, request, TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(RestaurantAId, result.Id);
        Assert.Equal("Athena", result.Name);
        Assert.Equal("Gyros", result.Description);
        Assert.Equal(CuisineType.Greek, result.Cuisine);
        VerifySaved(Times.Once());
    }

    [Fact]
    public async Task UpdateRestaurant_NotFound_ThrowsAndDoesNotSave()
    {
        // Act
        await Assert.ThrowsAsync<RestaurantNotFoundException>(() =>
            _service.UpdateRestaurant(MissingId, new Restaurant { Name = "Athena" }, TestContext.Current.CancellationToken));

        // Assert
        VerifySaved(Times.Never());
    }

    [Fact]
    public async Task DeleteRestaurant_SoftDeletesRestaurantAndSaves()
    {
        // Arrange
        Restaurant restaurant =
            (await _mockRestaurants.Object.FindAsync([RestaurantAId], TestContext.Current.CancellationToken))!;

        // Act
        await _service.DeleteRestaurant(RestaurantAId, TestContext.Current.CancellationToken);

        // Assert
        Assert.True(restaurant.IsDeleted);
        _mockRestaurants.Verify(x => x.Remove(It.IsAny<Restaurant>()), Times.Never);
        VerifySaved(Times.Once());
    }

    [Fact]
    public async Task DeleteRestaurant_NotFound_ThrowsAndDoesNotSave()
    {
        // Act
        await Assert.ThrowsAsync<RestaurantNotFoundException>(() =>
            _service.DeleteRestaurant(MissingId, TestContext.Current.CancellationToken));

        // Assert
        _mockRestaurants.Verify(x => x.Remove(It.IsAny<Restaurant>()), Times.Never);
        VerifySaved(Times.Never());
    }

    private void VerifySaved(Times times)
    {
        _db.Verify(x => x.SaveChangesAsync(TestContext.Current.CancellationToken), times);
    }
}
