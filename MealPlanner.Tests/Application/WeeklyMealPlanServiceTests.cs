using MealPlanner.Application.Exceptions;
using MealPlanner.Application.MealPlan;
using MealPlanner.Infrastructure.Entities.MealPlan;
using MealPlanner.Infrastructure.Entities.Meals;
using MealPlanner.Infrastructure.Entities.PreparedMeals;
using MealPlanner.Infrastructure.Entities.Restaurants;
using MealPlanner.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

using MockQueryable.Moq;

using Moq;

using Xunit;


namespace MealPlanner.Tests.Application;

public class WeeklyMealPlanServiceTests
{
    private static readonly Guid PlanId = new("3f2b6c1a-8d4e-4a7b-9c0d-1e2f3a4b5c6d");
    private static readonly Guid OtherPlanId = new("7a8b9c0d-1e2f-4a3b-8c4d-5e6f7a8b9c0d");
    private static readonly Guid PancakesId = new("a1b2c3d4-0000-0000-0000-000000000001");
    private static readonly Guid CurryId = new("a1b2c3d4-0000-0000-0000-000000000002");
    private static readonly Guid LasagnaId = new("a1b2c3d4-0000-0000-0000-000000000003");

    private static readonly Guid RestaurantId = new("a1b2c3d4-0000-0000-0000-000000000004");
    private static readonly Guid PreparedMealId = new("a1b2c3d4-0000-0000-0000-000000000005");

    // 2026-11-16 is a Monday.
    private static readonly DateOnly Monday = new(2026, 11, 16);
    private static readonly DateOnly NextMonday = Monday.AddDays(7);

    private readonly Mock<MealPlannerDbContext> _db;
    private readonly List<Meal> _meals;
    private readonly Mock<DbSet<WeeklyMealPlan>> _mockPlans;
    private readonly List<WeeklyMealPlan> _plans;
    private readonly WeeklyMealPlanService _service;

    public WeeklyMealPlanServiceTests()
    {
        _meals =
        [
            new Meal { Id = PancakesId, Name = "Pancakes", Type = MealType.Breakfast },
            new Meal { Id = CurryId, Name = "Curry", Type = MealType.Lunch },
            new Meal { Id = LasagnaId, Name = "Lasagna", Type = MealType.Dinner }
        ];

        _plans =
        [
            new WeeklyMealPlan
            {
                Id = PlanId,
                WeekStartDate = Monday,
                WeekEndDate = Monday.AddDays(6),
                Items =
                [
                    Item(Guid.Parse("b0000000-0000-0000-0000-000000000003"), Monday.AddDays(1), 0, LasagnaId),
                    Item(Guid.Parse("b0000000-0000-0000-0000-000000000002"), Monday, 1, CurryId),
                    Item(Guid.Parse("b0000000-0000-0000-0000-000000000001"), Monday, 0, PancakesId)
                ]
            },
            new WeeklyMealPlan
            {
                Id = OtherPlanId,
                WeekStartDate = NextMonday,
                WeekEndDate = NextMonday.AddDays(6),
                Items = []
            }
        ];

        _mockPlans = _plans.BuildMockDbSet();
        _mockPlans.Setup(x => x.Add(It.IsAny<WeeklyMealPlan>()))
            .Callback<WeeklyMealPlan>(_plans.Add);
        _mockPlans.Setup(x => x.Remove(It.IsAny<WeeklyMealPlan>()))
            .Callback<WeeklyMealPlan>(p => _plans.Remove(p));

        List<Restaurant> restaurants = [new Restaurant { Id = RestaurantId, Name = "Thai Garden" }];

        Vendor vendor = new() { Id = Guid.Parse("c0000000-0000-0000-0000-000000000001"), Name = "Fresh Foods" };
        List<PreparedMeal> preparedMeals =
        [
            new PreparedMeal { Id = PreparedMealId, Name = "Chicken Bowl", VendorId = vendor.Id, Vendor = vendor }
        ];

        Mock<DbSet<Meal>> mockMeals = _meals.BuildMockDbSet();
        Mock<DbSet<Restaurant>> mockRestaurants = restaurants.BuildMockDbSet();
        Mock<DbSet<PreparedMeal>> mockPreparedMeals = preparedMeals.BuildMockDbSet();

        _db = new Mock<MealPlannerDbContext>(new DbContextOptions<MealPlannerDbContext>());
        _db.Setup(x => x.WeeklyMealPlans).Returns(_mockPlans.Object);
        _db.Setup(x => x.Meals).Returns(mockMeals.Object);
        _db.Setup(x => x.Restaurants).Returns(mockRestaurants.Object);
        _db.Setup(x => x.PreparedMeals).Returns(mockPreparedMeals.Object);

        _service = new WeeklyMealPlanService(_db.Object);
    }

