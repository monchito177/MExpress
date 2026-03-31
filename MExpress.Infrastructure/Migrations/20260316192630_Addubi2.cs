using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MExpress.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Addubi2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Ubigeo_Nivel_CodigoPadre",
                table: "Ubigeo");

            migrationBuilder.DropColumn(
                name: "CodigoPadre",
                table: "Ubigeo");

            migrationBuilder.DropColumn(
                name: "Nivel",
                table: "Ubigeo");

            migrationBuilder.DropColumn(
                name: "Nombre",
                table: "Ubigeo");

            migrationBuilder.AddColumn<string>(
                name: "CodigoDepartamento",
                table: "Ubigeo",
                type: "nvarchar(2)",
                maxLength: 2,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "CodigoDistrito",
                table: "Ubigeo",
                type: "nvarchar(6)",
                maxLength: 6,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "CodigoProvincia",
                table: "Ubigeo",
                type: "nvarchar(4)",
                maxLength: 4,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Departamento",
                table: "Ubigeo",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Distrito",
                table: "Ubigeo",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Provincia",
                table: "Ubigeo",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Ubigeo_CodigoDepartamento",
                table: "Ubigeo",
                column: "CodigoDepartamento");

            migrationBuilder.CreateIndex(
                name: "IX_Ubigeo_CodigoProvincia",
                table: "Ubigeo",
                column: "CodigoProvincia");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Ubigeo_CodigoDepartamento",
                table: "Ubigeo");

            migrationBuilder.DropIndex(
                name: "IX_Ubigeo_CodigoProvincia",
                table: "Ubigeo");

            migrationBuilder.DropColumn(
                name: "CodigoDepartamento",
                table: "Ubigeo");

            migrationBuilder.DropColumn(
                name: "CodigoDistrito",
                table: "Ubigeo");

            migrationBuilder.DropColumn(
                name: "CodigoProvincia",
                table: "Ubigeo");

            migrationBuilder.DropColumn(
                name: "Departamento",
                table: "Ubigeo");

            migrationBuilder.DropColumn(
                name: "Distrito",
                table: "Ubigeo");

            migrationBuilder.DropColumn(
                name: "Provincia",
                table: "Ubigeo");

            migrationBuilder.AddColumn<string>(
                name: "CodigoPadre",
                table: "Ubigeo",
                type: "nvarchar(4)",
                maxLength: 4,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Nivel",
                table: "Ubigeo",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Nombre",
                table: "Ubigeo",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Ubigeo_Nivel_CodigoPadre",
                table: "Ubigeo",
                columns: new[] { "Nivel", "CodigoPadre" });
        }
    }
}
