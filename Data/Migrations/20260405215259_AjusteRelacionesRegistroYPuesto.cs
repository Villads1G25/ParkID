using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ParkID.Data.Migrations
{
    /// <inheritdoc />
    public partial class AjusteRelacionesRegistroYPuesto : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "ValorPagado",
                table: "Registros",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TipoVehiculo",
                table: "Puestos",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Registros_IdPuesto",
                table: "Registros",
                column: "IdPuesto");

            migrationBuilder.CreateIndex(
                name: "IX_Registros_IdVehiculo",
                table: "Registros",
                column: "IdVehiculo");

            migrationBuilder.AddForeignKey(
                name: "FK_Registros_Puestos_IdPuesto",
                table: "Registros",
                column: "IdPuesto",
                principalTable: "Puestos",
                principalColumn: "IdPuesto",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Registros_Vehiculos_IdVehiculo",
                table: "Registros",
                column: "IdVehiculo",
                principalTable: "Vehiculos",
                principalColumn: "IdVehiculo",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Registros_Puestos_IdPuesto",
                table: "Registros");

            migrationBuilder.DropForeignKey(
                name: "FK_Registros_Vehiculos_IdVehiculo",
                table: "Registros");

            migrationBuilder.DropIndex(
                name: "IX_Registros_IdPuesto",
                table: "Registros");

            migrationBuilder.DropIndex(
                name: "IX_Registros_IdVehiculo",
                table: "Registros");

            migrationBuilder.DropColumn(
                name: "ValorPagado",
                table: "Registros");

            migrationBuilder.DropColumn(
                name: "TipoVehiculo",
                table: "Puestos");
        }
    }
}
