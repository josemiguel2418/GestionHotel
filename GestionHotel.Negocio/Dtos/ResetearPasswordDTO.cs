namespace GestionHotel.Negocio.Dtos
{
    public class ResetearPasswordDTO
    {
        public required string UsuarioId { get; set; }
        public required string NuevoPassword { get; set; }
        public required string UsuarioModificacionId { get; set; }
    }
}

