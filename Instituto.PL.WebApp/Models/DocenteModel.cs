using Instituto.BL.BC;
using Instituto.BL.BE;

namespace Instituto.PL.WebApp.Models
{
    public class DocenteModel
    {
        private DocenteBC docenteBC = new DocenteBC();
        
        public List<DocenteBE> ListarDocentes()
        {
            return docenteBC.ListarDocentes();
        }
        
        public int InsertarDocente(DocenteBE docente)
        {
            return docenteBC.InsertarDocente(docente);
        }
        
        public DocenteBE ObtenerDocentePorID(int id)
        {
            return docenteBC.ObtenerDocentePorID(id);
        }
        
        public int ActualizarDocente(DocenteBE docente)
        {
            return docenteBC.ActualizarDocente(docente);
        }
        
        public bool TieneCursosAsignados(int docenteId)
        {
            return docenteBC.TieneCursosAsignados(docenteId);
        }
        
        public int EliminarDocente(int id)
        {
            return docenteBC.EliminarDocente(id);
        }
    }
}
