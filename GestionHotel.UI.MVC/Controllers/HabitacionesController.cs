using Microsoft.AspNetCore.Mvc;

namespace GestionHotel.UI.MVC.Controllers
{
    public class HabitacionesController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
    }
}
