using GestionHotel.Datos.Users;
using GestionHotel.Negocio.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace GestionHotel.Negocio.Servicios.Interfaces
{
    public interface IUsuarioService
    {
        Task Registrar(UsuarioCreacionDTO modeloCreacionDTO, string usuarioCreacionId);
        Task<List<UsuarioDetalleDTO>> ObtenerTodosAsync();
        Task<UsuarioDTO> ObtenerPorIdAsync(string id);
        Task BorrarAsync(string id, string usuarioDesactivacionId);
        Task EditarAsync(UsuarioEdicionDTO modeloEdicionDTO, string usuarioEdicionId);
        Task<bool> PuedeIniciarSesion(string email);
        Task<List<RolDTO>> ObtenerRolesAsync();
        Task<string?> ObtenerRolUsuarioIdAsync(string usuarioId);
        Task CambiarRol(RolUsuarioAsignacionDTO modelo);
        Task CambiarPassword(CambiarPasswordDTO cambiarPasswordDTO, string usuarioId);
        Task ResetearPasswordDTO(ResetearPasswordDTO resetearPasswordDTO);
    }
}
