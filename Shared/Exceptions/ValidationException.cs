namespace GestionHotel.Compartidos.Exceptions
{
    public class ValidationException : Exception
    {
        public IEnumerable<string> Errores { get; }
        public ValidationException(IEnumerable<string> errores)
        : base("Se produjeron errores de validación.")
        {
            Errores = errores;
        }
    }
}
