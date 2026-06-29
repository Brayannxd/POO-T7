using System;
using System.Windows.Forms;
using CentroSaludIbarra.Datos;

namespace CentroSaludIbarra.Forms
{
    public partial class FormLogin : Form
    {
        private UsuarioDatos _usuarioDatos = new UsuarioDatos();

        public FormLogin()
        {
            InitializeComponent();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            var usuario = _usuarioDatos.ValidarLogin(txtUsuario.Text, txtPassword.Text);

            if (usuario != null)
            {
                // Se guarda el usuario y su rol en la sesion actual
                SesionActual.UsuarioLogueado = usuario;

                FormMenu menu = new FormMenu();
                menu.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos.");
            }
        }
    }
}
