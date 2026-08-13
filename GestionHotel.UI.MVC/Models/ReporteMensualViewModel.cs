using System.ComponentModel.DataAnnotations;

namespace GestionHotel.UI.MVC.Models
{
    public class ReporteMensualViewModel
    {
        [Range(1900, 9999,ErrorMessage = "El año debe estar entre {1} y {2}.")]
        public int Anio { get; set; }

        [Range(1, 12, ErrorMessage = "El mes debe estar entre 1 y 12.")]
        public int Mes { get; set; }
        public List<ReporteAlquilerDiarioViewModel> ReporteDiario { get; set; } = [];
    }
}
