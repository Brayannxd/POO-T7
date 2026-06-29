using System.Windows.Forms;
using CentroSaludIbarra.Datos;

namespace CentroSaludIbarra.Forms
{
    public partial class FormMenu : Form
    {
        private AuthorizationService _authService = new AuthorizationService();

        public FormMenu()
        {
            InitializeComponent();
            Load += FormMenu_Load;
        }

        private void FormMenu_Load(object sender, System.EventArgs e)
        {
            string rolActual = SesionActual.UsuarioLogueado.Rol;

            lblBienvenida.Text = "Bienvenido, " + SesionActual.UsuarioLogueado.NombreUsuario + " (" + rolActual + ")";

            // Aqui se aplica el filtro: recorre todos los botones del panel
            // y deshabilita los que no correspondan al rol actual
            _authService.AplicarPermisos(panelMenu.Controls, rolActual);
        }

        private void btnPacientes_Click(object sender, System.EventArgs e)
        {
            new FormPacientes().ShowDialog();
        }

        private void btnCitas_Click(object sender, System.EventArgs e)
        {
            new FormCitas().ShowDialog();
        }

        private void btnSalir_Click(object sender, System.EventArgs e)
        {
            Application.Exit();
        }
    }
}
