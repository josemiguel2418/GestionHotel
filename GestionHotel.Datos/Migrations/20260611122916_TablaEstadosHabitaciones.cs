using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestionHotel.Datos.Migrations
{
    /// <inheritdoc />
    public partial class TablaEstadosHabitaciones : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EstadosHabitaciones",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EstadosHabitaciones", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EstadosHabitaciones_Nombre",
                table: "EstadosHabitaciones",
                column: "Nombre",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EstadosHabitaciones");
        }
    }
}