    private MealPlanItem Item(Guid id, DateOnly date, int sortOrder, Guid mealId)
    {
        return new MealPlanItem
        {
            Id = id,
            Date = date,
            SortOrder = sortOrder,
            MealId = mealId,
            Meal = _meals.Single(m => m.Id == mealId),
            WeeklyMealPlanId = PlanId,
            Type = MealPlanItemType.Meal,
            Status = MealPlanItemStatus.Planned
        };
    }

    private static MealPlanItem RestaurantItem()
    {
        return new MealPlanItem
        {
            Date = Monday,
            SortOrder = 0,
            Type = MealPlanItemType.Restaurant,
            Status = MealPlanItemStatus.Done,
            RestaurantId = RestaurantId
        };
    }

    private static MealPlanItem PreparedMealItem()
    {
        return new MealPlanItem
        {
            Date = null,
            SortOrder = 1,
            Type = MealPlanItemType.PreparedMeal,
            Status = MealPlanItemStatus.Skipped,
            PreparedMealId = PreparedMealId
        };
    }

    private static void AssertRestaurantAndPreparedMealItems(WeeklyMealPlan plan)
    {
        Assert.Collection(
            plan.Items.OrderBy(i => i.SortOrder),
            i =>
            {
                Assert.Equal(Monday, i.Date);
                Assert.Equal(MealPlanItemType.Restaurant, i.Type);
                Assert.Equal(MealPlanItemStatus.Done, i.Status);
                Assert.Equal(RestaurantId, i.RestaurantId);
                Assert.Null(i.MealId);
                Assert.Null(i.PreparedMealId);
            },
            i =>
            {
                Assert.Null(i.Date);
                Assert.Equal(MealPlanItemType.PreparedMeal, i.Type);
                Assert.Equal(MealPlanItemStatus.Skipped, i.Status);
                Assert.Equal(PreparedMealId, i.PreparedMealId);
                Assert.Null(i.MealId);
                Assert.Null(i.RestaurantId);
            });
    }

    /// <summary>
    ///     UpdateWeeklyMealPlan reloads the plan with <c>.ThenInclude(x => x.Meal)</c> after saving, which in EF
    ///     populates <see cref="MealPlanItem.Meal" />. The mock DbSet can't do that, so simulate it on save.
    /// </summary>
    private void SimulateMealIncludeOnSave()
    {
        _db.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Callback(() =>
            {
                foreach (MealPlanItem item in _plans.SelectMany(p => p.Items))
                {
                    item.Meal = _meals.SingleOrDefault(m => m.Id == item.MealId);
                }
            })
            .ReturnsAsync(1);
    }

    private void VerifySaved(Times times)
    {
        _db.Verify(x => x.SaveChangesAsync(TestContext.Current.CancellationToken), times);
    }

    #region GetWeeklyMealPlanById

    [Fact]
    public async Task GetWeeklyMealPlanById_ReturnsPlanWithItems()
    {
        WeeklyMealPlan result = await _service.GetWeeklyMealPlanById(PlanId, TestContext.Current.CancellationToken);

        Assert.Equal(PlanId, result.Id);
        Assert.Equal(Monday, result.WeekStartDate);
        Assert.Equal(Monday.AddDays(6), result.WeekEndDate);
        Assert.Equivalent(new[] { PancakesId, CurryId, LasagnaId }, result.Items.Select(i => i.MealId), true);
    }

    [Fact]
    public async Task GetWeeklyMealPlanById_ReturnsItemFields()
    {
        WeeklyMealPlan result = await _service.GetWeeklyMealPlanById(PlanId, TestContext.Current.CancellationToken);

        MealPlanItem item =
            Assert.Single(result.Items, i => i.Id == Guid.Parse("b0000000-0000-0000-0000-000000000001"));
        Assert.Equal(Monday, item.Date);
        Assert.Equal(0, item.SortOrder);
        Assert.Equal(PancakesId, item.MealId);
        Assert.Equal(MealPlanItemType.Meal, item.Type);
        Assert.Equal(MealPlanItemStatus.Planned, item.Status);
        Assert.NotNull(item.Meal);
        Assert.Equal(PancakesId, item.Meal.Id);
        Assert.Equal(MealType.Breakfast, item.Meal.Type);
    }

