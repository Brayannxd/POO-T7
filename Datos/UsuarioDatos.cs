using System.Data.SqlClient;
using CentroSaludIbarra.Models;

namespace CentroSaludIbarra.Datos
{
    public class UsuarioDatos
    {
        private Conexion _conexion = new Conexion();

        // Busca el usuario por nombre y contraseña, devuelve null si no existe
        public Usuario ValidarLogin(string nombreUsuario, string contrasenia)
        {
            using (SqlConnection cn = _conexion.AbrirConexion())
            {
                string consulta = "SELECT UsuarioId, NombreUsuario, Contrasenia, Rol FROM Usuarios " +
                                   "WHERE NombreUsuario = @Usuario AND Contrasenia = @Clave";

                using (SqlCommand cmd = new SqlCommand(consulta, cn))
                {
                    cmd.Parameters.AddWithValue("@Usuario", nombreUsuario);
                    cmd.Parameters.AddWithValue("@Clave", contrasenia);

                    using (SqlDataReader lector = cmd.ExecuteReader())
                    {
                        if (lector.Read())
                        {
                            return new Usuario
                            {
                                UsuarioId = lector.GetInt32(0),
                                NombreUsuario = lector.GetString(1),
                                Contrasenia = lector.GetString(2),
                                Rol = lector.GetString(3)
                            };
                        }
                    }
                }
            }
            return null;
        }
    }
}
