using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidades
{
    public class Usuarios
    {
        public int id_usuario { get; set; }
        public string nombre { get; set; }
        public string username { get; set; }
        public string contraseña { get; set; }
        public int id_rol { get; set; }
        public bool estado { get; set; }
    }
}
