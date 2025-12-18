using Instituto.BL.BE;
using Instituto.DL.DALC;

namespace Instituto.BL.BC
{
    public class AlumnoBC
    {
        private AlumnoDALC alumnoDALC = new AlumnoDALC();

        public List<AlumnoBE> ListarAlumnos()
        {
            return alumnoDALC.ListarAlumnos();
        }

        public AlumnoBE ObtenerAlumnoPorID(int id)
        {
            return alumnoDALC.ObtenerAlumnoPorID(id);
        }

        public int InsertarAlumno(AlumnoBE alumno)
        {
            return alumnoDALC.InsertarAlumno(alumno);
        }

        public int ActualizarAlumno(AlumnoBE alumno)
        {
            return alumnoDALC.ActualizarAlumno(alumno);
        }

        public int EliminarAlumno(int id)
        {
            return alumnoDALC.EliminarAlumno(id);
        }
    }
}
