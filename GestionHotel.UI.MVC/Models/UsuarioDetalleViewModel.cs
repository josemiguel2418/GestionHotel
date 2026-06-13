namespace GestionHotel.UI.MVC.Models
{
    public class UsuarioDetalleViewModel
    {
        public required string Id { get; set; }
        public required string Email { get; set; }
        public List<string> Roles { get; set; } = [];
    }
}