    [Fact]
    public async Task GetWeeklyMealPlanById_ReturnsRestaurantAndPreparedMealItems()
    {
        Vendor vendor = new() { Id = Guid.Parse("c0000000-0000-0000-0000-000000000001"), Name = "Fresh Foods" };
        MealPlanItem restaurantItem = RestaurantItem();
        restaurantItem.Restaurant = new Restaurant { Id = RestaurantId, Name = "Thai Garden" };
        MealPlanItem preparedMealItem = PreparedMealItem();
        preparedMealItem.PreparedMeal = new PreparedMeal
        {
            Id = PreparedMealId, Name = "Chicken Bowl", VendorId = vendor.Id, Vendor = vendor
        };
        _plans.Single(p => p.Id == OtherPlanId).Items = [restaurantItem, preparedMealItem];

        WeeklyMealPlan result =
            await _service.GetWeeklyMealPlanById(OtherPlanId, TestContext.Current.CancellationToken);

        AssertRestaurantAndPreparedMealItems(result);
        Assert.Contains(result.Items, i => i.Restaurant?.Name == "Thai Garden");
        Assert.Contains(result.Items, i => i.PreparedMeal?.Name == "Chicken Bowl");
    }

    [Fact]
    public async Task GetWeeklyMealPlanById_PlanWithoutItems_ReturnsEmptyItems()
    {
        WeeklyMealPlan result =
            await _service.GetWeeklyMealPlanById(OtherPlanId, TestContext.Current.CancellationToken);

        Assert.Equal(OtherPlanId, result.Id);
        Assert.Empty(result.Items);
    }

    [Fact]
    public async Task GetWeeklyMealPlanById_NotFound_ThrowsWeeklyMealPlanNotFoundException()
    {
        Guid id = Guid.NewGuid();

        WeeklyMealPlanNotFoundException ex =
            await Assert.ThrowsAsync<WeeklyMealPlanNotFoundException>(() =>
                _service.GetWeeklyMealPlanById(id, TestContext.Current.CancellationToken));

        Assert.Contains(id.ToString(), ex.Message);
    }

    #endregion

    #region GetWeeklyMealPlanByStartDate

    [Fact]
    public async Task GetWeeklyMealPlanByStartDate_ReturnsMatchingPlan()
    {
        WeeklyMealPlan result =
            await _service.GetWeeklyMealPlanByStartDate(NextMonday, TestContext.Current.CancellationToken);

        Assert.NotNull(result);
        Assert.Equal(OtherPlanId, result.Id);
        Assert.Equal(NextMonday, result.WeekStartDate);
    }

    [Fact]
    public async Task GetWeeklyMealPlanByStartDate_IncludesItems()
    {
        WeeklyMealPlan result =
            await _service.GetWeeklyMealPlanByStartDate(Monday, TestContext.Current.CancellationToken);

        Assert.NotNull(result);
        Assert.Equivalent(new[] { "Pancakes", "Curry", "Lasagna" }, result.Items.Select(i => i.Meal?.Name), true);
    }

    [Theory]
    [InlineData(2026, 11, 30)] // a Monday with no plan
    [InlineData(2026, 11, 17)] // a date inside an existing week, but not its start
    public async Task GetWeeklyMealPlanByStartDate_NoPlanStartingOnDate_ThrowsWeeklyMealPlanNotFoundException(
        int year,
        int month,
        int day)
    {
        DateOnly startDate = new(year, month, day);

        WeeklyMealPlanNotFoundException ex =
            await Assert.ThrowsAsync<WeeklyMealPlanNotFoundException>(() =>
                _service.GetWeeklyMealPlanByStartDate(startDate, TestContext.Current.CancellationToken));

        Assert.Contains(startDate.ToString(), ex.Message);
    }

    #endregion

    #region CreateWeeklyMealPlan

