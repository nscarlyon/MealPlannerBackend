using MealPlanner.Api.DTOs.Mappings;
using MealPlanner.Api.DTOs.Requests;
using MealPlanner.Api.DTOs.Responses;
using MealPlanner.Infrastructure.Entities.Meals;

using Xunit;

namespace MealPlanner.Tests.Api;

public class MealsMapperTests
{
    [Fact]
    public void ToEntity_MapsAllFieldsAndIngredients()
    {
        // Arrange
        Guid id = Guid.NewGuid();
        Guid ingredientId = Guid.NewGuid();
        MealRequest request = new()
        {
            Id = id,
            Name = "Spaghetti Bolognese",
            Description = "Classic pasta dish",
            NumberOfServings = 4,
            Type = MealType.Dinner,
            Cuisine = CuisineType.Italian,
            Ingredients =
            [
                new MealIngredientResponse
                {
                    IngredientId = ingredientId,
                    Name = "Minced Beef",
                    Quantity = 500,
                    Unit = UnitOfMeasurement.Gram
                }
            ]
        };

        // Act
        Meal entity = request.ToEntity();

        // Assert
        Assert.Equal(id, entity.Id);
        Assert.Equal("Spaghetti Bolognese", entity.Name);
        Assert.Equal("Classic pasta dish", entity.Description);
        Assert.Equal(4, entity.NumberOfServings);
        Assert.Equal(MealType.Dinner, entity.Type);
        Assert.Equal(CuisineType.Italian, entity.Cuisine);
        MealIngredient ingredient = Assert.Single(entity.Ingredients);
        Assert.Equal(ingredientId, ingredient.Ingredient.Id);
        Assert.Equal("Minced Beef", ingredient.Ingredient.Name);
        Assert.Equal(500, ingredient.Quantity);
        Assert.Equal(UnitOfMeasurement.Gram, ingredient.Unit);
    }

    [Fact]
    public void ToResponse_MapsAllFieldsAndIngredients()
    {
        // Arrange
        Guid id = Guid.NewGuid();
        Guid ingredientId = Guid.NewGuid();
        Meal entity = new()
        {
            Id = id,
            Name = "Spaghetti Bolognese",
            Description = "Classic pasta dish",
            NumberOfServings = 4,
            Type = MealType.Dinner,
            Cuisine = CuisineType.Italian,
            Ingredients =
            [
                new MealIngredient
                {
                    Quantity = 500,
                    Unit = UnitOfMeasurement.Gram,
                    Ingredient = new Ingredient
                    {
                        Id = ingredientId,
                        Name = "Minced Beef"
                    }
                }
            ]
        };

        // Act
        MealResponse response = entity.FromEntity();

        // Assert
        Assert.Equal(id, response.Id);
        Assert.Equal("Spaghetti Bolognese", response.Name);
        Assert.Equal("Classic pasta dish", response.Description);
        Assert.Equal(4, response.NumberOfServings);
        Assert.Equal(MealType.Dinner, response.Type);
        Assert.Equal(CuisineType.Italian, response.Cuisine);
        MealIngredientResponse ingredient = Assert.Single(response.Ingredients);
        Assert.Equal(ingredientId, ingredient.IngredientId);
        Assert.Equal("Minced Beef", ingredient.Name);
        Assert.Equal(500, ingredient.Quantity);
        Assert.Equal(UnitOfMeasurement.Gram, ingredient.Unit);
    }

    [Fact]
    public void FromEntity_CallsToResponse()
    {
        // Arrange
        Guid id = Guid.NewGuid();
        Meal entity = new()
        {
            Id = id,
            Name = "Pancakes",
            Description = "Fluffy pancakes",
            NumberOfServings = 2,
            Type = MealType.Breakfast,
            Cuisine = CuisineType.American
        };

        // Act
        MealResponse response = entity.FromEntity();

        // Assert
        Assert.Equal(id, response.Id);
        Assert.Equal("Pancakes", response.Name);
    }

    [Fact]
    public void ToPaginatedResponse_CalculatesPaginationAndMapsItems()
    {
        // Arrange
        List<Meal> meals =
        [
            new Meal
            {
                Id = Guid.NewGuid(),
                Name = "Tacos",
                Type = MealType.Lunch,
                Cuisine = CuisineType.Mexican
            }
        ];
        PaginatedMealRequest query = new()
        {
            PageNumber = 2,
            PageSize = 5,
            SearchTerm = "Tacos",
            IsDescending = false,
            FilterByMealTypeList = [MealType.Lunch],
            FilterByCuisineTypeList = [CuisineType.Mexican]
        };

        // Act
        PaginatedMealResponse response = MealsMapper.ToPaginatedResponse(meals, query, 12);

        // Assert
        Assert.Equal(12, response.TotalCount);
        Assert.Equal(3, response.TotalPages); // 12 / 5 = 2.4 -> 3
        Assert.Equal(2, response.PageNumber);
        Assert.Equal(5, response.PageSize);
        Assert.Equal("Tacos", response.SearchTerm);
        Assert.False(response.IsDescending);
        Assert.Equal([MealType.Lunch], response.FilterByMealTypeList);
        Assert.Equal([CuisineType.Mexican], response.FilterByCuisineTypeList);
        PaginatedMeal meal = Assert.Single(response.Meals);
        Assert.Equal("Tacos", meal.Name);
        Assert.Equal(MealType.Lunch, meal.Type);
        Assert.Equal(CuisineType.Mexican, meal.Cuisine);
    }
}
