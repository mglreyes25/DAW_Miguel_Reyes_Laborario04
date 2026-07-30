using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CalzadoInnovador.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OrdenesProduccion",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    NumeroOrden = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    NombreProducto = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    CantidadAProducir = table.Column<int>(type: "INTEGER", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "TEXT", nullable: false),
                    FechaEntregaEstimada = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Observaciones = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrdenesProduccion", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ProcesosFabricacion",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nombre = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Descripcion = table.Column<string>(type: "TEXT", maxLength: 300, nullable: true),
                    DuracionEstimadaHoras = table.Column<decimal>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProcesosFabricacion", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OrdenesProcesos",
                columns: table => new
                {
                    OrdenProduccionId = table.Column<int>(type: "INTEGER", nullable: false),
                    ProcesoFabricacionId = table.Column<int>(type: "INTEGER", nullable: false),
                    Completado = table.Column<bool>(type: "INTEGER", nullable: false),
                    FechaCompletado = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrdenesProcesos", x => new { x.OrdenProduccionId, x.ProcesoFabricacionId });
                    table.ForeignKey(
                        name: "FK_OrdenesProcesos_OrdenesProduccion_OrdenProduccionId",
                        column: x => x.OrdenProduccionId,
                        principalTable: "OrdenesProduccion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrdenesProcesos_ProcesosFabricacion_ProcesoFabricacionId",
                        column: x => x.ProcesoFabricacionId,
                        principalTable: "ProcesosFabricacion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "ProcesosFabricacion",
                columns: new[] { "Id", "Descripcion", "DuracionEstimadaHoras", "Nombre" },
                values: new object[,]
                {
                    { 1, "Corte de piezas de cuero/tela", 2m, "Corte" },
                    { 2, "Unión de piezas cortadas", 3m, "Costura" },
                    { 3, "Ensamble de suela y corte", 2.5m, "Ensamblado" },
                    { 4, "Inspección final del producto", 1m, "Control de calidad" },
                    { 5, "Empaque para distribución", 0.5m, "Empaque" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesProcesos_ProcesoFabricacionId",
                table: "OrdenesProcesos",
                column: "ProcesoFabricacionId");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesProduccion_NumeroOrden",
                table: "OrdenesProduccion",
                column: "NumeroOrden",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProcesosFabricacion_Nombre",
                table: "ProcesosFabricacion",
                column: "Nombre",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrdenesProcesos");

            migrationBuilder.DropTable(
                name: "OrdenesProduccion");

            migrationBuilder.DropTable(
                name: "ProcesosFabricacion");
        }
    }
}
