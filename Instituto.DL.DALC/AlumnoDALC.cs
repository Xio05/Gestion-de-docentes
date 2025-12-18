using System.Data;
using System.Data.SqlClient;
using Instituto.BL.BE;

namespace Instituto.DL.DALC
{
    public class AlumnoDALC
    {
        // Lista completa
        public List<AlumnoBE> ListarAlumnos()
        {
            var lista = new List<AlumnoBE>();

            using (SqlConnection con = Conexion.GetConnection())
            using (SqlCommand cmd = new SqlCommand("SP_ListarAlumno", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new AlumnoBE
                        {
                            AlumnoID = dr.GetInt32("AlumnoID"),
                            Nombre = dr.GetString("Nombre"),
                            Apellido = dr.GetString("Apellido"),
                            DNI = dr.IsDBNull("DNI") ? "" : dr.GetString("DNI"),
                            EstadoID = dr.IsDBNull("EstadoID") ? null : dr.GetInt32("EstadoID"),

                            Estado = new EstadoBE
                            {
                                EstadoID = dr.IsDBNull("EstadoID") ? 0 : dr.GetInt32("EstadoID"),
                                EstadoNombre = dr.IsDBNull("EstadoNombre") ? "" : dr.GetString("EstadoNombre")
                            }
                        });
                    }
                }
            }
            return lista;
        }

        // Obtine por el id
        public AlumnoBE ObtenerAlumnoPorID(int id)
        {
            AlumnoBE alumno = null;

            using (SqlConnection con = Conexion.GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                @"SELECT A.AlumnoID, A.Nombre, A.Apellido, A.DNI, A.EstadoID, 
                         E.EstadoNombre 
                  FROM Alumno A 
                  LEFT JOIN Estado E ON A.EstadoID = E.EstadoID
                  WHERE A.AlumnoID = @AlumnoID", con))
            {
                cmd.Parameters.AddWithValue("@AlumnoID", id);
                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        alumno = new AlumnoBE
                        {
                            AlumnoID = dr.GetInt32("AlumnoID"),
                            Nombre = dr.GetString("Nombre"),
                            Apellido = dr.GetString("Apellido"),
                            DNI = dr.IsDBNull("DNI") ? "" : dr.GetString("DNI"),
                            EstadoID = dr.IsDBNull("EstadoID") ? null : dr.GetInt32("EstadoID"),

                            Estado = new EstadoBE
                            {
                                EstadoID = dr.IsDBNull("EstadoID") ? 0 : dr.GetInt32("EstadoID"),
                                EstadoNombre = dr.IsDBNull("EstadoNombre") ? "" : dr.GetString("EstadoNombre")
                            }
                        };
                    }
                }
            }
            return alumno;
        }

        // crea nuevo alumno
        public int InsertarAlumno(AlumnoBE alumno)
        {
            int r = 0;

            using (SqlConnection con = Conexion.GetConnection())
            using (SqlCommand cmd = new SqlCommand("SP_InsertAlumno", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Nombre", alumno.Nombre);
                cmd.Parameters.AddWithValue("@Apellido", alumno.Apellido);
                cmd.Parameters.AddWithValue("@DNI", alumno.DNI);
                cmd.Parameters.AddWithValue("@EstadoID", alumno.EstadoID ?? (object)DBNull.Value);

                con.Open();
                r = cmd.ExecuteNonQuery();
            }
            return r;
        }

        // Actualiza al alumno
        public int ActualizarAlumno(AlumnoBE alumno)
        {
            int r = 0;

            using (SqlConnection con = Conexion.GetConnection())
            using (SqlCommand cmd = new SqlCommand("SP_UpdateAlumno", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@AlumnoID", alumno.AlumnoID);
                cmd.Parameters.AddWithValue("@Nombre", alumno.Nombre);
                cmd.Parameters.AddWithValue("@Apellido", alumno.Apellido);
                cmd.Parameters.AddWithValue("@DNI", alumno.DNI);
                cmd.Parameters.AddWithValue("@EstadoID", alumno.EstadoID ?? (object)DBNull.Value);

                con.Open();
                r = cmd.ExecuteNonQuery();
            }
            return r;
        }

        // Elimina al alumno
        public int EliminarAlumno(int id)
        {
            int r = 0;

            using (SqlConnection con = Conexion.GetConnection())
            using (SqlCommand cmd = new SqlCommand("SP_DeleteAlumno", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@AlumnoID", id);

                con.Open();
                r = cmd.ExecuteNonQuery();
            }
            return r;
        }
    }
}
