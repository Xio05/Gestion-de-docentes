using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Instituto.PL.WebApp.Models;

namespace Instituto.PL.WebApp.Controllers;

// Controlador principal del sistema (página de inicio)
public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    // Constructor que recibe el logger para registrar eventos
    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    // Método que muestra la página principal con el menú
    public IActionResult Index()
    {
        // Obtiene el usuario de la sesión
        var usuario = HttpContext.Session.GetString("Usuario");
        
        // Si no hay usuario en sesión, redirige al login
        if (string.IsNullOrEmpty(usuario))
        {
            return RedirectToAction("Index", "Login");
        }
        
        // Pasa los datos del usuario a la vista
        ViewBag.Usuario = usuario;
        ViewBag.Rol = HttpContext.Session.GetString("Rol");
        
        // Retorna la vista Index.cshtml
        return View();
    }

    // Método para manejar errores del sistema
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
