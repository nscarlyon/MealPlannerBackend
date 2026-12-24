using MealPlanner.Application.Exceptions;
using MealPlanner.Application.Meals;
using MealPlanner.Infrastructure.Entities.Meals;
using MealPlanner.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

using MockQueryable.Moq;

using Moq;

using Xunit;

using MealIngredientEntity = MealPlanner.Infrastructure.Entities.Meals.MealIngredient;

namespace MealPlanner.Tests.Application;

public class MealsServiceTests
{
    private static readonly Guid MealAId = new("dd5d9556-a040-4cd5-a31c-a4f647d34809");
    private static readonly Guid MealBId = new("762ec297-5afc-475c-898c-f2a1d1953c7b");
    private static readonly Guid MealCId = new("f7d4ac6e-0b41-4099-aea2-0b06c228f1e6");
    private static readonly Guid SaltId = new("0b8e7d1e-3f43-4b8a-9d55-1f1a2b3c4d5e");
    private readonly Mock<MealPlannerDbContext> _db;
    private readonly List<Ingredient> _ingredients;

    private readonly List<Meal> _meals;
    private readonly Mock<DbSet<Ingredient>> _mockIngredients;
    private readonly Mock<DbSet<Meal>> _mockMeals;
    private readonly MealsService _service;

    public MealsServiceTests()
    {
        Ingredient salt = new() { Id = SaltId, Name = "Salt" };
        _ingredients = [salt];

        _meals =
        [
            new Meal
            {
                Id = MealAId,
                Name = "A",
                Description = "feawf",
                NumberOfServings = 2,
                Type = MealType.Dinner,
                Cuisine = CuisineType.Italian,
                Ingredients =
                [
                    new MealIngredientEntity
                    {
                        MealId = MealAId,
                        IngredientId = SaltId,
                        Ingredient = salt,
                        Quantity = 1,
                        Unit = UnitOfMeasurement.None
                    }
                ]
            },
            new Meal { Id = MealBId, Name = "B", Description = "feawf" },
            new Meal { Id = MealCId, Name = "C", Description = "feawf", IsDeleted = true }
        ];

        (_mockMeals, _mockIngredients, _db) = BuildContext(_meals, _ingredients);
        _service = new MealsService(_db.Object);
    }

    private static (Mock<DbSet<Meal>>, Mock<DbSet<Ingredient>>, Mock<MealPlannerDbContext>) BuildContext(
        List<Meal> meals,
        List<Ingredient> ingredients)
    {
        Mock<DbSet<Meal>> mockMeals = meals.BuildMockDbSet();
        mockMeals.Setup(x => x.FindAsync(It.IsAny<object[]>(), It.IsAny<CancellationToken>()))
            .Returns<object[], CancellationToken>((ids, _) =>
                ValueTask.FromResult(meals.FirstOrDefault(m => m.Id == (Guid)ids[0])));
        mockMeals.Setup(x => x.Add(It.IsAny<Meal>()))
            .Callback<Meal>(meals.Add);

        Mock<DbSet<Ingredient>> mockIngredients = ingredients.BuildMockDbSet();
        mockIngredients.Setup(x => x.Add(It.IsAny<Ingredient>()))
            .Callback<Ingredient>(ingredients.Add);

        Mock<MealPlannerDbContext> db = new(new DbContextOptions<MealPlannerDbContext>());
        db.Setup(x => x.Meals).Returns(mockMeals.Object);
        db.Setup(x => x.Ingredients).Returns(mockIngredients.Object);

        return (mockMeals, mockIngredients, db);
    }

    private static MealsService BuildService(List<Meal> meals)
    {
        return new MealsService(BuildContext(meals, []).Item3.Object);
    }

    private void VerifySaved(Times times)
    {
        _db.Verify(x => x.SaveChangesAsync(TestContext.Current.CancellationToken), times);
    }

    #region CreateTestMeals

