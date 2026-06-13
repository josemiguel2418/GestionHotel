namespace GestionHotel.Negocio.Dtos
{
    public class UsuarioDetalleDTO
    {
        public required string Id { get; set; }
        public required string Email { get; set; }
        public List<string> Roles { get; set; } = [];
    }
}
