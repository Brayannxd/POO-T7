using System;
using System.IO;
using System.Windows.Forms;

namespace CentroSaludIbarra.Datos
{
    // Centraliza toda la logica de permisos por rol.
    // Cualquier formulario llama a AplicarPermisos() y no necesita
    // repetir la logica de habilitar/ocultar controles.
    public class AuthorizationService
    {
        // Revisa el Tag de cada control del formulario.
        // El Tag debe tener los roles permitidos separados por coma, ej: "Admin,Operador"
        // Si el control no tiene Tag, se deja visible para todos.
        public void AplicarPermisos(Control.ControlCollection controles, string rolActual)
        {
            foreach (Control control in controles)
            {
                if (control.Tag != null)
                {
                    string rolesPermitidos = control.Tag.ToString();
                    bool tieneAcceso = rolesPermitidos.Split(',').Length == 0
                        || ArrayContieneRol(rolesPermitidos, rolActual);

                    if (!tieneAcceso)
                    {
                        control.Enabled = false;
                        RegistrarAccesoDenegado(rolActual, control.Name);
                    }
                }

                // Revisa tambien los controles hijos (dentro de Panel, FlowLayoutPanel, etc.)
                if (control.HasChildren)
                {
                    AplicarPermisos(control.Controls, rolActual);
                }
            }
        }

        private bool ArrayContieneRol(string rolesPermitidos, string rolActual)
        {
            string[] roles = rolesPermitidos.Split(',');
            foreach (string rol in roles)
            {
                if (rol.Trim().Equals(rolActual, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }

        // Registra en un archivo de texto los intentos de acceso denegados
        private void RegistrarAccesoDenegado(string rol, string nombreControl)
        {
            string linea = $"{DateTime.Now}: Acceso denegado - Rol '{rol}' intento acceder a '{nombreControl}'";
            File.AppendAllText("log_accesos.txt", linea + Environment.NewLine);
        }
    }
}
