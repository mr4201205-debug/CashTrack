using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CashTrack.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261217022003_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Budgets",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Year = table.Column<int>(type: "int", nullable: false),
                Month = table.Column<int>(type: "int", nullable: false),
                Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Budgets", x => x.Id);
                table.CheckConstraint("CK_Budgets_Amount_Positive", "[Amount] > 0");
                table.CheckConstraint("CK_Budgets_Month", "[Month] BETWEEN 1 AND 12");
            });

        migrationBuilder.CreateTable(
            name: "Cards",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Nickname = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                IsArchived = table.Column<bool>(type: "bit", nullable: false),
                CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Cards", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "CardCashbackRules",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CardId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Category = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                RatePercent = table.Column<decimal>(type: "decimal(5,2)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CardCashbackRules", x => x.Id);
                table.CheckConstraint("CK_CardCashbackRules_Rate", "[RatePercent] >= 0 AND [RatePercent] <= 100");
                table.ForeignKey(
                    name: "FK_CardCashbackRules_Cards_CardId",
                    column: x => x.CardId,
                    principalTable: "Cards",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Expenses",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                PaymentMethod = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                CardId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                Category = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                Description = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                SpentOn = table.Column<DateOnly>(type: "date", nullable: false),
                CashbackRatePercent = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                CashbackAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                DeletedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Expenses", x => x.Id);
                table.CheckConstraint("CK_Expenses_Amount_Positive", "[Amount] > 0");
                table.CheckConstraint("CK_Expenses_Card_Matches_Method", "([PaymentMethod] = 'Credit' AND [CardId] IS NOT NULL) OR ([PaymentMethod] <> 'Credit' AND [CardId] IS NULL)");
                table.ForeignKey(
                    name: "FK_Expenses_Cards_CardId",
                    column: x => x.CardId,
                    principalTable: "Cards",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Budgets_UserId_Year_Month",
            table: "Budgets",
            columns: new[] { "UserId", "Year", "Month" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_CardCashbackRules_CardId_Category",
            table: "CardCashbackRules",
            columns: new[] { "CardId", "Category" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Cards_UserId",
            table: "Cards",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_Expenses_CardId",
            table: "Expenses",
            column: "CardId");

        migrationBuilder.CreateIndex(
            name: "IX_Expenses_UserId_SpentOn",
            table: "Expenses",
            columns: new[] { "UserId", "SpentOn" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Budgets");

        migrationBuilder.DropTable(
            name: "CardCashbackRules");

        migrationBuilder.DropTable(
            name: "Expenses");

        migrationBuilder.DropTable(
            name: "Cards");
    }
}
