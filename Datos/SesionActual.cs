using CentroSaludIbarra.Models;

namespace CentroSaludIbarra.Datos
{
    // Guarda el usuario que inicio sesion para que cualquier formulario
    // pueda consultar el rol actual sin volver a consultar la base de datos
    public static class SesionActual
    {
        public static Usuario UsuarioLogueado { get; set; }
    }
}
