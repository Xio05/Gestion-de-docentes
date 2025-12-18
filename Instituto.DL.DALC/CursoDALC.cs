using Instituto.BL.BE;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Instituto.DL.DALC
{
    public class CursoDALC
    {
        public List<CursoBE> listarCursos()
        {
            List<CursoBE> listaCursos = new List<CursoBE>();

            using (SqlConnection con = Conexion.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand("SP_ListarCurso", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    con.Open();
                    
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            CursoBE cursoBE = new CursoBE()
                            {
                                cursoID = dr.GetInt32("CursoID"),
                                cursoNombre = dr.GetString("CursoNombre"),
                                cursoCreditos = dr.GetInt32("Creditos"),
                                
                                docenteBE = new DocenteBE
                                {
                                    DocenteID = dr.IsDBNull("DocenteID") ? 0 : dr.GetInt32("DocenteID"),
                                    Nombre = dr.IsDBNull("DocenteNombre") ? "Sin asignar" : dr.GetString("DocenteNombre"),
                                    Apellido = dr.IsDBNull("DocenteApellido") ? "" : dr.GetString("DocenteApellido")
                                },
                                
                                estadoBE = new EstadoBE
                                {
                                    EstadoID = dr.GetInt32("EstadoID"),
                                    EstadoNombre = dr.GetString("EstadoNombre")
                                }
                            };
                            
                            listaCursos.Add(cursoBE);
                        }
                    }
                }
            }

            return listaCursos;
        }


        public int InsertarCurso(CursoBE cursoBE)
        {
            int idInsertado = -1;
            SqlConnection con = null;//sirve para la conexcon a la bd
            SqlCommand cmd = null;//para ejecutar comandos sql
            SqlDataReader dr = null;
            try
            {
                con = new SqlConnection();
                con = Conexion.GetConnection();
                con.Open();
                cmd = new SqlCommand("SP_InsertCurso", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CursoNombre", cursoBE.cursoNombre);
                cmd.Parameters.AddWithValue("@Creditos", cursoBE.cursoCreditos);
                cmd.Parameters.AddWithValue("@DocenteID", cursoBE.docenteBE.DocenteID);
                cmd.Parameters.AddWithValue("@EstadoID", cursoBE.estadoBE.EstadoID);

                SqlParameter id = new SqlParameter("@CursoID", SqlDbType.Int);
                id.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(id);

                cmd.ExecuteNonQuery();
                idInsertado = Convert.ToInt32(cmd.Parameters["@CursoID"].Value);
                con.Close();
            }
            catch (Exception E) { }
            return idInsertado;
        }

        public bool eliminarCurso(int cursoID)
        {
            bool eliminado = false;
            SqlConnection con = null;//sirve para la conexcon a la bd
            SqlCommand cmd = null;//para ejecutar comandos sql
            SqlDataReader dr = null;
            try
            {
                con = new SqlConnection();
                con = Conexion.GetConnection();
                con.Open();
                cmd = new SqlCommand("SP_DeleteCurso", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CursoID", cursoID);

                //parametro para obtener la respuesta del proc. almancenado
                SqlParameter parametroResultado = new SqlParameter("@Result", SqlDbType.Bit);
                parametroResultado.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(parametroResultado);

                //ahora ejecutas el comando sql
                cmd.ExecuteNonQuery();
                eliminado = Convert.ToBoolean(parametroResultado.Value);
            }
            catch { }
            return eliminado;
        }

        public int actualizarCurso(CursoBE cursoBE)
        {
            int r = 0;

            using (SqlConnection con = Conexion.GetConnection())
            using (SqlCommand cmd = new SqlCommand("SP_UpdateCurso", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@CursoID", cursoBE.cursoID);
                cmd.Parameters.AddWithValue("@CursoNombre", cursoBE.cursoNombre );
                cmd.Parameters.AddWithValue("@Creditos", cursoBE.cursoCreditos);
                cmd.Parameters.AddWithValue("@DocenteID", cursoBE.docenteBE.DocenteID);
                cmd.Parameters.AddWithValue("@EstadoID", cursoBE.estadoBE.EstadoID);


                con.Open();
                r = cmd.ExecuteNonQuery();
            }
            return r;
        }

        public List<CursoVistaBE> ListarCursosActivos()
        {
            List<CursoVistaBE> lista = new List<CursoVistaBE>();

            using (SqlConnection con = Conexion.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand("SP_ListarCursosActivos", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    con.Open();
                    
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new CursoVistaBE
                            {
                                CursoID = dr.GetInt32(0),
                                CursoNombre = dr.GetString(1),
                                Creditos = dr.GetInt32(2),
                                DocenteNombre = dr.GetString(3),
                                DocenteApellido = dr.GetString(4),
                                DocenteEspecialidad = dr.GetString(5)
                            });
                        }
                    }
                }
            }
            return lista;
        }
        



    }
}