    [Fact]
    public async Task CreateTestMeals_Adds100MealsAndSaves()
    {
        List<Meal>? added = null;
        _mockMeals.Setup(x => x.AddRange(It.IsAny<IEnumerable<Meal>>()))
            .Callback<IEnumerable<Meal>>(m => added = m.ToList());

        await _service.CreateTestMeals(TestContext.Current.CancellationToken);

        Assert.NotNull(added);
        Assert.Equal(100, added.Count);

        Dictionary<MealType, int> byType = added.GroupBy(m => m.Type).ToDictionary(g => g.Key, g => g.Count());
        Assert.Equal(
            new Dictionary<MealType, int>
            {
                [MealType.Breakfast] = 25,
                [MealType.Lunch] = 25,
                [MealType.Dinner] = 25,
                [MealType.Holiday] = 25
            },
            byType);

        Assert.Contains(added,
            m => m is { Name: "Test Curry 0", Description: "Test Description 0", Type: MealType.Lunch });
        Assert.Contains(added, m => m is { Name: "Test Roast Beef 24", Type: MealType.Holiday });
        VerifySaved(Times.Once());
    }

    #endregion

    #region GetMealById

    [Fact]
    public async Task GetMealById()
    {
        Meal result = await _service.GetMealById(MealBId, TestContext.Current.CancellationToken);

        Assert.Equal(MealBId, result.Id);
        Assert.Equal("B", result.Name);
        Assert.Equal("feawf", result.Description);
    }

    [Fact]
    public async Task GetMealById_MapsAllFieldsAndIngredients()
    {
        Meal result = await _service.GetMealById(MealAId, TestContext.Current.CancellationToken);

        Assert.Equal(MealAId, result.Id);
        Assert.Equal("A", result.Name);
        Assert.Equal("feawf", result.Description);
        Assert.Equal(2, result.NumberOfServings);
        Assert.Equal(MealType.Dinner, result.Type);
        Assert.Equal(CuisineType.Italian, result.Cuisine);

        MealIngredientEntity ingredient = Assert.Single(result.Ingredients);
        Assert.Equal(SaltId, ingredient.Ingredient.Id);
        Assert.Equal("Salt", ingredient.Ingredient.Name);
        Assert.Equal(1, ingredient.Quantity);
        Assert.Equal(UnitOfMeasurement.None, ingredient.Unit);
    }

    [Fact]
    public async Task GetMealById_NotFound_ThrowsMealNotFoundException()
    {
        Guid id = Guid.NewGuid();

        MealNotFoundException ex = await Assert.ThrowsAsync<MealNotFoundException>(() =>
            _service.GetMealById(id, TestContext.Current.CancellationToken));

        Assert.Contains(id.ToString(), ex.Message);
    }

    #endregion

    #region CreateMeal

    [Fact]
    public async Task CreateMeal_WithoutIngredients_AddsMealSavesAndReturnsMeal()
    {
        Guid id = Guid.NewGuid();
        Meal meal = new()
        {
            Id = id,
            Name = "Lasagna",
            Description = "Cheesy",
            NumberOfServings = 4,
            Type = MealType.Dinner,
            Cuisine = CuisineType.Italian
        };

        Meal result = await _service.CreateMeal(meal, TestContext.Current.CancellationToken);

        Assert.Equal(id, result.Id);
        Assert.Equal("Lasagna", result.Name);
        Assert.Equal("Cheesy", result.Description);
        Assert.Equal(4, result.NumberOfServings);
        Assert.Equal(MealType.Dinner, result.Type);
        Assert.Equal(CuisineType.Italian, result.Cuisine);

        Meal added = Assert.Single(_meals, m => m.Id == id);
        Assert.Equal("Lasagna", added.Name);
        Assert.Empty(added.Ingredients);
        _mockMeals.Verify(x => x.Add(It.IsAny<Meal>()), Times.Once);
        _mockIngredients.Verify(x => x.Add(It.IsAny<Ingredient>()), Times.Never);
        VerifySaved(Times.Once());
    }

