namespace CentroSaludIbarra.Forms
{
    partial class FormLogin
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtUsuario = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnIngresar = new System.Windows.Forms.Button();
            this.lblUsuario = new System.Windows.Forms.Label();
            this.lblPassword = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.SuspendLayout();

            this.lblTitulo.Text = "Centro de Salud Ibarra";
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.Location = new System.Drawing.Point(40, 20);
            this.lblTitulo.Size = new System.Drawing.Size(280, 30);

            this.lblUsuario.Text = "Usuario:";
            this.lblUsuario.Location = new System.Drawing.Point(30, 80);
            this.lblUsuario.Size = new System.Drawing.Size(70, 20);

            this.txtUsuario.Location = new System.Drawing.Point(110, 77);
            this.txtUsuario.Size = new System.Drawing.Size(180, 23);

            this.lblPassword.Text = "Contraseña:";
            this.lblPassword.Location = new System.Drawing.Point(30, 115);
            this.lblPassword.Size = new System.Drawing.Size(80, 20);

            this.txtPassword.Location = new System.Drawing.Point(110, 112);
            this.txtPassword.Size = new System.Drawing.Size(180, 23);
            this.txtPassword.PasswordChar = '*';

            this.btnIngresar.Text = "Ingresar";
            this.btnIngresar.Location = new System.Drawing.Point(110, 150);
            this.btnIngresar.Size = new System.Drawing.Size(180, 32);
            this.btnIngresar.Click += new System.EventHandler(this.btnIngresar_Click);

            this.ClientSize = new System.Drawing.Size(350, 220);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                lblTitulo, lblUsuario, txtUsuario, lblPassword, txtPassword, btnIngresar
            });
            this.Text = "Iniciar Sesión";
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.TextBox txtUsuario, txtPassword;
        private System.Windows.Forms.Button btnIngresar;
        private System.Windows.Forms.Label lblUsuario, lblPassword, lblTitulo;
    }
}
