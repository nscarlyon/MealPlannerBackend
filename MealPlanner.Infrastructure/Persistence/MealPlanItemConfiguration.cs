using MealPlanner.Infrastructure.Entities.MealPlan;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MealPlanner.Infrastructure.Persistence;

public class MealPlanItemConfiguration : IEntityTypeConfiguration<MealPlanItem>
{
    public void Configure(EntityTypeBuilder<MealPlanItem> builder)
    {
        builder.ToTable("MealPlanItems", table =>
        {
            table.HasCheckConstraint(
                "CK_MealPlanItem_ExactlyOneSource",
                """
                (
                    CASE WHEN MealId IS NOT NULL THEN 1 ELSE 0 END +
                    CASE WHEN PreparedMealId IS NOT NULL THEN 1 ELSE 0 END +
                    CASE WHEN RestaurantId IS NOT NULL THEN 1 ELSE 0 END
                ) = 1
                """);
        });
    }
}