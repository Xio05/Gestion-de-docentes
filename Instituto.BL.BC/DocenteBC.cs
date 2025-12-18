using Instituto.BL.BE;
using Instituto.DL.DALC;

namespace Instituto.BL.BC
{
    public class DocenteBC
    {
        private DocenteDALC docenteDALC = new DocenteDALC();
        
        public List<DocenteBE> ListarDocentes()
        {
            return docenteDALC.ListarDocentes();
        }
        
        public int InsertarDocente(DocenteBE docente)
        {
            return docenteDALC.InsertarDocente(docente);
        }
        
        public DocenteBE ObtenerDocentePorID(int id)
        {
            return docenteDALC.ObtenerDocentePorID(id);
        }
        
        public int ActualizarDocente(DocenteBE docente)
        {
            return docenteDALC.ActualizarDocente(docente);
        }
        
        public bool TieneCursosAsignados(int docenteId)
        {
            return docenteDALC.TieneCursosAsignados(docenteId);
        }
        
        public int EliminarDocente(int id)
        {
            return docenteDALC.EliminarDocente(id);
        }
    }
}
