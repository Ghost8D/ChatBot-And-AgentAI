using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AI.Core.Migrations;

/// <inheritdoc />
public partial class _20261221223421_TablaPersonas : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Personas",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Nombre = table.Column<string>(type: "TEXT", nullable: false),
                Email = table.Column<string>(type: "TEXT", nullable: false),
                Salario = table.Column<decimal>(type: "TEXT", nullable: false),
                Activo = table.Column<bool>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Personas", x => x.Id);
            });

        migrationBuilder.InsertData(
            table: "Personas",
            columns: new[] { "Id", "Activo", "Email", "Nombre", "Salario" },
            values: new object[,]
            {
                { 1, true, "victor.may@hotmail.com", "Victor May", 5000m },
                { 2, false, "manuel.hernandez@hotmail.com", "Manuel Hernandez", 3000m },
                { 3, true, "manuel.hernandes@hotmail.com", "David Mendez", 4500m },
                { 4, true, "antonio.aguilar@hotmail.com", "Antonio Aguilar", 4500m },
                { 5, true, "Mario.aguilar@hotmail.com", "Mario Aguilar", 4800m }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Personas");
    }
}
