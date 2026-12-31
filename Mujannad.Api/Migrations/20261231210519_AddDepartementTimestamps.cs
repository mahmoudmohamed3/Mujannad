using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Mujannad.Api.Migrations;

/// <inheritdoc />
public partial class _20261231210519_AddDepartementTimestamps : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<DateTime>(
            name: "CreatedAt",
            table: "Departements",
            type: "datetime2",
            nullable: false,
            defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

        migrationBuilder.AddColumn<DateTime>(
            name: "UpdatedAt",
            table: "Departements",
            type: "datetime2",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "CreatedAt",
            table: "Departements");

        migrationBuilder.DropColumn(
            name: "UpdatedAt",
            table: "Departements");
    }
}
