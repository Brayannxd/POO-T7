using System;
using System.Windows.Forms;
using CentroSaludIbarra.Datos;
using CentroSaludIbarra.Models;

namespace CentroSaludIbarra.Forms
{
    public partial class FormPacientes : Form
    {
        private PacienteDatos _pacienteDatos = new PacienteDatos();
        private int _idSeleccionado = 0;

        public FormPacientes()
        {
            InitializeComponent();
            Load += FormPacientes_Load;
        }

        private void FormPacientes_Load(object sender, EventArgs e)
        {
            CargarDatos();
        }

        private void CargarDatos()
        {
            dgv.DataSource = _pacienteDatos.ObtenerTodos();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            var paciente = new Paciente
            {
                Nombre = txtNombre.Text,
                Cedula = txtCedula.Text,
                Telefono = txtTelefono.Text
            };

            _pacienteDatos.Crear(paciente);
            CargarDatos();
            Limpiar();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (_idSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un paciente de la lista.");
                return;
            }

            var paciente = new Paciente
            {
                PacienteId = _idSeleccionado,
                Nombre = txtNombre.Text,
                Cedula = txtCedula.Text,
                Telefono = txtTelefono.Text
            };

            _pacienteDatos.Actualizar(paciente);
            CargarDatos();
            Limpiar();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (_idSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un paciente de la lista.");
                return;
            }

            _pacienteDatos.Eliminar(_idSeleccionado);
            CargarDatos();
            Limpiar();
        }

        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var fila = dgv.Rows[e.RowIndex];
            _idSeleccionado = Convert.ToInt32(fila.Cells["PacienteId"].Value);
            txtNombre.Text = fila.Cells["Nombre"].Value.ToString();
            txtCedula.Text = fila.Cells["Cedula"].Value.ToString();
            txtTelefono.Text = fila.Cells["Telefono"].Value?.ToString();
        }

        private void Limpiar()
        {
            txtNombre.Clear();
            txtCedula.Clear();
            txtTelefono.Clear();
            _idSeleccionado = 0;
        }
    }
}
