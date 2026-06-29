using System;
using System.Windows.Forms;
using CentroSaludIbarra.Datos;
using CentroSaludIbarra.Models;

namespace CentroSaludIbarra.Forms
{
    public partial class FormCitas : Form
    {
        private CitaDatos _citaDatos = new CitaDatos();
        private int _idSeleccionado = 0;

        public FormCitas()
        {
            InitializeComponent();
            Load += FormCitas_Load;
        }

        private void FormCitas_Load(object sender, EventArgs e)
        {
            CargarDatos();
        }

        private void CargarDatos()
        {
            dgv.DataSource = _citaDatos.ObtenerTodos();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            var cita = new Cita
            {
                PacienteId = int.Parse(txtPacienteId.Text),
                Fecha = dtpFecha.Value,
                Motivo = txtMotivo.Text
            };

            _citaDatos.Crear(cita);
            CargarDatos();
            Limpiar();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (_idSeleccionado == 0)
            {
                MessageBox.Show("Seleccione una cita de la lista.");
                return;
            }

            var cita = new Cita
            {
                CitaId = _idSeleccionado,
                PacienteId = int.Parse(txtPacienteId.Text),
                Fecha = dtpFecha.Value,
                Motivo = txtMotivo.Text
            };

            _citaDatos.Actualizar(cita);
            CargarDatos();
            Limpiar();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (_idSeleccionado == 0)
            {
                MessageBox.Show("Seleccione una cita de la lista.");
                return;
            }

            _citaDatos.Eliminar(_idSeleccionado);
            CargarDatos();
            Limpiar();
        }

        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var fila = dgv.Rows[e.RowIndex];
            _idSeleccionado = Convert.ToInt32(fila.Cells["CitaId"].Value);
            txtPacienteId.Text = fila.Cells["PacienteId"].Value.ToString();
            dtpFecha.Value = Convert.ToDateTime(fila.Cells["Fecha"].Value);
            txtMotivo.Text = fila.Cells["Motivo"].Value?.ToString();
        }

        private void Limpiar()
        {
            txtPacienteId.Clear();
            txtMotivo.Clear();
            _idSeleccionado = 0;
        }
    }
}