    [Fact]
    public async Task CreateWeeklyMealPlan_WithoutItems_AddsPlanSavesAndReturnsResponse()
    {
        DateOnly start = Monday.AddDays(14);
        WeeklyMealPlan request = new() { WeekStartDate = start, WeekEndDate = start.AddDays(6) };

        WeeklyMealPlan result = await _service.CreateWeeklyMealPlan(request, TestContext.Current.CancellationToken);

        Assert.Equal(start, result.WeekStartDate);
        Assert.Equal(start.AddDays(6), result.WeekEndDate);
        Assert.Empty(result.Items);

        WeeklyMealPlan added = Assert.Single(_plans, p => p.WeekStartDate == start);
        Assert.Equal(start.AddDays(6), added.WeekEndDate);
        _mockPlans.Verify(x => x.Add(It.IsAny<WeeklyMealPlan>()), Times.Once);
        VerifySaved(Times.Once());
    }

    [Fact]
    public async Task CreateWeeklyMealPlan_WithItems_AddsItemsToPlan()
    {
        SimulateMealIncludeOnSave();
        DateOnly start = Monday.AddDays(14);
        WeeklyMealPlan request = new()
        {
            WeekStartDate = start,
            Items =
            [
                new MealPlanItem
                {
                    Date = start,
                    SortOrder = 0,
                    MealId = PancakesId,
                    Type = MealPlanItemType.Meal,
                    Status = MealPlanItemStatus.Planned
                },
                new MealPlanItem
                {
                    Date = start.AddDays(2),
                    SortOrder = 1,
                    MealId = CurryId,
                    Type = MealPlanItemType.Meal,
                    Status = MealPlanItemStatus.Planned
                }
            ]
        };

            await _service.CreateWeeklyMealPlan(request, TestContext.Current.CancellationToken);

        WeeklyMealPlan added = Assert.Single(_plans, p => p.WeekStartDate == start);
        Assert.Collection(
            added.Items.OrderBy(i => i.SortOrder),
            i =>
            {
                Assert.Equal(start, i.Date);
                Assert.Equal(0, i.SortOrder);
                Assert.Equal(PancakesId, i.MealId);
            },
            i =>
            {
                Assert.Equal(start.AddDays(2), i.Date);
                Assert.Equal(1, i.SortOrder);
                Assert.Equal(CurryId, i.MealId);
            });
        VerifySaved(Times.Once());
    }
    
    [Fact]
    public async Task CreateWeeklyMealPlan_WithRestaurantAndPreparedMealItems_KeepsItemFields()
    {
        WeeklyMealPlan request = new()
        {
            WeekStartDate = Monday.AddDays(14), Items = [RestaurantItem(), PreparedMealItem()]
        };

        WeeklyMealPlan result = await _service.CreateWeeklyMealPlan(request, TestContext.Current.CancellationToken);

        AssertRestaurantAndPreparedMealItems(result);
        VerifySaved(Times.Once());
    }

    [Theory]
    [InlineData(2026, 11, 17)] // Tuesday
    [InlineData(2026, 11, 21)] // Saturday
    [InlineData(2026, 11, 22)] // Sunday
    public async Task CreateWeeklyMealPlan_NotMonday_ThrowsAndDoesNotAdd(int year, int month, int day)
    {
        DateOnly start = new(year, month, day);
        WeeklyMealPlan request = new() { WeekStartDate = start };

        InvalidWeekStartDateException ex =
            await Assert.ThrowsAsync<InvalidWeekStartDateException>(() =>
                _service.CreateWeeklyMealPlan(request, TestContext.Current.CancellationToken));

        Assert.Contains(start.ToString(), ex.Message);
        _mockPlans.Verify(x => x.Add(It.IsAny<WeeklyMealPlan>()), Times.Never);
        VerifySaved(Times.Never());
    }

    [Fact]
    public async Task CreateWeeklyMealPlan_PlanAlreadyExistsForWeek_ThrowsAndDoesNotAdd()
    {
        WeeklyMealPlan request = new() { WeekStartDate = Monday };

        WeeklyMealPlanAlreadyExistsException ex =
            await Assert.ThrowsAsync<WeeklyMealPlanAlreadyExistsException>(() =>
                _service.CreateWeeklyMealPlan(request, TestContext.Current.CancellationToken));

        Assert.Contains(Monday.ToString(), ex.Message);
        Assert.Equal(2, _plans.Count);
        _mockPlans.Verify(x => x.Add(It.IsAny<WeeklyMealPlan>()), Times.Never);
        VerifySaved(Times.Never());
    }

