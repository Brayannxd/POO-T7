namespace CentroSaludIbarra.Forms
{
    partial class FormMenu
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblBienvenida = new System.Windows.Forms.Label();
            this.panelMenu = new System.Windows.Forms.FlowLayoutPanel();
            this.btnPacientes = new System.Windows.Forms.Button();
            this.btnCitas = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.lblBienvenida.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblBienvenida.Location = new System.Drawing.Point(20, 15);
            this.lblBienvenida.Size = new System.Drawing.Size(400, 25);

            this.panelMenu.Location = new System.Drawing.Point(20, 55);
            this.panelMenu.Size = new System.Drawing.Size(400, 220);
            this.panelMenu.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;

            // Boton Pacientes: visible para Admin y Operador
            this.btnPacientes.Text = "Gestionar Pacientes";
            this.btnPacientes.Size = new System.Drawing.Size(250, 40);
            this.btnPacientes.Tag = "Admin,Operador";
            this.btnPacientes.Click += new System.EventHandler(this.btnPacientes_Click);

            // Boton Citas: visible para Admin, Operador y Consulta (todos pueden ver)
            this.btnCitas.Text = "Gestionar Citas";
            this.btnCitas.Size = new System.Drawing.Size(250, 40);
            this.btnCitas.Tag = "Admin,Operador,Consulta";
            this.btnCitas.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.btnCitas.Click += new System.EventHandler(this.btnCitas_Click);

            this.btnSalir.Text = "Salir";
            this.btnSalir.Size = new System.Drawing.Size(250, 40);
            this.btnSalir.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);

            this.panelMenu.Controls.Add(this.btnPacientes);
            this.panelMenu.Controls.Add(this.btnCitas);
            this.panelMenu.Controls.Add(this.btnSalir);

            this.ClientSize = new System.Drawing.Size(450, 320);
            this.Controls.Add(this.lblBienvenida);
            this.Controls.Add(this.panelMenu);
            this.Text = "Menú Principal - Centro de Salud Ibarra";
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblBienvenida;
        private System.Windows.Forms.FlowLayoutPanel panelMenu;
        private System.Windows.Forms.Button btnPacientes;
        private System.Windows.Forms.Button btnCitas;
        private System.Windows.Forms.Button btnSalir;
    }
}