    [Fact]
    public async Task CreateMeal_WithExistingIngredient_ReusesIngredient()
    {
        Meal meal = new()
        {
            Id = Guid.NewGuid(),
            Name = "Fries",
            Ingredients =
            [
                new MealIngredientEntity
                {
                    Ingredient = new Ingredient { Name = "  Salt  " },
                    Quantity = 2,
                    Unit = UnitOfMeasurement.None
                }
            ]
        };

        Meal result = await _service.CreateMeal(meal, TestContext.Current.CancellationToken);

        MealIngredientEntity ingredient = Assert.Single(result.Ingredients);
        Assert.Equal(SaltId, ingredient.Ingredient.Id);
        Assert.Equal("Salt", ingredient.Ingredient.Name);
        Assert.Equal(2, ingredient.Quantity);
        Assert.Single(_ingredients);
        _mockIngredients.Verify(x => x.Add(It.IsAny<Ingredient>()), Times.Never);
        VerifySaved(Times.Once());
    }

    [Fact]
    public async Task CreateMeal_WithNewIngredient_CreatesTrimmedIngredient()
    {
        Guid mealId = Guid.NewGuid();
        Meal meal = new()
        {
            Id = mealId,
            Name = "Pancakes",
            Ingredients =
            [
                new MealIngredientEntity
                {
                    Ingredient = new Ingredient { Name = " Flour " },
                    Quantity = 200,
                    Unit = UnitOfMeasurement.None
                }
            ]
        };

        Meal result = await _service.CreateMeal(meal, TestContext.Current.CancellationToken);

        Ingredient created = Assert.Single(_ingredients, i => i.Name == "Flour");
        _mockIngredients.Verify(x => x.Add(It.Is<Ingredient>(i => i.Name == "Flour")), Times.Once);

        Meal addedMeal = Assert.Single(_meals, m => m.Id == mealId);
        MealIngredientEntity mealIngredient = Assert.Single(addedMeal.Ingredients);
        Assert.Same(created, mealIngredient.Ingredient);
        Assert.Equal(mealId, mealIngredient.MealId);
        Assert.Equal(200, mealIngredient.Quantity);

        Assert.Equal("Flour", Assert.Single(result.Ingredients).Ingredient.Name);
    }

    [Fact]
    public async Task CreateMeal_WithDuplicateNewIngredientNames_CreatesIngredientOnce()
    {
        Guid mealId = Guid.NewGuid();
        Meal meal = new()
        {
            Id = mealId,
            Name = "Omelette",
            Ingredients =
            [
                new MealIngredientEntity
                {
                    Ingredient = new Ingredient { Name = "Egg" },
                    Quantity = 1,
                    Unit = UnitOfMeasurement.None
                },
                new MealIngredientEntity
                {
                    Ingredient = new Ingredient { Name = " Egg " },
                    Quantity = 2,
                    Unit = UnitOfMeasurement.None
                }
            ]
        };

        await _service.CreateMeal(meal, TestContext.Current.CancellationToken);

        _mockIngredients.Verify(x => x.Add(It.IsAny<Ingredient>()), Times.Once);
        Meal addedMeal = Assert.Single(_meals, m => m.Id == mealId);
        Assert.Equal(2, addedMeal.Ingredients.Count);
        Assert.Same(addedMeal.Ingredients[0].Ingredient, addedMeal.Ingredients[1].Ingredient);
    }

    [Fact]
    public async Task CreateMeal_WithMixedIngredients_OnlyCreatesMissingOnes()
    {
        Meal meal = new()
        {
            Id = Guid.NewGuid(),
            Name = "Soup",
            Ingredients =
            [
                new MealIngredientEntity
                {
                    Ingredient = new Ingredient { Name = "Salt" },
                    Quantity = 1,
                    Unit = UnitOfMeasurement.None
                },
                new MealIngredientEntity
                {
                    Ingredient = new Ingredient { Name = "Carrot" },
                    Quantity = 3,
                    Unit = UnitOfMeasurement.None
                }
            ]
        };

        Meal result = await _service.CreateMeal(meal, TestContext.Current.CancellationToken);

        _mockIngredients.Verify(x => x.Add(It.Is<Ingredient>(i => i.Name == "Carrot")), Times.Once);
        _mockIngredients.Verify(x => x.Add(It.Is<Ingredient>(i => i.Name == "Salt")), Times.Never);
        Assert.Equal(["Salt", "Carrot"], result.Ingredients.Select(i => i.Ingredient.Name));
    }

    #endregion