    #endregion

    #region UpdateWeeklyMealPlan

    [Fact]
    public async Task UpdateWeeklyMealPlan_ReplacesItemsSavesAndReturnsReloadedPlan()
    {
        SimulateMealIncludeOnSave();
        List<MealPlanItem> originalItems = _plans.Single(p => p.Id == PlanId).Items.ToList();

        WeeklyMealPlan request = new()
        {
            WeekStartDate = Monday,
            Items =
            [
                new MealPlanItem
                {
                    Date = Monday.AddDays(3),
                    SortOrder = 0,
                    MealId = LasagnaId,
                    Type = MealPlanItemType.Meal,
                    Status = MealPlanItemStatus.Planned
                },
                new MealPlanItem
                {
                    Date = Monday.AddDays(2),
                    SortOrder = 0,
                    MealId = CurryId,
                    Type = MealPlanItemType.Meal,
                    Status = MealPlanItemStatus.Planned
                }
            ]
        };

        WeeklyMealPlan result =
            await _service.UpdateWeeklyMealPlan(PlanId, request, TestContext.Current.CancellationToken);

        WeeklyMealPlan plan = _plans.Single(p => p.Id == PlanId);
        Assert.Equal(2, plan.Items.Count);
        Assert.DoesNotContain(plan.Items, originalItems.Contains);

        Assert.Equal(PlanId, result.Id);
        Assert.Collection(
            result.Items.OrderBy(i => i.Date),
            i =>
            {
                Assert.Equal(Monday.AddDays(2), i.Date);
                Assert.Equal("Curry", i.Meal?.Name);
            },
            i =>
            {
                Assert.Equal(Monday.AddDays(3), i.Date);
                Assert.Equal("Lasagna", i.Meal?.Name);
            });
        VerifySaved(Times.Once());
    }

    [Fact]
    public async Task UpdateWeeklyMealPlan_WithRestaurantAndPreparedMealItems_KeepsItemFields()
    {
        WeeklyMealPlan request = new()
        {
            WeekStartDate = Monday, Items = [RestaurantItem(), PreparedMealItem()]
        };

        WeeklyMealPlan result =
            await _service.UpdateWeeklyMealPlan(PlanId, request, TestContext.Current.CancellationToken);

        AssertRestaurantAndPreparedMealItems(result);
        VerifySaved(Times.Once());
    }

    [Fact]
    public async Task UpdateWeeklyMealPlan_ChangesWeekStartAndRecalculatesWeekEnd()
    {
        SimulateMealIncludeOnSave();
        DateOnly newStart = Monday.AddDays(28);
        WeeklyMealPlan request = new() { WeekStartDate = newStart };

        WeeklyMealPlan result =
            await _service.UpdateWeeklyMealPlan(PlanId, request, TestContext.Current.CancellationToken);

        WeeklyMealPlan plan = _plans.Single(p => p.Id == PlanId);
        Assert.Equal(newStart, plan.WeekStartDate);
        Assert.Equal(newStart.AddDays(6), plan.WeekEndDate);
        Assert.Equal(newStart, result.WeekStartDate);
        Assert.Equal(newStart.AddDays(6), result.WeekEndDate);
    }

    [Fact]
    public async Task UpdateWeeklyMealPlan_WithNoItems_ClearsAllItems()
    {
        SimulateMealIncludeOnSave();
        WeeklyMealPlan request = new() { WeekStartDate = Monday };

        WeeklyMealPlan result =
            await _service.UpdateWeeklyMealPlan(PlanId, request, TestContext.Current.CancellationToken);

        Assert.Empty(_plans.Single(p => p.Id == PlanId).Items);
        Assert.Empty(result.Items);
        VerifySaved(Times.Once());
    }

    [Fact]
    public async Task UpdateWeeklyMealPlan_DoesNotAffectOtherPlans()
    {
        SimulateMealIncludeOnSave();
        WeeklyMealPlan request = new()
        {
            WeekStartDate = Monday,
            Items = [new MealPlanItem
                {
                    Date = Monday,
                    SortOrder = 0,
                    MealId = CurryId,
                    Type = MealPlanItemType.Meal,
                    Status = MealPlanItemStatus.Planned
                }
            ]
        };

        await _service.UpdateWeeklyMealPlan(PlanId, request, TestContext.Current.CancellationToken);

        WeeklyMealPlan other = _plans.Single(p => p.Id == OtherPlanId);
        Assert.Equal(NextMonday, other.WeekStartDate);
        Assert.Empty(other.Items);
    }

