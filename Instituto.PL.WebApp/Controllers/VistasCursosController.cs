using Microsoft.AspNetCore.Mvc;
using Instituto.PL.WebApp.Models;

namespace Instituto.PL.WebApp.Controllers
{
    public class VistasCursosController : Controller
    {
        public IActionResult Index()
        {
            // Verificar si hay sesión activa
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("Usuario")))
            {
                return RedirectToAction("Index", "Login");
            }
            
            var cursoModel = new CursoVistaModel();
            var cursosActivos = cursoModel.ListarCursosActivos();
            
            return View(cursosActivos);
        }
    }
}