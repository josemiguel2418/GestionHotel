using Microsoft.AspNetCore.Mvc.Rendering;

namespace GestionHotel.UI.MVC.Models
{
    public interface ISeleccionHabitacionViewModel
    {
        IEnumerable<SelectListItem> Pisos { get; set; }
        IEnumerable<SelectListItem> TiposHabitaciones { get; set; }
    }
}