    [Fact]
    public async Task UpdateWeeklyMealPlan_NotFound_ThrowsAndDoesNotSave()
    {
        Guid id = Guid.NewGuid();
        WeeklyMealPlan request = new() { WeekStartDate = Monday };

        WeeklyMealPlanNotFoundException ex =
            await Assert.ThrowsAsync<WeeklyMealPlanNotFoundException>(() =>
                _service.UpdateWeeklyMealPlan(id, request, TestContext.Current.CancellationToken));

        Assert.Contains(id.ToString(), ex.Message);
        VerifySaved(Times.Never());
    }

    #endregion

    #region Item validation

    public static TheoryData<MealPlanItemType, bool, bool, bool> InvalidItems()
    {
        return new TheoryData<MealPlanItemType, bool, bool, bool>
        {
            // No source
            { MealPlanItemType.Meal, false, false, false },
            { MealPlanItemType.Leftovers, false, false, false },
            { MealPlanItemType.Freezer, false, false, false },
            { MealPlanItemType.Custom, false, false, false },
            // More than one source
            { MealPlanItemType.Meal, true, true, false },
            { MealPlanItemType.Leftovers, true, false, true },
            // Source does not match the type
            { MealPlanItemType.Meal, false, true, false },
            { MealPlanItemType.Restaurant, false, false, true },
            { MealPlanItemType.PreparedMeal, true, false, false }
        };
    }

    private static MealPlanItem ItemWithSources(
        MealPlanItemType type,
        bool hasMeal,
        bool hasRestaurant,
        bool hasPreparedMeal)
    {
        return new MealPlanItem
        {
            Type = type,
            MealId = hasMeal
                ? CurryId
                : null,
            RestaurantId = hasRestaurant
                ? RestaurantId
                : null,
            PreparedMealId = hasPreparedMeal
                ? PreparedMealId
                : null,
            Status = MealPlanItemStatus.Planned
        };
    }

    [Theory]
    [MemberData(nameof(InvalidItems))]
    public async Task CreateWeeklyMealPlan_InvalidItem_ThrowsAndDoesNotAdd(
        MealPlanItemType type,
        bool hasMeal,
        bool hasRestaurant,
        bool hasPreparedMeal)
    {
        WeeklyMealPlan request = new()
        {
            WeekStartDate = Monday.AddDays(14),
            Items = [ItemWithSources(type, hasMeal, hasRestaurant, hasPreparedMeal)]
        };

        await Assert.ThrowsAsync<InvalidMealPlanItemException>(() =>
            _service.CreateWeeklyMealPlan(request, TestContext.Current.CancellationToken));

        _mockPlans.Verify(x => x.Add(It.IsAny<WeeklyMealPlan>()), Times.Never);
        VerifySaved(Times.Never());
    }

    [Theory]
    [MemberData(nameof(InvalidItems))]
    public async Task UpdateWeeklyMealPlan_InvalidItem_ThrowsAndKeepsExistingItems(
        MealPlanItemType type,
        bool hasMeal,
        bool hasRestaurant,
        bool hasPreparedMeal)
    {
        WeeklyMealPlan request = new()
        {
            WeekStartDate = Monday,
            Items = [ItemWithSources(type, hasMeal, hasRestaurant, hasPreparedMeal)]
        };

        await Assert.ThrowsAsync<InvalidMealPlanItemException>(() =>
            _service.UpdateWeeklyMealPlan(PlanId, request, TestContext.Current.CancellationToken));

        Assert.Equal(3, _plans.Single(p => p.Id == PlanId).Items.Count);
        VerifySaved(Times.Never());
    }

