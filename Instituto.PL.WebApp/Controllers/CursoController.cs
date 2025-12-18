using Instituto.BL.BE;
using Instituto.PL.WebApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace Instituto.PL.WebApp.Controllers
{
    public class CursoController : Controller
    {
        CursoModel cursoModel = new CursoModel();

        // ✅ Vista principal que lista los cursos
        public IActionResult Index()
        {
            var listaCursos = cursoModel.listarCursos();
            return View("Curso", listaCursos);
        }

        // ❌ Ya no necesitas esta (antes duplicaba función)
        public IActionResult Curso()
        {
            var listaCursos = cursoModel.listarCursos();
            return View(listaCursos);
        }

        // ============================================================
        // NUEVO CURSO (GET)
        // ============================================================
        public IActionResult NuevoCurso()
        {
            ViewBag.Docentes = cursoModel.listarDocentes();
            return View();
        }

        // ============================================================
        // NUEVO CURSO (POST)
        // ============================================================
        [HttpPost]
        public IActionResult NuevoCurso(string nombre, int creditos,
                                        int docenteID, int estadoID)
        {
            CursoBE curso = new CursoBE
            {
                cursoNombre = nombre,
                cursoCreditos = creditos,
                docenteBE = new DocenteBE { DocenteID = docenteID },
                estadoBE = new EstadoBE { EstadoID = estadoID }
            };

            int id = cursoModel.insertarCurso(curso);

            if (id > 0)
                return RedirectToAction("Curso");

            TempData["msg"] = "No se pudo registrar el curso";
            return View();
        }


        public IActionResult Eliminar(int cursoID)
        {
            bool resultado = cursoModel.eliminarCurso(cursoID);

            TempData["msg"] = resultado
                ? "Curso eliminado correctamente"
                : "No se pudo eliminar, intente luego";

            return RedirectToAction("Curso");
        }

        public IActionResult Editar(int id)
        {
            var usuario = HttpContext.Session.GetString("Usuario");
            if (string.IsNullOrEmpty(usuario)) return RedirectToAction("Index", "Login");

            var cursoModel = new CursoModel();
            var curso = cursoModel.listarCursos().FirstOrDefault(c => c.cursoID == id);
            if (curso == null) { TempData["msg"] = "No se encontró el curso"; return RedirectToAction("Curso"); }

            ViewBag.Docentes = cursoModel.listarDocentes();
            return View("EditarCurso", curso);
        }

        [HttpPost]
        public IActionResult Editar(int cursoID, string nombre, int creditos, int docenteID, int estadoID)
        {
            var cursoModel = new CursoModel();

            CursoBE curso = new CursoBE
            {
                cursoID = cursoID,
                cursoNombre = nombre,
                cursoCreditos = creditos,

                docenteBE = new DocenteBE()
                {
                    DocenteID = docenteID
                },

                estadoBE = new EstadoBE()
                {
                    EstadoID = estadoID
                }
            };

            cursoModel.actualizarCurso(curso);

            return RedirectToAction("Curso");
        }

    }
}
