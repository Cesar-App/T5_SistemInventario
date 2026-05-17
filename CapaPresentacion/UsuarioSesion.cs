using System;

namespace CapaPresentacion
{
    // Clase estática que mantiene información de la sesión de usuario
    public static class UsuarioSesion
    {
        // Id del usuario (por defecto 0)
        public static int IdUsuario { get; set; } = 0;
        public static string NombreUsuario { get; set; } = string.Empty;

        // Rol del usuario (por defecto cadena vacía)
        public static string Rol { get; set; } = string.Empty;
    }
}