namespace GestionHotel.Entidades.Clientes
{
    public class Cliente
    {
        public int Id { get; set; }
        public required string Nombre { get; set; }
        public required string Apellido { get; set; }
        public required string Identificacion { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string UsuarioCreacionId { get; set; } = null!;

        public DateTime? FechaModificacion { get; set; }

        public string? UsuarioModificacionId { get; set; }
        public DateTime? FechaDesactivacion { get; set; }

        public string? UsuarioDesactivacionId { get; set; }
        public bool Activo {  get; set; }

    }
}
