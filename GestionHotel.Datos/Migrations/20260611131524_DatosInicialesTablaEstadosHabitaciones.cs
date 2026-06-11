using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestionHotel.Datos.Migrations
{
    /// <inheritdoc />
    public partial class DatosInicialesTablaEstadosHabitaciones : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                SET IDENTITY_INSERT EstadosHabitaciones ON;

                INSERT INTO EstadosHabitaciones (Id, Nombre)
                VALUES
                (1, 'Disponible'),
                (2, 'Ocupada'),
                (3, 'Mantenimiento'),
                (4, 'Limpieza');

                SET IDENTITY_INSERT EstadosHabitaciones OFF;
                ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                DELETE FROM EstadosHabitaciones
                WHERE Id IN (1,2,3,4);
            ");
        }
    }
}
