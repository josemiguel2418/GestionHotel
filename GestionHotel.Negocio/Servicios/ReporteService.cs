using GestionHotel.Datos.Repositorios.Interfaces;
using GestionHotel.Negocio.Dtos;
using GestionHotel.Negocio.Servicios.Interfaces;

namespace GestionHotel.Negocio.Servicios
{
    public class ReporteService : IReporteService
    {
        private readonly IReporteRepository _reporteRepository;

        public ReporteService(IReporteRepository reporteRepository)
        {
            _reporteRepository = reporteRepository;
        }
        public async Task<List<ReporteAlquilerDiarioDTO>> ObtenerReservasPorMesAsync(int anio, int mes)
        {
            var reporte = await _reporteRepository.ObtenerReservasPorMesAsync(anio, mes);

            var fechaInicio = new DateTime(anio, mes, 1);
            var diasDelMes = DateTime.DaysInMonth(anio, mes);

            var resultado = Enumerable
                .Range(0, diasDelMes)
                .Select(i =>
                {
                    var fecha = fechaInicio.AddDays(i);

                    var dia = reporte
                        .FirstOrDefault(r => r.Fecha.Date == fecha.Date);

                    return new ReporteAlquilerDiarioDTO
                    {
                        Fecha = fecha,
                        CantidadAlquileres = dia?.CantidadAlquileres ?? 0,
                        TotalDinero = dia?.TotalDinero ?? 0
                    };
                })
                .ToList();

            return resultado;
        }
    }
}