    #region UpdateMeal

    [Fact]
    public async Task UpdateMeal_UpdatesFieldsSavesAndReturnsMeal()
    {
        Meal updateData = new()
        {
            Name = "B updated",
            Description = "new description",
            NumberOfServings = 6,
            Type = MealType.Breakfast,
            Cuisine = CuisineType.Mexican
        };

        Meal result = await _service.UpdateMeal(MealBId, updateData, TestContext.Current.CancellationToken);

        Meal meal = _meals.Single(m => m.Id == MealBId);
        Assert.Equal("B updated", meal.Name);
        Assert.Equal("new description", meal.Description);
        Assert.Equal(6, meal.NumberOfServings);
        Assert.Equal(MealType.Breakfast, meal.Type);
        Assert.Equal(CuisineType.Mexican, meal.Cuisine);

        Assert.Equal(MealBId, result.Id);
        Assert.Equal("B updated", result.Name);
        Assert.Equal("new description", result.Description);
        Assert.Equal(6, result.NumberOfServings);
        Assert.Equal(MealType.Breakfast, result.Type);
        Assert.Equal(CuisineType.Mexican, result.Cuisine);
        VerifySaved(Times.Once());
    }

    [Fact]
    public async Task UpdateMeal_WithIngredients_AddsIngredientsToMeal()
    {
        Meal updateData = new()
        {
            Name = "B",
            Ingredients =
            [
                new MealIngredientEntity
                {
                    Ingredient = new Ingredient { Name = "Pepper" },
                    Quantity = 1,
                    Unit = UnitOfMeasurement.None
                },
                new MealIngredientEntity
                {
                    Ingredient = new Ingredient { Name = "Salt" },
                    Quantity = 2,
                    Unit = UnitOfMeasurement.None
                }
            ]
        };

        Meal result = await _service.UpdateMeal(MealBId, updateData, TestContext.Current.CancellationToken);

        _mockIngredients.Verify(x => x.Add(It.Is<Ingredient>(i => i.Name == "Pepper")), Times.Once);
        _mockIngredients.Verify(x => x.Add(It.Is<Ingredient>(i => i.Name == "Salt")), Times.Never);
        Meal meal = _meals.Single(m => m.Id == MealBId);
        Assert.Equal(2, meal.Ingredients.Count);
        Assert.All(meal.Ingredients, mi => Assert.Equal(MealBId, mi.MealId));
        Assert.Equal(["Pepper", "Salt"], result.Ingredients.Select(i => i.Ingredient.Name));
    }

    [Fact]
    public async Task UpdateMeal_NotFound_ThrowsAndDoesNotSave()
    {
        Guid id = Guid.NewGuid();
        Meal updateData = new() { Name = "Nope" };

        MealNotFoundException ex =
            await Assert.ThrowsAsync<MealNotFoundException>(() =>
                _service.UpdateMeal(id, updateData, TestContext.Current.CancellationToken));

        Assert.Contains(id.ToString(), ex.Message);
        VerifySaved(Times.Never());
    }

    #endregion

    #region DeleteMeal

    [Fact]
    public async Task DeleteMeal_SoftDeletesSavesAndReturnsMeal()
    {
        Meal result = await _service.DeleteMeal(MealBId, TestContext.Current.CancellationToken);

        Assert.True(_meals.Single(m => m.Id == MealBId).IsDeleted);
        Assert.Equal(MealBId, result.Id);
        Assert.Equal("B", result.Name);
        Assert.Equal(3, _meals.Count);
        VerifySaved(Times.Once());
    }

    [Fact]
    public async Task DeleteMeal_NotFound_ThrowsAndDoesNotSave()
    {
        Guid id = Guid.NewGuid();

        MealNotFoundException ex = await Assert.ThrowsAsync<MealNotFoundException>(() =>
            _service.DeleteMeal(id, TestContext.Current.CancellationToken));

        Assert.Contains(id.ToString(), ex.Message);
        VerifySaved(Times.Never());
    }

    #endregion

    #region GetPaginatedMeals

