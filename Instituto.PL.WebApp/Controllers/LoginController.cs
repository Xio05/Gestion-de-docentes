using Microsoft.AspNetCore.Mvc;
using Instituto.PL.WebApp.Models;

namespace Instituto.PL.WebApp.Controllers
{
    // Controlador que maneja el login y logout del sistema
    public class LoginController : Controller
    {
        // Método GET: Muestra la página de login
        public IActionResult Index()
        {
            if (TempData["Success"] != null)
            {
                ViewBag.Success = TempData["Success"].ToString();
            }
            return View("Login"); // Retorna la vista Login.cshtml
        }

        // Método POST: Procesa el formulario de login
        [HttpPost]
        public IActionResult Index(string correo, string password)
        {
            // Crea instancia del modelo de usuario
            var usuarioModel = new UsuarioModel();
            
            // Llama al método Login que valida credenciales en la BD
            var usuario = usuarioModel.Login(correo, password);

            // Si el usuario existe (credenciales correctas)
            if (usuario != null)
            {
                // Guarda el correo del usuario en la sesión
                HttpContext.Session.SetString("Usuario", usuario.UsuarioCorreo);
                
                // Guarda el rol del usuario en la sesión
                HttpContext.Session.SetString("Rol", usuario.Rol?.RolNombre ?? "");
                
                // Redirige según el rol del usuario
                if (usuario.UsuarioCorreo == "admin@inst.local")
                {
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    return RedirectToAction("Index", "VistasCursos");
                }
            }
            else
            {
                // Si las credenciales son incorrectas, muestra mensaje de error
                ViewBag.Error = "Credenciales incorrectas";
                return View("Login"); // Vuelve a mostrar el formulario de login
            }
        }

        // Método GET: Muestra la página de registro
        public IActionResult Registro()
        {
            return View();
        }

        // Método POST: Procesa el formulario de registro
        [HttpPost]
        public IActionResult Registro(string correo, string password, string confirmarPassword)
        {
            // Validar que las contraseñas coincidan
            if (password != confirmarPassword)
            {
                ViewBag.Error = "Las contraseñas no coinciden";
                ViewBag.Correo = correo;
                return View("Registro"); // Explícitamente retornar la vista Registro
            }

            var usuarioModel = new UsuarioModel();
            
            // Intentar crear el usuario
            if (usuarioModel.CrearUsuario(correo, password))
            {
                TempData["Success"] = "Usuario creado exitosamente. Ahora puedes iniciar sesión.";
                return RedirectToAction("Index", "Login");
            }
            else
            {
                ViewBag.Error = "Error al crear el usuario. El correo ya existe o hay un problema en el sistema.";
                ViewBag.Correo = correo;
                return View("Registro"); // Explícitamente retornar la vista Registro
            }
        }

        // Método para cerrar sesión
        public IActionResult Logout()
        {
            // Limpia todos los datos de la sesión
            HttpContext.Session.Clear();
            
            // Redirige de nuevo al login
            return RedirectToAction("Index");
        }
    }
}
