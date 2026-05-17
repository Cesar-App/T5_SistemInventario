using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidades
{
    public static class UsuarioSesion
    {
        public static int IdUsuario { get; set; } = 0;
        public static string NombreUsuario { get; set; }
        public static string Rol { get; set; }
    }
}