    private static List<Meal> PaginationMeals()
    {
        return
        [
            new Meal
            {
                Id = Guid.Parse("00000000-0000-0000-0000-000000000001"),
                Name = "Pasta",
                Description = "c",
                Type = MealType.Dinner,
                Cuisine = CuisineType.Italian
            },
            new Meal
            {
                Id = Guid.Parse("00000000-0000-0000-0000-000000000002"),
                Name = "Tacos",
                Description = "a",
                Type = MealType.Lunch,
                Cuisine = CuisineType.Mexican
            },
            new Meal
            {
                Id = Guid.Parse("00000000-0000-0000-0000-000000000003"),
                Name = "Pancakes",
                Description = "b",
                Type = MealType.Breakfast,
                Cuisine = CuisineType.American
            },
            new Meal
            {
                Id = Guid.Parse("00000000-0000-0000-0000-000000000004"),
                Name = "Pizza",
                Description = "e",
                Type = MealType.Dinner,
                Cuisine = CuisineType.Italian
            },
            new Meal
            {
                Id = Guid.Parse("00000000-0000-0000-0000-000000000005"),
                Name = "Ramen",
                Description = "d",
                Type = MealType.Lunch,
                Cuisine = CuisineType.Japanese
            }
        ];
    }

    [Fact]
    public async Task GetPaginatedMeals_NoFilters_ReturnsAllMeals()
    {
        MealsService service = BuildService(PaginationMeals());
        MealQuery query = new() { PageNumber = 1, PageSize = 10, SearchTerm = null, IsDescending = false };

        (List<Meal> meals, int totalCount) =
            await service.GetPaginatedMeals(query, TestContext.Current.CancellationToken);

        Assert.Equal(5, meals.Count);
        Assert.Equal(5, totalCount);
    }

    [Fact]
    public async Task GetPaginatedMeals_EmptyDatabase_ReturnsEmptyPage()
    {
        MealsService service = BuildService([]);
        MealQuery query = new() { PageNumber = 1, PageSize = 10, SearchTerm = null, IsDescending = false };

        (List<Meal> meals, int totalCount) =
            await service.GetPaginatedMeals(query, TestContext.Current.CancellationToken);

        Assert.Empty(meals);
        Assert.Equal(0, totalCount);
    }

