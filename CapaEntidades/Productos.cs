using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidades
{
    public class Productos
    {
        public int id_producto { get; set; }
        public string nombre { get; set; }
        public double precio { get; set; }
        public int stock { get; set; }
        public int id_categoria { get; set; }
        public string nombre_categoria {  set; get; }
        public int id_proveedor { get; set; }
        public string nombre_proveedor { get; set; }
        public int creado_por { get; set; }
        public DateTime fecha_creacion { get; set; }
        public int estado { get; set; }

    }
}
