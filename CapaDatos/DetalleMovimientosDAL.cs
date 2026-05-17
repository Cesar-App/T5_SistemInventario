using CapaEntidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class DetalleMovimientosDAL
    {
        public List<DetalleMovimientos> Listar()
        {
            List<DetalleMovimientos> lista = new List<DetalleMovimientos>();

            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("sp_listar_detalle_movimientosDG", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    lista.Add(new DetalleMovimientos
                    {
                        id_detalle = Convert.ToInt32(dr["id_detalle"]),
                        tipo_movimiento = dr["tipo_movimiento"].ToString(),
                        producto = dr["producto"].ToString(),
                        cantidad = Convert.ToInt32(dr["cantidad"]),
                        fecha = Convert.ToDateTime(dr["fecha"])
                    });
                }
            }
            return lista;
        }

        public void Insertar(DetalleMovimientos detalle)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("sp_crear_detalle_movimiento", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@id_movimiento", detalle.id_movimiento);
                cmd.Parameters.AddWithValue("@id_producto", detalle.id_producto);
                cmd.Parameters.AddWithValue("@cantidad", detalle.cantidad);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
