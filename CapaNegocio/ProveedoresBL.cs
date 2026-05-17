using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using CapaEntidades;

namespace CapaNegocio
{
    public class ProveedoresBL
    {
        ProveedoresDAL ProvDAL = new ProveedoresDAL();

        public List<Proveedores> ListarProv()
        {
            return ProvDAL.Listar();
        }

        public void InsertarProv(Proveedores proveedor)
        {
            if (proveedor.id_proveedor == 0)
                ProvDAL.Insertar(proveedor);
            else
                ProvDAL.Actualizar(proveedor);
        }

        public void EliminarProv(Proveedores id_proveedor)
        {
            ProvDAL.Eliminar(id_proveedor);
        }
    }
}
