using Instituto.BL.BC;
using Instituto.BL.BE;

namespace Instituto.PL.WebApp.Models
{
    public class CursoModel
    {
        CursoBC cursoBC = new CursoBC();
        DocenteBC docenteBC = new DocenteBC();
        public List<CursoBE> listarCursos()
        {
            return cursoBC.listarCursos();
        }
        public int insertarCurso(CursoBE cursoBE)
        {
            return cursoBC.insertarCurso(cursoBE);
        }

        public bool eliminarCurso(int cursoID)
        {
            return cursoBC.eliminarCurso(cursoID);
        }

        public List<DocenteBE> listarDocentes()
        {
            return docenteBC.ListarDocentes(); 
        }

        public int actualizarCurso(CursoBE cursoBE)
        {
            return cursoBC.actualizarCurso(cursoBE);
        }

    }
}
