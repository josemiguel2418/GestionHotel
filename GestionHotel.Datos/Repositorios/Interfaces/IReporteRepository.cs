using GestionHotel.Negocio.Dtos;

namespace GestionHotel.Datos.Repositorios.Interfaces
{
    public interface IReporteRepository
    {
        Task<List<ReporteAlquilerDiarioDTO>> ObtenerReservasPorMesAsync(int anio, int mes);
    }
}
