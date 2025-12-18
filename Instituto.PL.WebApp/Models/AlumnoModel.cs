using Instituto.BL.BC;
using Instituto.BL.BE;

namespace Instituto.PL.WebApp.Models
{
    public class AlumnoModel
    {
        private AlumnoBC alumnoBC = new AlumnoBC();

        public List<AlumnoBE> ListarAlumnos()
        {
            return alumnoBC.ListarAlumnos();
        }

        public AlumnoBE ObtenerAlumnoPorID(int id)
        {
            return alumnoBC.ObtenerAlumnoPorID(id);
        }

        public int InsertarAlumno(AlumnoBE alumno)
        {
            return alumnoBC.InsertarAlumno(alumno);
        }

        public int ActualizarAlumno(AlumnoBE alumno)
        {
            return alumnoBC.ActualizarAlumno(alumno);
        }

        public int EliminarAlumno(int id)
        {
            return alumnoBC.EliminarAlumno(id);
        }
    }
}
