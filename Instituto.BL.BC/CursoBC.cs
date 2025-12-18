using Instituto.BL.BE;
using Instituto.DL.DALC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Instituto.BL.BC
{
    public class CursoBC
    {
        public CursoDALC cursoDALC = new CursoDALC();
        public List<CursoBE> listarCursos()
        {
            return cursoDALC.listarCursos();
        }

        public int insertarCurso(CursoBE cursoBE)
        {
            return cursoDALC.InsertarCurso(cursoBE);
        }

        public bool eliminarCurso(int cursoID)
        {
            return cursoDALC.eliminarCurso(cursoID);
        }
        public int actualizarCurso(CursoBE cursoBE)
        {
            return cursoDALC.actualizarCurso(cursoBE);
        }

        public List<CursoVistaBE> ListarCursosActivos()
        {
            return cursoDALC.ListarCursosActivos();
        }

    }
}
