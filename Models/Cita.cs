using System;

namespace CentroSaludIbarra.Models
{
    public class Cita
    {
        public int CitaId { get; set; }
        public int PacienteId { get; set; }
        public DateTime Fecha { get; set; }
        public string Motivo { get; set; }
    }
}
