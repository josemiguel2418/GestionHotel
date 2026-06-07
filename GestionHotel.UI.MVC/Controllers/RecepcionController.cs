using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestionHotel.UI.MVC.Controllers
{
    [Authorize]
    public class RecepcionController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }
        
    }
}
