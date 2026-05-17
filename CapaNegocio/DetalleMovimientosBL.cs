using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using CapaEntidades;

namespace CapaNegocio
{
    public class DetalleMovimientosBL
    {
        DetalleMovimientosDAL DetMovDAL = new DetalleMovimientosDAL();

        public List<DetalleMovimientos> ListarDetMov()
        {
            return DetMovDAL.Listar();
        }

        public void InsertarDetMov(DetalleMovimientos detMov)
        {
            DetMovDAL.Insertar(detMov);
        }
    }
}
