using MealPlanner.Application.Exceptions;
using MealPlanner.Application.PreparedMeals;
using MealPlanner.Infrastructure.Entities.PreparedMeals;
using MealPlanner.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

using MockQueryable.Moq;

using Moq;

using Xunit;

namespace MealPlanner.Tests.Application;

public class VendorsServiceTests
{
    private static readonly Guid VendorAId = new("3e8b5d70-4c2a-4b19-9f36-5d1c7e2b6a01");
    private static readonly Guid VendorBId = new("3e8b5d70-4c2a-4b19-9f36-5d1c7e2b6a02");
    private static readonly Guid VendorCId = new("3e8b5d70-4c2a-4b19-9f36-5d1c7e2b6a03");
    private static readonly Guid MissingId = new("3e8b5d70-4c2a-4b19-9f36-5d1c7e2b6aff");
    private readonly Mock<MealPlannerDbContext> _db;
    private readonly Mock<DbSet<Vendor>> _mockVendors;
    private readonly VendorsService _service;

    public VendorsServiceTests()
    {
        List<Vendor> vendors =
        [
            new() { Id = VendorBId, Name = "Bento Box" },
            new() { Id = VendorAId, Name = "Apple Market" },
            new() { Id = VendorCId, Name = "Chef Direct" }
        ];

        _mockVendors = vendors.BuildMockDbSet();
        _mockVendors.Setup(x => x.FindAsync(It.IsAny<object[]>(), It.IsAny<CancellationToken>()))
            .Returns<object[], CancellationToken>((ids, _) =>
                ValueTask.FromResult(vendors.FirstOrDefault(v => v.Id == (Guid)ids[0])));

        _db = new Mock<MealPlannerDbContext>(new DbContextOptions<MealPlannerDbContext>());
        _db.Setup(x => x.Vendors).Returns(_mockVendors.Object);
        _service = new VendorsService(_db.Object);
    }

    [Fact]
    public async Task GetVendorById_ReturnsVendor()
    {
        // Act
        Vendor result = await _service.GetVendorById(VendorAId, TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(VendorAId, result.Id);
        Assert.Equal("Apple Market", result.Name);
    }

    [Fact]
    public async Task GetVendorById_NotFound_ThrowsVendorNotFoundException()
    {
        // Act
        VendorNotFoundException ex =
            await Assert.ThrowsAsync<VendorNotFoundException>(() =>
                _service.GetVendorById(MissingId, TestContext.Current.CancellationToken));

        // Assert
        Assert.Contains(MissingId.ToString(), ex.Message);
    }

    [Theory]
    [InlineData(false, 1, new[] { "Apple Market", "Bento Box" })]
    [InlineData(false, 2, new[] { "Chef Direct" })]
    [InlineData(true, 1, new[] { "Chef Direct", "Bento Box" })]
    public async Task GetPaginatedVendors_SortsAndPages(bool isDescending, int pageNumber, string[] expectedNames)
    {
        // Arrange
        VendorQuery query = new() { PageNumber = pageNumber, PageSize = 2, IsDescending = isDescending };

        // Act
        (List<Vendor> vendors, int totalCount) =
            await _service.GetPaginatedVendors(query, TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(expectedNames, vendors.Select(x => x.Name));
        Assert.Equal(3, totalCount);
    }

    [Fact]
    public async Task GetPaginatedVendors_FiltersByTrimmedSearchTerm()
    {
        // Act
        (List<Vendor> vendors, int totalCount) =
            await _service.GetPaginatedVendors(new VendorQuery { SearchTerm = "  Chef " }, TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(VendorCId, Assert.Single(vendors).Id);
        Assert.Equal(1, totalCount);
    }

    [Fact]
    public async Task CreateVendor_AddsVendorAndSaves()
    {
        // Arrange
        Vendor vendor = new() { Name = "Daily Harvest" };

        // Act
        Vendor result = await _service.CreateVendor(vendor, TestContext.Current.CancellationToken);

        // Assert
        Assert.Same(vendor, result);
        _mockVendors.Verify(x => x.Add(vendor), Times.Once);
        VerifySaved(Times.Once());
    }

    [Fact]
    public async Task UpdateVendor_UpdatesNameAndSaves()
    {
        // Act
        Vendor result =
            await _service.UpdateVendor(VendorAId, new Vendor { Name = "Daily Harvest" }, TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(VendorAId, result.Id);
        Assert.Equal("Daily Harvest", result.Name);
        VerifySaved(Times.Once());
    }

    [Fact]
    public async Task UpdateVendor_NotFound_ThrowsAndDoesNotSave()
    {
        // Act
        await Assert.ThrowsAsync<VendorNotFoundException>(() =>
            _service.UpdateVendor(MissingId, new Vendor { Name = "Daily Harvest" }, TestContext.Current.CancellationToken));

        // Assert
        VerifySaved(Times.Never());
    }

    [Fact]
    public async Task DeleteVendor_SoftDeletesVendorAndSaves()
    {
        // Arrange
        Vendor vendor = (await _mockVendors.Object.FindAsync([VendorAId], TestContext.Current.CancellationToken))!;

        // Act
        await _service.DeleteVendor(VendorAId, TestContext.Current.CancellationToken);

        // Assert
        Assert.True(vendor.IsDeleted);
        _mockVendors.Verify(x => x.Remove(It.IsAny<Vendor>()), Times.Never);
        VerifySaved(Times.Once());
    }

    [Fact]
    public async Task DeleteVendor_NotFound_ThrowsAndDoesNotSave()
    {
        // Act
        await Assert.ThrowsAsync<VendorNotFoundException>(() =>
            _service.DeleteVendor(MissingId, TestContext.Current.CancellationToken));

        // Assert
        _mockVendors.Verify(x => x.Remove(It.IsAny<Vendor>()), Times.Never);
        VerifySaved(Times.Never());
    }

    private void VerifySaved(Times times)
    {
        _db.Verify(x => x.SaveChangesAsync(TestContext.Current.CancellationToken), times);
    }
}
