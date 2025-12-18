using Instituto.BL.BC;
using Instituto.BL.BE;

namespace Instituto.PL.WebApp.Models
{
    public class CursoVistaModel
    {
        private CursoBC cursoBC = new CursoBC();
        
        public List<CursoVistaBE> ListarCursosActivos()
        {
            return cursoBC.ListarCursosActivos();
        }
    }
}