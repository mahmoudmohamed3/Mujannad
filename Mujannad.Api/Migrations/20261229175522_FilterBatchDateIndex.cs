using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Mujannad.Api.Migrations;

/// <inheritdoc />
public partial class _20261229175522_FilterBatchDateIndex : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Batches_Date",
            table: "Batches");

        migrationBuilder.CreateIndex(
            name: "IX_Batches_Date",
            table: "Batches",
            column: "Date",
            unique: true,
            filter: "[IsDeleted] = 0");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Batches_Date",
            table: "Batches");

        migrationBuilder.CreateIndex(
            name: "IX_Batches_Date",
            table: "Batches",
            column: "Date",
            unique: true);
    }
}
