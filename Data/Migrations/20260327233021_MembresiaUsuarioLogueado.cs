using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ParkID.Data.Migrations
{
    /// <inheritdoc />
    public partial class MembresiaUsuarioLogueado : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TarifaIdTarifa",
                table: "Membresias",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UsuarioLogueado",
                table: "Membresias",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Membresias_TarifaIdTarifa",
                table: "Membresias",
                column: "TarifaIdTarifa");

            migrationBuilder.AddForeignKey(
                name: "FK_Membresias_Tarifas_TarifaIdTarifa",
                table: "Membresias",
                column: "TarifaIdTarifa",
                principalTable: "Tarifas",
                principalColumn: "IdTarifa");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Membresias_Tarifas_TarifaIdTarifa",
                table: "Membresias");

            migrationBuilder.DropIndex(
                name: "IX_Membresias_TarifaIdTarifa",
                table: "Membresias");

            migrationBuilder.DropColumn(
                name: "TarifaIdTarifa",
                table: "Membresias");

            migrationBuilder.DropColumn(
                name: "UsuarioLogueado",
                table: "Membresias");
        }
    }
}
