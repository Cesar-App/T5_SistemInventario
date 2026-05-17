using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using CapaEntidades;

namespace CapaNegocio
{
    public class ProductosBL
    {
        ProductosDAL ProdDAL = new ProductosDAL();

        public List<Productos> ListarProd()
        {
            return ProdDAL.Listar();
        }

        public void InsertarProd(Productos producto)
        {
            if (producto.creado_por <= 0)
                throw new InvalidOperationException("Usuario no autenticado. Asigne IdUsuario antes de insertar.");

            if (producto.id_producto == 0)
            {
                ProdDAL.Insertar(producto);
            } 
            else 
            {
                ProdDAL.Actualizar(producto);
            }
                
        }

        public void EliminarProd(Productos id_producto)
        {
            ProdDAL.Eliminar(id_producto);
        }
    }
}
