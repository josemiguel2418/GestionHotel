using GestionHotel.Negocio.Dtos;

namespace GestionHotel.Negocio.Servicios.Interfaces
{
    public interface IReporteService
    {
        Task<List<ReporteAlquilerDiarioDTO>> ObtenerReservasPorMesAsync(int anio, int mes);
    }
}
