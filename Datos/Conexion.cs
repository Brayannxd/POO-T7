using System.Data.SqlClient;

namespace CentroSaludIbarra.Datos
{
    public class Conexion
    {
        private readonly string cadenaConexion =
            "Server=BRAYAN\\SQLEXPRESS;Database=CentroSaludIbarra;Integrated Security=True;";

        public SqlConnection AbrirConexion()
        {
            SqlConnection cn = new SqlConnection(cadenaConexion);
            cn.Open();
            return cn;
        }
    }
}
