using MealPlanner.Application.Exceptions;
using MealPlanner.Application.PreparedMeals;
using MealPlanner.Infrastructure.Entities.Meals;
using MealPlanner.Infrastructure.Entities.PreparedMeals;
using MealPlanner.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

using MockQueryable.Moq;

using Moq;

using Xunit;

namespace MealPlanner.Tests.Application;

public class PreparedMealsServiceTests
{
    private static readonly Guid VendorId = new("5a2c9e14-8b3d-4f67-a1c0-2d9e7b4f6a01");
    private static readonly Guid MissingVendorId = new("5a2c9e14-8b3d-4f67-a1c0-2d9e7b4f6aff");
    private static readonly Guid PreparedMealId = new("5a2c9e14-8b3d-4f67-a1c0-2d9e7b4f6b01");
    private static readonly Guid MissingId = new("5a2c9e14-8b3d-4f67-a1c0-2d9e7b4f6bff");
    private readonly PreparedMeal _existing = new()
    {
        Id = PreparedMealId, Name = "Beef Stew", VendorId = VendorId, Vendor = null!
    };
    private readonly Mock<MealPlannerDbContext> _db;
    private readonly Mock<DbSet<PreparedMeal>> _mockPreparedMeals;
    private readonly Vendor _vendor = new() { Id = VendorId, Name = "Fresh Kitchen" };
    private readonly PreparedMealsService _service;

    public PreparedMealsServiceTests()
    {
        List<Vendor> vendors = [_vendor];
        List<PreparedMeal> preparedMeals = [_existing];
        Mock<DbSet<Vendor>> mockVendors = vendors.BuildMockDbSet();
        _mockPreparedMeals = preparedMeals.BuildMockDbSet();

        _mockPreparedMeals.Setup(x => x.FindAsync(It.IsAny<object[]>(), It.IsAny<CancellationToken>()))
            .Returns<object[], CancellationToken>((ids, _) =>
                ValueTask.FromResult(preparedMeals.FirstOrDefault(m => m.Id == (Guid)ids[0])));

        _db = new Mock<MealPlannerDbContext>(new DbContextOptions<MealPlannerDbContext>());
        _db.Setup(x => x.Vendors).Returns(mockVendors.Object);
        _db.Setup(x => x.PreparedMeals).Returns(_mockPreparedMeals.Object);
        _service = new PreparedMealsService(_db.Object);
    }

    [Fact]
    public async Task CreatePreparedMeal_AssignsVendorAddsAndSaves()
    {
        // Arrange
        PreparedMeal preparedMeal = BuildPreparedMeal(VendorId);

        // Act
        PreparedMeal result =
            await _service.CreatePreparedMeal(preparedMeal, TestContext.Current.CancellationToken);

        // Assert
        Assert.Same(preparedMeal, result);
        Assert.Same(_vendor, result.Vendor);
        _mockPreparedMeals.Verify(x => x.Add(preparedMeal), Times.Once);
        _db.Verify(x => x.SaveChangesAsync(TestContext.Current.CancellationToken), Times.Once);
    }

    [Fact]
    public async Task CreatePreparedMeal_VendorNotFound_ThrowsAndDoesNotSave()
    {
        // Act
        VendorNotFoundException ex = await Assert.ThrowsAsync<VendorNotFoundException>(() =>
            _service.CreatePreparedMeal(BuildPreparedMeal(MissingVendorId), TestContext.Current.CancellationToken));

        // Assert
        Assert.Contains(MissingVendorId.ToString(), ex.Message);
        _mockPreparedMeals.Verify(x => x.Add(It.IsAny<PreparedMeal>()), Times.Never);
        _db.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task GetPreparedMealById_ReturnsPreparedMeal()
    {
        // Act
        PreparedMeal result =
            await _service.GetPreparedMealById(PreparedMealId, TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal("Beef Stew", result.Name);
    }

    [Fact]
    public async Task GetPreparedMealById_NotFound_Throws()
    {
        // Act / Assert
        await Assert.ThrowsAsync<PreparedMealNotFoundException>(() =>
            _service.GetPreparedMealById(MissingId, TestContext.Current.CancellationToken));
    }

    [Theory]
    [InlineData("  Stew ", CuisineType.None, 1)]
    [InlineData("Curry", CuisineType.None, 0)]
    [InlineData(null, CuisineType.Korean, 0)]
    public async Task GetPaginatedPreparedMeals_Filters(string? searchTerm, CuisineType cuisine, int expectedCount)
    {
        // Arrange
        PreparedMealQuery query = new() { SearchTerm = searchTerm, FilterByCuisineTypeList = [cuisine] };

        // Act
        (List<PreparedMeal> preparedMeals, int totalCount) =
            await _service.GetPaginatedPreparedMeals(query, TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(expectedCount, preparedMeals.Count);
        Assert.Equal(expectedCount, totalCount);
    }

    [Fact]
    public async Task UpdatePreparedMeal_UpdatesFieldsAndSaves()
    {
        // Arrange
        PreparedMeal request = BuildPreparedMeal(VendorId);
        request.Description = "Rice and chicken";
        request.Cuisine = CuisineType.Korean;

        // Act
        PreparedMeal result =
            await _service.UpdatePreparedMeal(PreparedMealId, request, TestContext.Current.CancellationToken);

        // Assert
        Assert.Same(_existing, result);
        Assert.Same(_vendor, result.Vendor);
        Assert.Equal("Chicken Bowl", result.Name);
        Assert.Equal("Rice and chicken", result.Description);
        Assert.Equal(CuisineType.Korean, result.Cuisine);
        _db.Verify(x => x.SaveChangesAsync(TestContext.Current.CancellationToken), Times.Once);
    }

    [Fact]
    public async Task UpdatePreparedMeal_NotFound_ThrowsAndDoesNotSave()
    {
        // Act
        await Assert.ThrowsAsync<PreparedMealNotFoundException>(() =>
            _service.UpdatePreparedMeal(
                MissingId, BuildPreparedMeal(VendorId), TestContext.Current.CancellationToken));

        // Assert
        _db.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UpdatePreparedMeal_VendorNotFound_ThrowsAndLeavesMealUnchanged()
    {
        // Act
        await Assert.ThrowsAsync<VendorNotFoundException>(() =>
            _service.UpdatePreparedMeal(
                PreparedMealId, BuildPreparedMeal(MissingVendorId), TestContext.Current.CancellationToken));

        // Assert
        Assert.Equal("Beef Stew", _existing.Name);
        _db.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task DeletePreparedMeal_SoftDeletesAndSaves()
    {
        // Act
        await _service.DeletePreparedMeal(PreparedMealId, TestContext.Current.CancellationToken);

        // Assert
        Assert.True(_existing.IsDeleted);
        _mockPreparedMeals.Verify(x => x.Remove(It.IsAny<PreparedMeal>()), Times.Never);
        _db.Verify(x => x.SaveChangesAsync(TestContext.Current.CancellationToken), Times.Once);
    }

    [Fact]
    public async Task DeletePreparedMeal_NotFound_ThrowsAndDoesNotSave()
    {
        // Act
        await Assert.ThrowsAsync<PreparedMealNotFoundException>(() =>
            _service.DeletePreparedMeal(MissingId, TestContext.Current.CancellationToken));

        // Assert
        _db.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    private static PreparedMeal BuildPreparedMeal(Guid vendorId)
    {
        return new PreparedMeal { Name = "Chicken Bowl", VendorId = vendorId, Vendor = null! };
    }
}
