using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ParkID.Data.Migrations
{
    /// <inheritdoc />
    public partial class VehiculoUsuarioLogueado : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UsuarioLogueado",
                table: "Vehiculos",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UsuarioLogueado",
                table: "Vehiculos");
        }
    }
}
