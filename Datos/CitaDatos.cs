using System.Data;
using System.Data.SqlClient;
using CentroSaludIbarra.Models;

namespace CentroSaludIbarra.Datos
{
    public class CitaDatos
    {
        private Conexion _conexion = new Conexion();

        public DataTable ObtenerTodos()
        {
            using (SqlConnection cn = _conexion.AbrirConexion())
            {
                string consulta = "SELECT c.CitaId, c.PacienteId, p.Nombre, c.Fecha, c.Motivo " +
                                   "FROM Citas c INNER JOIN Pacientes p ON c.PacienteId = p.PacienteId";
                SqlDataAdapter da = new SqlDataAdapter(consulta, cn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public bool Crear(Cita c)
        {
            using (SqlConnection cn = _conexion.AbrirConexion())
            {
                string consulta = "INSERT INTO Citas (PacienteId, Fecha, Motivo) VALUES (@PacienteId, @Fecha, @Motivo)";
                using (SqlCommand cmd = new SqlCommand(consulta, cn))
                {
                    cmd.Parameters.AddWithValue("@PacienteId", c.PacienteId);
                    cmd.Parameters.AddWithValue("@Fecha", c.Fecha);
                    cmd.Parameters.AddWithValue("@Motivo", c.Motivo ?? "");
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool Actualizar(Cita c)
        {
            using (SqlConnection cn = _conexion.AbrirConexion())
            {
                string consulta = "UPDATE Citas SET PacienteId=@PacienteId, Fecha=@Fecha, Motivo=@Motivo WHERE CitaId=@Id";
                using (SqlCommand cmd = new SqlCommand(consulta, cn))
                {
                    cmd.Parameters.AddWithValue("@Id", c.CitaId);
                    cmd.Parameters.AddWithValue("@PacienteId", c.PacienteId);
                    cmd.Parameters.AddWithValue("@Fecha", c.Fecha);
                    cmd.Parameters.AddWithValue("@Motivo", c.Motivo ?? "");
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool Eliminar(int citaId)
        {
            using (SqlConnection cn = _conexion.AbrirConexion())
            {
                string consulta = "DELETE FROM Citas WHERE CitaId=@Id";
                using (SqlCommand cmd = new SqlCommand(consulta, cn))
                {
                    cmd.Parameters.AddWithValue("@Id", citaId);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}
