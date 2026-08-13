namespace GestionHotel.Negocio.Dtos
{
    public class ReporteAlquilerDiarioDTO
    {
        public DateTime Fecha {  get; set; }
        public int CantidadAlquileres { get; set; }
        public decimal TotalDinero { get; set; }
    }
}
