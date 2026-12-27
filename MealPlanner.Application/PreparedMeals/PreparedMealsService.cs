using MealPlanner.Application.Exceptions;
using MealPlanner.Infrastructure.Entities.PreparedMeals;
using MealPlanner.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace MealPlanner.Application.PreparedMeals;

public class PreparedMealsService(MealPlannerDbContext context) : IPreparedMealsService
{
    public async Task<PreparedMeal> GetPreparedMealById(Guid id, CancellationToken cancellationToken)
    {
        PreparedMeal? preparedMeal = await context.PreparedMeals
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return preparedMeal ?? throw new PreparedMealNotFoundException(id);
    }

    public async Task<(List<PreparedMeal> PreparedMeals, int TotalCount)> GetPaginatedPreparedMeals(
        PreparedMealQuery query,
        CancellationToken cancellationToken)
    {
        IQueryable<PreparedMeal> preparedMeals = context.PreparedMeals.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query.SearchTerm))
        {
            string term = query.SearchTerm.Trim();
            preparedMeals = preparedMeals.Where(x => x.Name.Contains(term));
        }

        if (query.FilterByCuisineTypeList.Count != 0)
        {
            preparedMeals = preparedMeals.Where(x => query.FilterByCuisineTypeList.Contains(x.Cuisine));
        }

        preparedMeals = query.IsDescending
            ? preparedMeals.OrderByDescending(x => x.Name).ThenBy(x => x.Id)
            : preparedMeals.OrderBy(x => x.Name).ThenBy(x => x.Id);

        int totalCount = await preparedMeals.CountAsync(cancellationToken);
        List<PreparedMeal> page = await preparedMeals
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(cancellationToken);

        return (page, totalCount);
    }

    public async Task<PreparedMeal> CreatePreparedMeal(
        PreparedMeal preparedMeal,
        CancellationToken cancellationToken)
    {
        preparedMeal.Vendor = await GetVendor(preparedMeal.VendorId, cancellationToken);

        context.PreparedMeals.Add(preparedMeal);
        await context.SaveChangesAsync(cancellationToken);

        return preparedMeal;
    }

    public async Task<PreparedMeal> UpdatePreparedMeal(
        Guid id,
        PreparedMeal request,
        CancellationToken cancellationToken)
    {
        PreparedMeal? preparedMeal = await context.PreparedMeals.FindAsync([id], cancellationToken);
        if (preparedMeal == null)
        {
            throw new PreparedMealNotFoundException(id);
        }

        preparedMeal.Vendor = await GetVendor(request.VendorId, cancellationToken);
        preparedMeal.VendorId = request.VendorId;
        preparedMeal.Name = request.Name;
        preparedMeal.Description = request.Description;
        preparedMeal.Cuisine = request.Cuisine;

        await context.SaveChangesAsync(cancellationToken);

        return preparedMeal;
    }

    public async Task DeletePreparedMeal(Guid id, CancellationToken cancellationToken)
    {
        PreparedMeal? preparedMeal = await context.PreparedMeals.FindAsync([id], cancellationToken);
        if (preparedMeal == null)
        {
            throw new PreparedMealNotFoundException(id);
        }

        preparedMeal.IsDeleted = true;
        await context.SaveChangesAsync(cancellationToken);
    }

    private async Task<Vendor> GetVendor(Guid vendorId, CancellationToken cancellationToken)
    {
        Vendor? vendor = await context.Vendors
            .FirstOrDefaultAsync(x => x.Id == vendorId, cancellationToken);

        return vendor ?? throw new VendorNotFoundException(vendorId);
    }
}
