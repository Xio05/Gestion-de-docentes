using Microsoft.AspNetCore.Mvc;
using Instituto.PL.WebApp.Models;
using Instituto.BL.BE;

namespace Instituto.PL.WebApp.Controllers
{
    public class ReporteController : Controller
    {
        public IActionResult Index(int? docenteID = null, int? cursoID = null)
        {
            var usuario = HttpContext.Session.GetString("Usuario");
            if (string.IsNullOrEmpty(usuario))
            {
                return RedirectToAction("Index", "Login");
            }
            
            var docenteModel = new DocenteModel();
            var cursoModel = new CursoModel();
            
            ViewBag.Docentes = docenteModel.ListarDocentes();
            ViewBag.Cursos = cursoModel.listarCursos();
            ViewBag.DocenteSeleccionado = docenteID;
            ViewBag.CursoSeleccionado = cursoID;
            
            // Filtrar docentes según selección
            var docentesFiltrados = docenteModel.ListarDocentes() ?? new List<DocenteBE>();
            if (docenteID.HasValue)
            {
                docentesFiltrados = docentesFiltrados.Where(d => d.DocenteID == docenteID.Value).ToList();
            }
            if (cursoID.HasValue)
            {
                var cursos = cursoModel.listarCursos() ?? new List<CursoBE>();
                var docentesConCurso = cursos.Where(c => c.cursoID == cursoID.Value)
                                           .Select(c => c.docenteBE?.DocenteID)
                                           .Where(id => id.HasValue)
                                           .Select(id => id.Value)
                                           .ToList();
                docentesFiltrados = docentesFiltrados.Where(d => docentesConCurso.Contains(d.DocenteID)).ToList();
            }
            
            ViewBag.Docentes = ViewBag.Docentes ?? new List<DocenteBE>();
            ViewBag.Cursos = ViewBag.Cursos ?? new List<CursoBE>();
            ViewBag.DocentesFiltrados = docentesFiltrados;
            ViewBag.TotalRegistros = docentesFiltrados.Count;
            
            // Datos para el gráfico
            var activos = docentesFiltrados.Count(d => d.EstadoID == 1);
            var inactivos = docentesFiltrados.Count(d => d.EstadoID == 2);
            ViewBag.DocentesActivos = activos;
            ViewBag.DocentesInactivos = inactivos;
            
            return View();
        }
    }
}