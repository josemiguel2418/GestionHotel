using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestionHotel.Datos.Migrations
{
    /// <inheritdoc />
    public partial class TablaHabitaciones : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Habitaciones",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NumeroHabitacion = table.Column<int>(type: "int", nullable: false),
                    EstadoHabitacionId = table.Column<int>(type: "int", nullable: false),
                    TipoHabitacionId = table.Column<int>(type: "int", nullable: false),
                    PisoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Habitaciones", x => x.Id);
                    table.CheckConstraint("CK_Habitaciones_NumeroHabitacion_MayorQueCero", "NumeroHabitacion > 0");
                    table.ForeignKey(
                        name: "FK_Habitaciones_EstadosHabitaciones_EstadoHabitacionId",
                        column: x => x.EstadoHabitacionId,
                        principalTable: "EstadosHabitaciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Habitaciones_Pisos_PisoId",
                        column: x => x.PisoId,
                        principalTable: "Pisos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Habitaciones_TiposHabitaciones_TipoHabitacionId",
                        column: x => x.TipoHabitacionId,
                        principalTable: "TiposHabitaciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Habitaciones_EstadoHabitacionId",
                table: "Habitaciones",
                column: "EstadoHabitacionId");

            migrationBuilder.CreateIndex(
                name: "IX_Habitaciones_NumeroHabitacion",
                table: "Habitaciones",
                column: "NumeroHabitacion",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Habitaciones_PisoId",
                table: "Habitaciones",
                column: "PisoId");

            migrationBuilder.CreateIndex(
                name: "IX_Habitaciones_TipoHabitacionId",
                table: "Habitaciones",
                column: "TipoHabitacionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Habitaciones");
        }
    }
}