    [Fact]
    public async Task GetPaginatedMeals_SearchTerm_IsTrimmedAndFiltersByName()
    {
        MealsService service = BuildService(PaginationMeals());
        MealQuery query = new() { SearchTerm = "  P  ", IsDescending = false };

        (List<Meal> meals, int totalCount) =
            await service.GetPaginatedMeals(query, TestContext.Current.CancellationToken);

        Assert.Equal(["Pancakes", "Pasta", "Pizza"], meals.Select(m => m.Name).Order());
        Assert.Equal(3, totalCount);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task GetPaginatedMeals_BlankSearchTerm_DoesNotFilter(string? searchTerm)
    {
        MealsService service = BuildService(PaginationMeals());
        MealQuery query = new() { SearchTerm = searchTerm, IsDescending = false };

        (List<Meal> meals, int totalCount) =
            await service.GetPaginatedMeals(query, TestContext.Current.CancellationToken);

        Assert.Equal(5, totalCount);
    }

    [Fact]
    public async Task GetPaginatedMeals_SearchTerm_NoMatches_ReturnsEmpty()
    {
        MealsService service = BuildService(PaginationMeals());
        MealQuery query = new() { SearchTerm = "xyz", IsDescending = false };

        (List<Meal> meals, int totalCount) =
            await service.GetPaginatedMeals(query, TestContext.Current.CancellationToken);

        Assert.Empty(meals);
        Assert.Equal(0, totalCount);
    }

    [Fact]
    public async Task GetPaginatedMeals_FilterByMealType()
    {
        MealsService service = BuildService(PaginationMeals());
        MealQuery query = new()
        {
            FilterByMealTypeList = [MealType.Breakfast, MealType.Lunch],
            IsDescending = false
        };

        (List<Meal> meals, int totalCount) =
            await service.GetPaginatedMeals(query, TestContext.Current.CancellationToken);

        Assert.Equal(["Pancakes", "Ramen", "Tacos"], meals.Select(m => m.Name).Order());
        Assert.Equal(3, totalCount);
    }

    [Fact]
    public async Task GetPaginatedMeals_FilterByCuisineType()
    {
        MealsService service = BuildService(PaginationMeals());
        MealQuery query = new()
        {
            FilterByCuisineTypeList = [CuisineType.Italian],
            IsDescending = false
        };

        (List<Meal> meals, int totalCount) =
            await service.GetPaginatedMeals(query, TestContext.Current.CancellationToken);

        Assert.Equal(["Pasta", "Pizza"], meals.Select(m => m.Name).Order());
        Assert.Equal(2, totalCount);
    }

    [Fact]
    public async Task GetPaginatedMeals_CombinedFilters_AreAppliedTogether()
    {
        MealsService service = BuildService(PaginationMeals());
        MealQuery query = new()
        {
            SearchTerm = "a",
            FilterByMealTypeList = [MealType.Dinner, MealType.Lunch],
            FilterByCuisineTypeList = [CuisineType.Italian, CuisineType.Japanese],
            IsDescending = false
        };

        (List<Meal> meals, int totalCount) =
            await service.GetPaginatedMeals(query, TestContext.Current.CancellationToken);

        // "a" matches Pasta, Tacos, Pancakes, Pizza, Ramen; Dinner/Lunch drops Pancakes; Italian/Japanese drops Tacos.
        Assert.Equal(["Pasta", "Pizza", "Ramen"], meals.Select(m => m.Name).Order());
        Assert.Equal(3, totalCount);
    }

    [Fact]
    public async Task GetPaginatedMeals_Paging_SkipsAndTakesAndComputesTotals()
    {
        List<Meal> meals = Enumerable.Range(0, 25)
            .Select(i => new Meal { Id = Guid.NewGuid(), Name = $"Meal {i:D2}" })
            .ToList();
        MealsService service = BuildService(meals);

        MealQuery query2 = new() { PageNumber = 2, PageSize = 10, IsDescending = false };
        MealQuery query3 = new() { PageNumber = 3, PageSize = 10, IsDescending = false };
        MealQuery query4 = new() { PageNumber = 4, PageSize = 10, IsDescending = false };

        (List<Meal> page2, int total2) = await service.GetPaginatedMeals(query2, TestContext.Current.CancellationToken);
        (List<Meal> page3, int total3) = await service.GetPaginatedMeals(query3, TestContext.Current.CancellationToken);
        (List<Meal> page4, int total4) = await service.GetPaginatedMeals(query4, TestContext.Current.CancellationToken);

        Assert.Equal(10, page2.Count);
        Assert.Equal(5, page3.Count);
        Assert.Empty(page4);
        Assert.Equal(25, total2);
        Assert.Equal(25, total3);
        Assert.Equal(25, total4);

        MealQuery query1 = new() { PageNumber = 1, PageSize = 10, IsDescending = false };
        (List<Meal> page1, _) = await service.GetPaginatedMeals(query1, TestContext.Current.CancellationToken);
        List<Guid> allIds = page1.Concat(page2).Concat(page3).Select(m => m.Id).ToList();
        Assert.Equal(25, allIds.Distinct().Count());
    }

    [Fact]
    public async Task GetPaginatedMeals_DefaultSort_Descending_SortsByNameDescending()
    {
        MealsService service = BuildService(PaginationMeals());
        MealQuery query = new() { IsDescending = true };

        (List<Meal> meals, _) = await service.GetPaginatedMeals(query, TestContext.Current.CancellationToken);

        Assert.Equal(["Tacos", "Ramen", "Pizza", "Pasta", "Pancakes"], meals.Select(m => m.Name));
    }

    [Fact]
    public async Task GetPaginatedMeals_DefaultSort_Ascending_SortsByNameAscending()
    {
        MealsService service = BuildService(PaginationMeals());
        MealQuery query = new() { IsDescending = false };

        (List<Meal> meals, _) = await service.GetPaginatedMeals(query, TestContext.Current.CancellationToken);

        Assert.Equal(["Pancakes", "Pasta", "Pizza", "Ramen", "Tacos"], meals.Select(m => m.Name));
    }

    #endregion
}
