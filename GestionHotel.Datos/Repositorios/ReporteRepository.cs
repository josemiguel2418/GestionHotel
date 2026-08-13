using GestionHotel.Compartidos.Enums;
using GestionHotel.Datos.DataContext;
using GestionHotel.Datos.Repositorios.Interfaces;
using GestionHotel.Negocio.Dtos;
using Microsoft.EntityFrameworkCore;

namespace GestionHotel.Datos.Repositorios
{
    public class ReporteRepository : IReporteRepository
    {
        private readonly ApplicationDbContext _context;

        public ReporteRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<List<ReporteAlquilerDiarioDTO>> ObtenerReservasPorMesAsync(int anio,int mes)
        {
            var fechaInicio = new DateTime(anio, mes, 1);
            var fechaFin = fechaInicio.AddMonths(1);
            return await _context.
                        Reservas
                        .Where(r =>
                        r.EstadoReservaId != (int)EstadoReservaEnum.Cancelada &&
                        r.FechaEntrada >= fechaInicio &&
                        r.FechaEntrada < fechaFin).
                        GroupBy(r => r.FechaEntrada.Date).
                        Select(g => new ReporteAlquilerDiarioDTO
                        {
                            Fecha = g.Key,
                            CantidadAlquileres = g.Count(),
                            TotalDinero = g.Sum(r => r.Precio)
                        }).
                        OrderBy(r => r.Fecha)
                        .ToListAsync();
        }
    }
}
