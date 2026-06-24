using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestionHotel.Datos.Migrations
{
    /// <inheritdoc />
    public partial class DatosInicialesTablaEstadosReservas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"

                INSERT INTO EstadosReservas (Id, Nombre)
                VALUES
                (1, 'En curso'),
                (2, 'Finalizada'),
                (3, 'Cancelada');
                ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                DELETE FROM EstadosReservas
                WHERE Id IN (1,2,3);
            ");
        }
    }
}
