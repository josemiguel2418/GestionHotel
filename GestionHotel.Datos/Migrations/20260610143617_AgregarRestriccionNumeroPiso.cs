using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestionHotel.Datos.Migrations
{
    /// <inheritdoc />
    public partial class AgregarRestriccionNumeroPiso : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddCheckConstraint(
                name: "CK_Piso_Numero_MayorQueCero",
                table: "Pisos",
                sql: "Numero > 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Piso_Numero_MayorQueCero",
                table: "Pisos");
        }
    }
}
