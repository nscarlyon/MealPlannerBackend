using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MealPlanner.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddMealPlanItemSources : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MealPlanItems_Meals_MealId",
                table: "MealPlanItems");

            migrationBuilder.AlterColumn<Guid>(
                name: "MealId",
                table: "MealPlanItems",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "Date",
                table: "MealPlanItems",
                type: "date",
                nullable: true,
                oldClrType: typeof(DateOnly),
                oldType: "date");

            migrationBuilder.AddColumn<Guid>(
                name: "PreparedMealId",
                table: "MealPlanItems",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "RestaurantId",
                table: "MealPlanItems",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "MealPlanItems",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Type",
                table: "MealPlanItems",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_MealPlanItems_PreparedMealId",
                table: "MealPlanItems",
                column: "PreparedMealId");

            migrationBuilder.CreateIndex(
                name: "IX_MealPlanItems_RestaurantId",
                table: "MealPlanItems",
                column: "RestaurantId");

            migrationBuilder.AddCheckConstraint(
                name: "CK_MealPlanItem_ExactlyOneSource",
                table: "MealPlanItems",
                sql: "(\n    CASE WHEN MealId IS NOT NULL THEN 1 ELSE 0 END +\n    CASE WHEN PreparedMealId IS NOT NULL THEN 1 ELSE 0 END +\n    CASE WHEN RestaurantId IS NOT NULL THEN 1 ELSE 0 END\n) = 1");

            migrationBuilder.AddForeignKey(
                name: "FK_MealPlanItems_Meals_MealId",
                table: "MealPlanItems",
                column: "MealId",
                principalTable: "Meals",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MealPlanItems_PreparedMeals_PreparedMealId",
                table: "MealPlanItems",
                column: "PreparedMealId",
                principalTable: "PreparedMeals",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MealPlanItems_Restaurants_RestaurantId",
                table: "MealPlanItems",
                column: "RestaurantId",
                principalTable: "Restaurants",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MealPlanItems_Meals_MealId",
                table: "MealPlanItems");

            migrationBuilder.DropForeignKey(
                name: "FK_MealPlanItems_PreparedMeals_PreparedMealId",
                table: "MealPlanItems");

            migrationBuilder.DropForeignKey(
                name: "FK_MealPlanItems_Restaurants_RestaurantId",
                table: "MealPlanItems");

            migrationBuilder.DropIndex(
                name: "IX_MealPlanItems_PreparedMealId",
                table: "MealPlanItems");

            migrationBuilder.DropIndex(
                name: "IX_MealPlanItems_RestaurantId",
                table: "MealPlanItems");

            migrationBuilder.DropCheckConstraint(
                name: "CK_MealPlanItem_ExactlyOneSource",
                table: "MealPlanItems");

            migrationBuilder.DropColumn(
                name: "PreparedMealId",
                table: "MealPlanItems");

            migrationBuilder.DropColumn(
                name: "RestaurantId",
                table: "MealPlanItems");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "MealPlanItems");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "MealPlanItems");

            migrationBuilder.AlterColumn<Guid>(
                name: "MealId",
                table: "MealPlanItems",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateOnly>(
                name: "Date",
                table: "MealPlanItems",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1),
                oldClrType: typeof(DateOnly),
                oldType: "date",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_MealPlanItems_Meals_MealId",
                table: "MealPlanItems",
                column: "MealId",
                principalTable: "Meals",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
