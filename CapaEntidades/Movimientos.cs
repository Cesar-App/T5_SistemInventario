using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidades
{
    public class Movimientos
    {
        public int id_movimiento { get; set; }
        public string tipo_movimiento { get; set; }
        public DateTime fecha { get; set; }
        // IDs (para guardar)
        public int id_usuario { get; set; }
        public int? id_proveedor { get; set; }
        public int? id_cliente { get; set; }

        // Nombres (para mostrar)
        public string usuario { get; set; }
        public string proveedor { get; set; }
        public string cliente { get; set; }
    }
}
