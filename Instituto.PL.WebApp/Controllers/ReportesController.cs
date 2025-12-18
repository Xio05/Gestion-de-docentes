using Microsoft.AspNetCore.Mvc;

namespace Instituto.PL.WebApp.Controllers
{
    public class ReportesController : Controller
    {
        public IActionResult Index()
        {
            var usuario = HttpContext.Session.GetString("Usuario");
            if (string.IsNullOrEmpty(usuario))
            {
                return RedirectToAction("Index", "Login");
            }
            
            return View();
        }
    }
}