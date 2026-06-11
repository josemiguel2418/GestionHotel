using GestionHotel.Entidades.Habitaciones;
using System;
using System.Collections.Generic;
using System.Text;

namespace GestionHotel.Datos.Repositorios.Interfaces
{
    public interface IHabitacionRepository
    {
        Task<List<Habitacion>> ObtenerTodosAsync();
        Task<Habitacion?> ObtenerPorIdAsync(int id);
        Task InsertarAsync(Habitacion habitacion);
        Task<bool> EditarAsync(Habitacion habitacion);
        Task<bool> EliminarAsync(int id);
        Task<bool> ExisteNumeroHabitacionAsync(int numeroHabitacion);
        Task<bool> ExisteNumeroHabitacionAsync(int id, int numeroHabitacion);
    }
}
