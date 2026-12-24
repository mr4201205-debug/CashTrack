using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CashTrack.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261224013644_AddRuleUserId : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<Guid>(
            name: "UserId",
            table: "CardCashbackRules",
            type: "uniqueidentifier",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "UserId",
            table: "CardCashbackRules");
    }
}
