using System.Data.SqlClient;

namespace _02_CRUD.Config
{
    public class conexion
    {
       
        private readonly string cadena_conexion =
            @"Server=DESKTOP-4BT9EAP\SQLEXPRESS01;Database=cuarto25m26;Trusted_Connection=True;TrustServerCertificate=True";

        public SqlConnection obtenerConexion()
        {
            SqlConnection sqlConnection = new SqlConnection(cadena_conexion);
            return sqlConnection;
        }
    }
}
