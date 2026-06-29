namespace CentroSaludIbarra.Forms
{
    partial class FormPacientes
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.txtCedula = new System.Windows.Forms.TextBox();
            this.txtTelefono = new System.Windows.Forms.TextBox();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnActualizar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.SuspendLayout();

            string[] etiquetas = { "Nombre:", "Cédula:", "Teléfono:" };
            System.Windows.Forms.TextBox[] cajas = { txtNombre, txtCedula, txtTelefono };

            for (int i = 0; i < etiquetas.Length; i++)
            {
                var lbl = new System.Windows.Forms.Label();
                lbl.Text = etiquetas[i];
                lbl.Location = new System.Drawing.Point(10, 15 + i * 30);
                lbl.Size = new System.Drawing.Size(70, 20);
                this.Controls.Add(lbl);

                cajas[i].Location = new System.Drawing.Point(90, 12 + i * 30);
                cajas[i].Size = new System.Drawing.Size(200, 23);
                this.Controls.Add(cajas[i]);
            }

            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.Location = new System.Drawing.Point(90, 105);
            this.btnGuardar.Size = new System.Drawing.Size(90, 30);
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);

            this.btnActualizar.Text = "Actualizar";
            this.btnActualizar.Location = new System.Drawing.Point(190, 105);
            this.btnActualizar.Size = new System.Drawing.Size(90, 30);
            this.btnActualizar.Click += new System.EventHandler(this.btnActualizar_Click);

            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.Location = new System.Drawing.Point(290, 105);
            this.btnEliminar.Size = new System.Drawing.Size(90, 30);
            this.btnEliminar.BackColor = System.Drawing.Color.LightCoral;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);

            this.dgv.Location = new System.Drawing.Point(10, 150);
            this.dgv.Size = new System.Drawing.Size(460, 220);
            this.dgv.ReadOnly = true;
            this.dgv.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellClick);

            this.ClientSize = new System.Drawing.Size(480, 390);
            this.Controls.AddRange(new System.Windows.Forms.Control[] { btnGuardar, btnActualizar, btnEliminar, dgv });
            this.Text = "Gestión de Pacientes";
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.TextBox txtNombre, txtCedula, txtTelefono;
        private System.Windows.Forms.Button btnGuardar, btnActualizar, btnEliminar;
        private System.Windows.Forms.DataGridView dgv;
    }
}
