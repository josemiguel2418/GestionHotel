namespace GestionHotel.Datos.Repositorios.Interfaces
{
    public interface IApplicationUserRepository
    {
        Task<bool> DesactivarUsuarioAsync(string id, string usuarioDesactivacionId);
    }
}
