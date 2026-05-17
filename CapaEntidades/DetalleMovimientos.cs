using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidades
{
    public class DetalleMovimientos
    {
        public int id_detalle { get; set; }

        // IDs (para guardar)
        public int? id_movimiento { get; set; }
        public int? id_producto { get; set; }

        // Datos para mostrar
        public string tipo_movimiento { get; set; }
        public string producto { get; set; }
        public DateTime? fecha { get; set; }

        public int cantidad { get; set; }
    }
}

