namespace GestionHotel.Negocio.Dtos
{
    public class ClienteDetalleDTO
    {
        public int Id { get; set; }
        public required string Nombre { get; set; }
        public required string Apellido { get; set; }
    }
}
