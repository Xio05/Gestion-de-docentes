using System.Data;
using System.Data.SqlClient;
using Instituto.BL.BE;

namespace Instituto.DL.DALC
{
    public class DocenteDALC
    {
        // Obtiene la lista de todos los docentes
        public List<DocenteBE> ListarDocentes()
        {
            List<DocenteBE> lista = new List<DocenteBE>();
            
            using (SqlConnection con = Conexion.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand("SP_ListarDocente", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    con.Open();
                    
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            DocenteBE docente = new DocenteBE
                            {
                                DocenteID = dr.GetInt32("DocenteID"),
                                Nombre = dr.GetString("Nombre"),
                                Apellido = dr.GetString("Apellido"),
                                Especialidad = dr.IsDBNull("Especialidad") ? "" : dr.GetString("Especialidad"),
                                Email = dr.IsDBNull("Email") ? "" : dr.GetString("Email"),
                                Telefono = dr.IsDBNull("Telefono") ? "" : dr.GetString("Telefono"),
                                EstadoID = dr.IsDBNull("EstadoID") ? null : dr.GetInt32("EstadoID"),
                                CursosAsignados = dr.IsDBNull("CursosAsignados") ? "Sin cursos asignados" : dr.GetString("CursosAsignados"),
                                Estado = new EstadoBE
                                {
                                    EstadoID = dr.IsDBNull("EstadoID") ? 0 : dr.GetInt32("EstadoID"),
                                    EstadoNombre = dr.IsDBNull("EstadoNombre") ? "" : dr.GetString("EstadoNombre")
                                }
                            };
                            lista.Add(docente);
                        }
                    }
                }
            }
            
            return lista;
        }
        
        // Inserta un nuevo docente en la BD
        public int InsertarDocente(DocenteBE docente)
        {
            int resultado = 0;
            
            using (SqlConnection con = Conexion.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand("SP_InsertDocente", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Nombre", docente.Nombre);
                    cmd.Parameters.AddWithValue("@Apellido", docente.Apellido);
                    cmd.Parameters.AddWithValue("@Especialidad", docente.Especialidad);
                    cmd.Parameters.AddWithValue("@Email", docente.Email ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Telefono", docente.Telefono ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@EstadoID", docente.EstadoID ?? (object)DBNull.Value);
                    
                    con.Open();
                    resultado = cmd.ExecuteNonQuery();
                }
            }
            
            return resultado;
        }
        
        // Obtiene un docente por ID
        public DocenteBE ObtenerDocentePorID(int id)
        {
            DocenteBE docente = null;
            
            using (SqlConnection con = Conexion.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand("SELECT D.DocenteID, D.Nombre, D.Apellido, D.Especialidad, D.Email, D.Telefono, D.EstadoID, E.EstadoNombre FROM Docente D LEFT JOIN Estado E ON D.EstadoID = E.EstadoID WHERE D.DocenteID = @DocenteID", con))
                {
                    cmd.Parameters.AddWithValue("@DocenteID", id);
                    con.Open();
                    
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            docente = new DocenteBE
                            {
                                DocenteID = dr.GetInt32("DocenteID"),
                                Nombre = dr.GetString("Nombre"),
                                Apellido = dr.GetString("Apellido"),
                                Especialidad = dr.IsDBNull("Especialidad") ? "" : dr.GetString("Especialidad"),
                                Email = dr.IsDBNull("Email") ? "" : dr.GetString("Email"),
                                Telefono = dr.IsDBNull("Telefono") ? "" : dr.GetString("Telefono"),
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
            }
            
            return docente;
        }
        
        // Actualiza un docente
        public int ActualizarDocente(DocenteBE docente)
        {
            int resultado = 0;
            
            using (SqlConnection con = Conexion.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand("SP_UpdateDocente", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@DocenteID", docente.DocenteID);
                    cmd.Parameters.AddWithValue("@Nombre", docente.Nombre);
                    cmd.Parameters.AddWithValue("@Apellido", docente.Apellido);
                    cmd.Parameters.AddWithValue("@Especialidad", docente.Especialidad);
                    cmd.Parameters.AddWithValue("@Email", docente.Email ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Telefono", docente.Telefono ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@EstadoID", docente.EstadoID ?? (object)DBNull.Value);
                    
                    con.Open();
                    resultado = cmd.ExecuteNonQuery();
                }
            }
            
            return resultado;
        }
        
        // Verifica si el docente tiene cursos asignados
        public bool TieneCursosAsignados(int docenteId)
        {
            using (SqlConnection con = Conexion.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Curso WHERE DocenteID = @DocenteID", con))
                {
                    cmd.Parameters.AddWithValue("@DocenteID", docenteId);
                    con.Open();
                    int count = (int)cmd.ExecuteScalar();
                    return count > 0;
                }
            }
        }
        
        // Elimina un docente
        public int EliminarDocente(int id)
        {
            int resultado = 0;
            
            using (SqlConnection con = Conexion.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand("SP_DeleteDocente", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@DocenteID", id);
                    
                    con.Open();
                    resultado = cmd.ExecuteNonQuery();
                }
            }
            
            return resultado;
        }
    }
}
