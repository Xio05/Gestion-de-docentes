using Microsoft.AspNetCore.Mvc;
using Instituto.PL.WebApp.Models;
using Instituto.BL.BE;

namespace Instituto.PL.WebApp.Controllers
{
    // Controlador para gestionar docentes
    public class DocenteController : Controller
    {
        // Muestra la lista de docentes
        public IActionResult Index()
        {
            // Verifica si hay usuario en sesión
            var usuario = HttpContext.Session.GetString("Usuario");
            if (string.IsNullOrEmpty(usuario))
            {
                return RedirectToAction("Index", "Login");
            }
            
            // Obtiene la lista de docentes de la BD
            var docenteModel = new DocenteModel();
            var docentes = docenteModel.ListarDocentes();
            
            return View("Docente", docentes);
        }
        
        // GET: Muestra el formulario para crear docente
        public IActionResult Crear()
        {
            var usuario = HttpContext.Session.GetString("Usuario");
            if (string.IsNullOrEmpty(usuario))
            {
                return RedirectToAction("Index", "Login");
            }
            
            return View("NuevoDocente");
        }
        
        // POST: Guarda el nuevo docente
        [HttpPost]
        public IActionResult Crear(string nombre, string apellido, string email, string telefono)
        {
            var docenteModel = new DocenteModel();
            
            DocenteBE docente = new DocenteBE
            {
                Nombre = nombre,
                Apellido = apellido,
                Especialidad = "Curso no asignado",
                Email = email,
                Telefono = telefono,
                EstadoID = 1 // Activo por defecto
            };
            
            docenteModel.InsertarDocente(docente);
            
            return RedirectToAction("Index");
        }
        
        // Ver detalles del docente
        public IActionResult Ver(int id)
        {
            var usuario = HttpContext.Session.GetString("Usuario");
            if (string.IsNullOrEmpty(usuario))
            {
                return RedirectToAction("Index", "Login");
            }
            
            var docenteModel = new DocenteModel();
            var docente = docenteModel.ObtenerDocentePorID(id);
            
            return View("VerDocente", docente);
        }
        
        // GET: Editar docente
        public IActionResult Editar(int id)
        {
            var usuario = HttpContext.Session.GetString("Usuario");
            if (string.IsNullOrEmpty(usuario))
            {
                return RedirectToAction("Index", "Login");
            }
            
            var docenteModel = new DocenteModel();
            var docente = docenteModel.ObtenerDocentePorID(id);
            
            return View("EditarDocente", docente);
        }
        
        // POST: Actualizar docente
        [HttpPost]
        public IActionResult Editar(int docenteID, string nombre, string apellido, string email, string telefono, int estadoID)
        {
            var docenteModel = new DocenteModel();
            
            // Obtener el docente actual para mantener la especialidad
            var docenteActual = docenteModel.ObtenerDocentePorID(docenteID);
            
            DocenteBE docente = new DocenteBE
            {
                DocenteID = docenteID,
                Nombre = nombre,
                Apellido = apellido,
                Especialidad = docenteActual.Especialidad, // Mantener especialidad actual
                Email = email,
                Telefono = telefono,
                EstadoID = estadoID
            };
            
            docenteModel.ActualizarDocente(docente);
            
            return RedirectToAction("Index");
        }
        
        // Borrar docente
        public IActionResult Borrar(int id)
        {
            var usuario = HttpContext.Session.GetString("Usuario");
            if (string.IsNullOrEmpty(usuario))
            {
                return RedirectToAction("Index", "Login");
            }
            
            var docenteModel = new DocenteModel();
            
            // Verificar si tiene cursos asignados
            if (docenteModel.TieneCursosAsignados(id))
            {
                TempData["MensajeError"] = "No se puede eliminar este docente porque tiene cursos asignados.";
                return RedirectToAction("Index");
            }
            
            docenteModel.EliminarDocente(id);
            TempData["MensajeExito"] = "Docente eliminado correctamente.";
            
            return RedirectToAction("Index");
        }
    }
}
