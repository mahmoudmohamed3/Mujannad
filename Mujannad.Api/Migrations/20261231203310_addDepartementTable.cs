using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Mujannad.Api.Migrations;

/// <inheritdoc />
public partial class _20261231203310_addDepartementTable : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<bool>(
            name: "IsDeleted",
            table: "Batches",
            type: "bit",
            nullable: false,
            defaultValue: false,
            oldClrType: typeof(bool),
            oldType: "bit");

        migrationBuilder.CreateTable(
            name: "Departements",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Type = table.Column<int>(type: "int", nullable: false),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Departements", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Departements_Name",
            table: "Departements",
            column: "Name",
            unique: true,
            filter: "[IsDeleted] = 0");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Departements");

        migrationBuilder.AlterColumn<bool>(
            name: "IsDeleted",
            table: "Batches",
            type: "bit",
            nullable: false,
            oldClrType: typeof(bool),
            oldType: "bit",
            oldDefaultValue: false);
    }
}
