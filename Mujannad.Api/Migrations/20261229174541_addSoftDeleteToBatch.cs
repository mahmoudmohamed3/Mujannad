using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Mujannad.Api.Migrations;

/// <inheritdoc />
public partial class _20261229174541_addSoftDeleteToBatch : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<bool>(
            name: "IsDeleted",
            table: "Batches",
            type: "bit",
            nullable: false,
            defaultValue: false);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "IsDeleted",
            table: "Batches");
    }
}
