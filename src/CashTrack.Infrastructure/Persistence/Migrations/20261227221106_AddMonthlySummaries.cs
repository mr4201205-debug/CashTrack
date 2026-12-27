using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CashTrack.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261227221106_AddMonthlySummaries : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "MonthlySummaries",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Year = table.Column<int>(type: "int", nullable: false),
                Month = table.Column<int>(type: "int", nullable: false),
                Budget = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                TotalSpent = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                CashbackTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                ExpenseCount = table.Column<int>(type: "int", nullable: false),
                BreakdownJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MonthlySummaries", x => x.Id);
                table.CheckConstraint("CK_MonthlySummaries_Month", "[Month] BETWEEN 1 AND 12");
                table.CheckConstraint("CK_MonthlySummaries_Totals", "[TotalSpent] >= 0 AND [CashbackTotal] >= 0 AND [ExpenseCount] >= 0");
                table.ForeignKey(
                    name: "FK_MonthlySummaries_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_MonthlySummaries_UserId_Year_Month",
            table: "MonthlySummaries",
            columns: new[] { "UserId", "Year", "Month" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "MonthlySummaries");
    }
}
