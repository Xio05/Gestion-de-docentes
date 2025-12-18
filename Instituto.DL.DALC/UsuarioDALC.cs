using System.Data;
using System.Data.SqlClient;
using Instituto.BL.BE;

namespace Instituto.DL.DALC
{
    // Clase de acceso a datos para Usuario (DALC = Data Access Logic Component)
    public class UsuarioDALC
    {
        // Método que valida el login del usuario en la base de datos
        public UsuarioBE Login(string correo, string password)
        {
            // Inicializa el objeto usuario como null
            UsuarioBE usuario = null;
            
            // Abre conexión a la base de datos (using cierra automáticamente)
            using (SqlConnection con = Conexion.GetConnection())
            {
                // Crea comando para ejecutar el procedimiento almacenado SP_Login
                using (SqlCommand cmd = new SqlCommand("SP_Login", con))
                {
                    // Indica que es un procedimiento almacenado
                    cmd.CommandType = CommandType.StoredProcedure;
                    
                    // Agrega parámetros al procedimiento almacenado
                    cmd.Parameters.AddWithValue("@UsuarioCorreo", correo);
                    cmd.Parameters.AddWithValue("@UsuarioPassword", password);
                    
                    // Abre la conexión
                    con.Open();
                    
                    // Ejecuta el comando y lee los resultados
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        // Si encuentra un registro (usuario existe)
                        if (dr.Read())
                        {
                            // Crea el objeto UsuarioBE con los datos de la BD
                            usuario = new UsuarioBE
                            {
                                // Lee el ID del usuario
                                UsuarioID = dr.GetInt32("UsuarioID"),
                                
                                // Lee el correo del usuario
                                UsuarioCorreo = dr.GetString("UsuarioCorreo"),
                                
                                // Lee el RolID (puede ser null)
                                RolID = dr.IsDBNull("RolID") ? null : dr.GetInt32("RolID"),
                                
                                // Lee el EstadoID (puede ser null)
                                EstadoID = dr.IsDBNull("EstadoID") ? null : dr.GetInt32("EstadoID"),
                                
                                // Crea el objeto Rol con sus datos
                                Rol = new RolBE
                                {
                                    RolID = dr.IsDBNull("RolID") ? 0 : dr.GetInt32("RolID"),
                                    RolNombre = dr.IsDBNull("RolNombre") ? "" : dr.GetString("RolNombre")
                                },
                                
                                // Crea el objeto Estado con sus datos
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
            
            // Retorna el usuario (null si no se encontró)
            return usuario;
        }

        // Método para crear un nuevo usuario
        public bool CrearUsuario(string correo, string password)
        {
            try
            {
                using (SqlConnection con = Conexion.GetConnection())
                {
                    // Primero verificar si el correo ya existe
                    using (SqlCommand cmdCheck = new SqlCommand("SELECT COUNT(*) FROM Usuario WHERE UsuarioCorreo = @Correo", con))
                    {
                        cmdCheck.Parameters.AddWithValue("@Correo", correo);
                        con.Open();
                        int count = (int)cmdCheck.ExecuteScalar();
                        
                        if (count > 0)
                        {
                            return false; // El correo ya existe
                        }
                    }
                    
                    // Si no existe, crear el usuario
                    using (SqlCommand cmd = new SqlCommand("SP_InsertUsuario", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@UsuarioCorreo", correo);
                        cmd.Parameters.AddWithValue("@UsuarioPassword", password);
                        cmd.Parameters.AddWithValue("@EstadoID", 1); // Activo por defecto
                        cmd.Parameters.AddWithValue("@RolID", 3); // Secretaria por defecto
                        
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch
            {
                return false;
            }
        }
    }
}