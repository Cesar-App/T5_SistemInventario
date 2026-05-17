using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using CapaEntidades;

namespace CapaNegocio
{
    public class MovimientosBL
    {
        MovimientosDAL MovDAL = new MovimientosDAL();

        public List<Movimientos> ListarMov()
        {
            return MovDAL.Listar();
        }

        public void InsertarMov(Movimientos movimiento)
        {
            MovDAL.Insertar(movimiento);
        }
    }
}
