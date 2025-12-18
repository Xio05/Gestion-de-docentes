using System.Data.SqlClient;

namespace Instituto.DL.DALC
{
    public class Conexion
    {
        private static string cadenaConexion =
            "Server=Family;Database=InstitutoBD;Integrated Security=True;TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(cadenaConexion);
        }
    }
}