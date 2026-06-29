using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CentroSaludIbarra.Models;

namespace CentroSaludIbarra.Datos
{
    public class PacienteDatos
    {
        private Conexion _conexion = new Conexion();

        public DataTable ObtenerTodos()
        {
            using (SqlConnection cn = _conexion.AbrirConexion())
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Pacientes", cn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public bool Crear(Paciente p)
        {
            using (SqlConnection cn = _conexion.AbrirConexion())
            {
                string consulta = "INSERT INTO Pacientes (Nombre, Cedula, Telefono) VALUES (@Nombre, @Cedula, @Telefono)";
                using (SqlCommand cmd = new SqlCommand(consulta, cn))
                {
                    cmd.Parameters.AddWithValue("@Nombre", p.Nombre);
                    cmd.Parameters.AddWithValue("@Cedula", p.Cedula);
                    cmd.Parameters.AddWithValue("@Telefono", p.Telefono ?? "");
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool Actualizar(Paciente p)
        {
            using (SqlConnection cn = _conexion.AbrirConexion())
            {
                string consulta = "UPDATE Pacientes SET Nombre=@Nombre, Cedula=@Cedula, Telefono=@Telefono WHERE PacienteId=@Id";
                using (SqlCommand cmd = new SqlCommand(consulta, cn))
                {
                    cmd.Parameters.AddWithValue("@Id", p.PacienteId);
                    cmd.Parameters.AddWithValue("@Nombre", p.Nombre);
                    cmd.Parameters.AddWithValue("@Cedula", p.Cedula);
                    cmd.Parameters.AddWithValue("@Telefono", p.Telefono ?? "");
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool Eliminar(int pacienteId)
        {
            using (SqlConnection cn = _conexion.AbrirConexion())
            {
                string consulta = "DELETE FROM Pacientes WHERE PacienteId=@Id";
                using (SqlCommand cmd = new SqlCommand(consulta, cn))
                {
                    cmd.Parameters.AddWithValue("@Id", pacienteId);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}