    [Theory]
    [InlineData(MealPlanItemType.Leftovers, true, false, false)]
    [InlineData(MealPlanItemType.Freezer, false, false, true)]
    [InlineData(MealPlanItemType.Custom, false, true, false)]
    public async Task CreateWeeklyMealPlan_FlexibleTypeWithOneSource_Saves(
        MealPlanItemType type,
        bool hasMeal,
        bool hasRestaurant,
        bool hasPreparedMeal)
    {
        WeeklyMealPlan request = new()
        {
            WeekStartDate = Monday.AddDays(14),
            Items = [ItemWithSources(type, hasMeal, hasRestaurant, hasPreparedMeal)]
        };

        WeeklyMealPlan result = await _service.CreateWeeklyMealPlan(request, TestContext.Current.CancellationToken);

        Assert.Equal(type, Assert.Single(result.Items).Type);
        VerifySaved(Times.Once());
    }

    private static MealPlanItem ItemWithMissingSource(MealPlanItemType type)
    {
        Guid missingId = new("a1b2c3d4-0000-0000-0000-000000000099");

        return new MealPlanItem
        {
            Type = type,
            MealId = type == MealPlanItemType.Meal
                ? missingId
                : null,
            RestaurantId = type == MealPlanItemType.Restaurant
                ? missingId
                : null,
            PreparedMealId = type == MealPlanItemType.PreparedMeal
                ? missingId
                : null,
            Status = MealPlanItemStatus.Planned
        };
    }

    [Theory]
    [InlineData(MealPlanItemType.Meal)]
    [InlineData(MealPlanItemType.Restaurant)]
    [InlineData(MealPlanItemType.PreparedMeal)]
    public async Task CreateWeeklyMealPlan_SourceDoesNotExist_ThrowsAndDoesNotAdd(MealPlanItemType type)
    {
        // The valid items make sure one missing source is enough to reject the plan.
        WeeklyMealPlan request = new()
        {
            WeekStartDate = Monday.AddDays(14),
            Items = [RestaurantItem(), PreparedMealItem(), ItemWithMissingSource(type)]
        };

        InvalidMealPlanItemException ex =
            await Assert.ThrowsAsync<InvalidMealPlanItemException>(() =>
                _service.CreateWeeklyMealPlan(request, TestContext.Current.CancellationToken));

        Assert.Contains("does not exist", ex.Message);
        _mockPlans.Verify(x => x.Add(It.IsAny<WeeklyMealPlan>()), Times.Never);
        VerifySaved(Times.Never());
    }

    [Theory]
    [InlineData(MealPlanItemType.Meal)]
    [InlineData(MealPlanItemType.Restaurant)]
    [InlineData(MealPlanItemType.PreparedMeal)]
    public async Task UpdateWeeklyMealPlan_SourceDoesNotExist_ThrowsAndKeepsExistingItems(MealPlanItemType type)
    {
        WeeklyMealPlan request = new()
        {
            WeekStartDate = Monday,
            Items = [RestaurantItem(), PreparedMealItem(), ItemWithMissingSource(type)]
        };

        InvalidMealPlanItemException ex =
            await Assert.ThrowsAsync<InvalidMealPlanItemException>(() =>
                _service.UpdateWeeklyMealPlan(PlanId, request, TestContext.Current.CancellationToken));

        Assert.Contains("does not exist", ex.Message);
        Assert.Equal(3, _plans.Single(p => p.Id == PlanId).Items.Count);
        VerifySaved(Times.Never());
    }

    #endregion

    #region DeleteWeeklyMealPlan

    [Fact]
    public async Task DeleteWeeklyMealPlan_RemovesPlanAndSaves()
    {
        WeeklyMealPlan plan = _plans.Single(p => p.Id == PlanId);

        await _service.DeleteWeeklyMealPlan(PlanId, TestContext.Current.CancellationToken);

        _mockPlans.Verify(x => x.Remove(plan), Times.Once);
        Assert.DoesNotContain(plan, _plans);
        Assert.Single(_plans);
        VerifySaved(Times.Once());
    }

    [Fact]
    public async Task DeleteWeeklyMealPlan_NotFound_ThrowsAndDoesNotRemove()
    {
        Guid id = Guid.NewGuid();

        WeeklyMealPlanNotFoundException ex =
            await Assert.ThrowsAsync<WeeklyMealPlanNotFoundException>(() =>
                _service.DeleteWeeklyMealPlan(id, TestContext.Current.CancellationToken));

        Assert.Contains(id.ToString(), ex.Message);
        _mockPlans.Verify(x => x.Remove(It.IsAny<WeeklyMealPlan>()), Times.Never);
        Assert.Equal(2, _plans.Count);
        VerifySaved(Times.Never());
    }

    #endregion
}
