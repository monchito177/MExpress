using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MExpress.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Clientes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RazonSocial = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Ruc = table.Column<string>(type: "nvarchar(11)", maxLength: 11, nullable: true),
                    NombreContacto = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Telefono = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    EsEmprendedor = table.Column<bool>(type: "bit", nullable: false),
                    EsCorporativo = table.Column<bool>(type: "bit", nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clientes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Motorizados",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NombreCompleto = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Dni = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: false),
                    Telefono = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    PlacaVehiculo = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Disponible = table.Column<bool>(type: "bit", nullable: false),
                    UltimaLatitud = table.Column<double>(type: "float", nullable: true),
                    UltimaLongitud = table.Column<double>(type: "float", nullable: true),
                    UltimaUbicacionEn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Motorizados", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Tarifas",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TipoServicio = table.Column<int>(type: "int", nullable: false),
                    DistritoOrigen = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DistritoDestino = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PrecioBase = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    PrecioPorKgAdicional = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    KgIncluido = table.Column<decimal>(type: "decimal(8,2)", precision: 8, scale: 2, nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tarifas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Pedidos",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CodigoTracking = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ClienteId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MotorizadoId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    NombreRemitente = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TelefonoRemitente = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    OrigenDepartamento = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    OrigenProvincia = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    OrigenDistrito = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    OrigenDireccion = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    OrigenReferencia = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    OrigenLatitud = table.Column<double>(type: "float", nullable: true),
                    OrigenLongitud = table.Column<double>(type: "float", nullable: true),
                    NombreDestinatario = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TelefonoDestinatario = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    DestinoDepartamento = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DestinoProvincia = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DestinoDistrito = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DestinoDireccion = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    DestinoReferencia = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    DestinoLatitud = table.Column<double>(type: "float", nullable: true),
                    DestinoLongitud = table.Column<double>(type: "float", nullable: true),
                    PesoKg = table.Column<decimal>(type: "decimal(8,2)", precision: 8, scale: 2, nullable: false),
                    LargoCm = table.Column<decimal>(type: "decimal(8,2)", precision: 8, scale: 2, nullable: false),
                    AnchoCm = table.Column<decimal>(type: "decimal(8,2)", precision: 8, scale: 2, nullable: false),
                    AltoCm = table.Column<decimal>(type: "decimal(8,2)", precision: 8, scale: 2, nullable: false),
                    DescripcionContenido = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    ValorDeclarado = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    TipoServicio = table.Column<int>(type: "int", nullable: false),
                    MontoFlete = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    MontoSeguro = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    MontoTotal = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    Estado = table.Column<int>(type: "int", nullable: false),
                    EstadoPago = table.Column<int>(type: "int", nullable: false),
                    FechaRegistro = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaEntregaEstimada = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FechaEntregaReal = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Observaciones = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pedidos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Pedidos_Clientes_ClienteId",
                        column: x => x.ClienteId,
                        principalTable: "Clientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Pedidos_Motorizados_MotorizadoId",
                        column: x => x.MotorizadoId,
                        principalTable: "Motorizados",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Trackings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PedidoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Estado = table.Column<int>(type: "int", nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Latitud = table.Column<double>(type: "float", nullable: true),
                    Longitud = table.Column<double>(type: "float", nullable: true),
                    FechaHora = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Trackings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Trackings_Pedidos_PedidoId",
                        column: x => x.PedidoId,
                        principalTable: "Pedidos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Clientes_Email",
                table: "Clientes",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Motorizados_Dni",
                table: "Motorizados",
                column: "Dni",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Motorizados_Email",
                table: "Motorizados",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Motorizados_PlacaVehiculo",
                table: "Motorizados",
                column: "PlacaVehiculo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Pedidos_ClienteId",
                table: "Pedidos",
                column: "ClienteId");

            migrationBuilder.CreateIndex(
                name: "IX_Pedidos_CodigoTracking",
                table: "Pedidos",
                column: "CodigoTracking",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Pedidos_MotorizadoId",
                table: "Pedidos",
                column: "MotorizadoId");

            migrationBuilder.CreateIndex(
                name: "IX_Tarifas_TipoServicio_DistritoOrigen_DistritoDestino",
                table: "Tarifas",
                columns: new[] { "TipoServicio", "DistritoOrigen", "DistritoDestino" });

            migrationBuilder.CreateIndex(
                name: "IX_Trackings_PedidoId",
                table: "Trackings",
                column: "PedidoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Tarifas");

            migrationBuilder.DropTable(
                name: "Trackings");

            migrationBuilder.DropTable(
                name: "Pedidos");

            migrationBuilder.DropTable(
                name: "Clientes");

            migrationBuilder.DropTable(
                name: "Motorizados");
        }
    }
}
