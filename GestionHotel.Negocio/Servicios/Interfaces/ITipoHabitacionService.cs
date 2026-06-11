using GestionHotel.Negocio.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace GestionHotel.Negocio.Servicios.Interfaces
{
    public interface ITipoHabitacionService
    {
        Task<List<TipoHabitacionDTO>> ObtenerTodosAsync();
        Task<TipoHabitacionDTO> ObtenerPorIdAsync(int id);
        Task InsertarAsync(TipoHabitacionCreacionDTO modeloCreacionDTO);
        Task EditarAsync(TipoHabitacionEdicionDTO modeloEdicionDTO);
        Task EliminarAsync(int id);
        Task<List<OpcionDTO>> ObtenerOpcionesAsync();
    }
}
