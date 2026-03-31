using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MExpress.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddUbigeo_fin : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Ubigeo_Codigo",
                table: "Ubigeo");

            migrationBuilder.DropIndex(
                name: "IX_Ubigeo_CodigoDepartamento",
                table: "Ubigeo");

            migrationBuilder.DropIndex(
                name: "IX_Ubigeo_CodigoProvincia",
                table: "Ubigeo");

            migrationBuilder.DropColumn(
                name: "Codigo",
                table: "Ubigeo");

            migrationBuilder.DropColumn(
                name: "CodigoDepartamento",
                table: "Ubigeo");

            migrationBuilder.DropColumn(
                name: "CodigoProvincia",
                table: "Ubigeo");

            migrationBuilder.RenameColumn(
                name: "CodigoDistrito",
                table: "Ubigeo",
                newName: "CodigoUbigeo");

            migrationBuilder.AlterColumn<string>(
                name: "Provincia",
                table: "Ubigeo",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Distrito",
                table: "Ubigeo",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.CreateIndex(
                name: "IX_Ubigeo_CodigoUbigeo",
                table: "Ubigeo",
                column: "CodigoUbigeo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Ubigeo_Departamento",
                table: "Ubigeo",
                column: "Departamento");

            migrationBuilder.CreateIndex(
                name: "IX_Ubigeo_Departamento_Provincia",
                table: "Ubigeo",
                columns: new[] { "Departamento", "Provincia" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Ubigeo_CodigoUbigeo",
                table: "Ubigeo");

            migrationBuilder.DropIndex(
                name: "IX_Ubigeo_Departamento",
                table: "Ubigeo");

            migrationBuilder.DropIndex(
                name: "IX_Ubigeo_Departamento_Provincia",
                table: "Ubigeo");

            migrationBuilder.RenameColumn(
                name: "CodigoUbigeo",
                table: "Ubigeo",
                newName: "CodigoDistrito");

            migrationBuilder.AlterColumn<string>(
                name: "Provincia",
                table: "Ubigeo",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Distrito",
                table: "Ubigeo",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Codigo",
                table: "Ubigeo",
                type: "nvarchar(6)",
                maxLength: 6,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "CodigoDepartamento",
                table: "Ubigeo",
                type: "nvarchar(2)",
                maxLength: 2,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "CodigoProvincia",
                table: "Ubigeo",
                type: "nvarchar(4)",
                maxLength: 4,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Ubigeo_Codigo",
                table: "Ubigeo",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Ubigeo_CodigoDepartamento",
                table: "Ubigeo",
                column: "CodigoDepartamento");

            migrationBuilder.CreateIndex(
                name: "IX_Ubigeo_CodigoProvincia",
                table: "Ubigeo",
                column: "CodigoProvincia");
        }
    }
}
