namespace CentroSaludIbarra.Forms
{
    partial class FormCitas
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtPacienteId = new System.Windows.Forms.TextBox();
            this.dtpFecha = new System.Windows.Forms.DateTimePicker();
            this.txtMotivo = new System.Windows.Forms.TextBox();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnActualizar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.SuspendLayout();

            var lblPaciente = new System.Windows.Forms.Label();
            lblPaciente.Text = "Paciente ID:";
            lblPaciente.Location = new System.Drawing.Point(10, 15);
            lblPaciente.Size = new System.Drawing.Size(80, 20);

            this.txtPacienteId.Location = new System.Drawing.Point(100, 12);
            this.txtPacienteId.Size = new System.Drawing.Size(100, 23);

            var lblFecha = new System.Windows.Forms.Label();
            lblFecha.Text = "Fecha:";
            lblFecha.Location = new System.Drawing.Point(10, 45);
            lblFecha.Size = new System.Drawing.Size(80, 20);

            this.dtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFecha.CustomFormat = "dd/MM/yyyy HH:mm";
            this.dtpFecha.Location = new System.Drawing.Point(100, 42);
            this.dtpFecha.Size = new System.Drawing.Size(200, 23);

            var lblMotivo = new System.Windows.Forms.Label();
            lblMotivo.Text = "Motivo:";
            lblMotivo.Location = new System.Drawing.Point(10, 75);
            lblMotivo.Size = new System.Drawing.Size(80, 20);

            this.txtMotivo.Location = new System.Drawing.Point(100, 72);
            this.txtMotivo.Size = new System.Drawing.Size(300, 23);

            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.Location = new System.Drawing.Point(100, 110);
            this.btnGuardar.Size = new System.Drawing.Size(90, 30);
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);

            this.btnActualizar.Text = "Actualizar";
            this.btnActualizar.Location = new System.Drawing.Point(200, 110);
            this.btnActualizar.Size = new System.Drawing.Size(90, 30);
            this.btnActualizar.Click += new System.EventHandler(this.btnActualizar_Click);

            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.Location = new System.Drawing.Point(300, 110);
            this.btnEliminar.Size = new System.Drawing.Size(90, 30);
            this.btnEliminar.BackColor = System.Drawing.Color.LightCoral;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);

            this.dgv.Location = new System.Drawing.Point(10, 155);
            this.dgv.Size = new System.Drawing.Size(500, 220);
            this.dgv.ReadOnly = true;
            this.dgv.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellClick);

            this.ClientSize = new System.Drawing.Size(520, 395);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                lblPaciente, txtPacienteId, lblFecha, dtpFecha, lblMotivo, txtMotivo,
                btnGuardar, btnActualizar, btnEliminar, dgv
            });
            this.Text = "Gestión de Citas";
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.TextBox txtPacienteId, txtMotivo;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.Button btnGuardar, btnActualizar, btnEliminar;
        private System.Windows.Forms.DataGridView dgv;
    }
}
