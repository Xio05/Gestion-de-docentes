using Microsoft.AspNetCore.Mvc;
using Instituto.PL.WebApp.Models;
using Instituto.BL.BE;

namespace Instituto.PL.WebApp.Controllers
{
    public class AlumnoController : Controller
    {
        // La lista completa
        public IActionResult Index()
        {
            var usuario = HttpContext.Session.GetString("Usuario");
            if (string.IsNullOrEmpty(usuario))
                return RedirectToAction("Index", "Login");

            var model = new AlumnoModel();
            var alumnos = model.ListarAlumnos();

            return View("Alumno", alumnos);
        }

        // GET: de Crear
        public IActionResult Crear()
        {
            var usuario = HttpContext.Session.GetString("Usuario");
            if (string.IsNullOrEmpty(usuario))
                return RedirectToAction("Index", "Login");

            return View("NuevoAlumno");
        }

        // POST: de Crear, aqui sale la vista
        [HttpPost]
        public IActionResult Crear(string nombre, string apellido, string dni)
        {
            var model = new AlumnoModel();

            AlumnoBE alumno = new AlumnoBE
            {
                Nombre = nombre,
                Apellido = apellido,
                DNI = dni,
                EstadoID = 1 // Activo por defecto
            };

            model.InsertarAlumno(alumno);

            return RedirectToAction("Index");
        }

        // Ver los detalles del alumno
        public IActionResult Ver(int id)
        {
            var usuario = HttpContext.Session.GetString("Usuario");
            if (string.IsNullOrEmpty(usuario))
                return RedirectToAction("Index", "Login");

            var model = new AlumnoModel();
            var alumno = model.ObtenerAlumnoPorID(id);

            return View("VerAlumno", alumno);
        }

        // GET: Editar
        public IActionResult Editar(int id)
        {
            var usuario = HttpContext.Session.GetString("Usuario");
            if (string.IsNullOrEmpty(usuario))
                return RedirectToAction("Index", "Login");

            var model = new AlumnoModel();
            var alumno = model.ObtenerAlumnoPorID(id);

            return View("EditarAlumno", alumno);
        }

        // POST: Editar
        [HttpPost]
        public IActionResult Editar(int alumnoID, string nombre, string apellido, string dni)
        {
            var model = new AlumnoModel();

            AlumnoBE alumno = new AlumnoBE
            {
                AlumnoID = alumnoID,
                Nombre = nombre,
                Apellido = apellido,
                DNI = dni,
                EstadoID = 1
            };

            model.ActualizarAlumno(alumno);

            return RedirectToAction("Index");
        }

        // Borra al Alumno
        public IActionResult Borrar(int id)
        {
            var usuario = HttpContext.Session.GetString("Usuario");
            if (string.IsNullOrEmpty(usuario))
                return RedirectToAction("Index", "Login");

            var model = new AlumnoModel();
            model.EliminarAlumno(id);

            return RedirectToAction("Index");
        }
    }
}
