using CapaDatos;
using CapaEntidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaNegocio
{
    public class CategoriasBL
    {
        CategoriasDAL CatDAL = new CategoriasDAL();

        public List<Categorias> ListarCat()
        {
            return CatDAL.Listar();
        }

        public void InsertarCat(Categorias categoria)
        {
            if (categoria.id_categoria == 0)
            {
                CatDAL.Insertar(categoria);
            }
            else
            {
                CatDAL.Actualizar(categoria);
            }
        }
    }
}
