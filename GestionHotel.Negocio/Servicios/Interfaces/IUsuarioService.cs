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
    }
}
