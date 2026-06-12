namespace GestionHotel.Compartidos.Exceptions
{
    public class EntityNotFoundException : Exception
    {
        public string? NombrePropiedad { get; }

        public EntityNotFoundException(string mensaje)
        : base(mensaje)
        {
        }

        public EntityNotFoundException(string nombrePropiedad, string mensaje)
            : base(mensaje)
        {
            NombrePropiedad = nombrePropiedad;
        }
    }
}
