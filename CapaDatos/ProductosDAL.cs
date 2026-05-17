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
    public class ProductosDAL
    {
        public List<Productos> Listar()
        {
            List<Productos> lista = new List<Productos>();

            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("sp_listar_productosDG", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    lista.Add(new Productos
                    {
                        id_producto = Convert.ToInt32(dr["id_producto"]),
                        nombre = dr["nombre"].ToString(),
                        precio = dr["precio"] != DBNull.Value ? Convert.ToDouble(dr["precio"]) : 0,
                        stock = dr["stock"] != DBNull.Value ? Convert.ToInt32(dr["stock"]) : 0,
                        id_categoria = dr["id_categoria"] != DBNull.Value ? Convert.ToInt32(dr["id_categoria"]) : 0,
                        id_proveedor = dr["id_proveedor"] != DBNull.Value ? Convert.ToInt32(dr["id_proveedor"]) : 0,

                        nombre_categoria = dr["categoria"] != DBNull.Value ? dr["categoria"].ToString() : string.Empty,
                        nombre_proveedor = dr["proveedor"] != DBNull.Value ? dr["proveedor"].ToString() : string.Empty,

                        creado_por = dr["creado_por"] != DBNull.Value ? Convert.ToInt32(dr["creado_por"]) : 0,
                        fecha_creacion = dr["fecha_creacion"] != DBNull.Value ? Convert.ToDateTime(dr["fecha_creacion"]) : DateTime.Now,
                        estado = dr["estado"] != DBNull.Value ? Convert.ToInt32(dr["estado"]) : 0
                    });
                }
            }
            return lista;
        }

        public void Insertar(Productos producto)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("sp_crear_producto", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@nombre", producto.nombre);
                cmd.Parameters.AddWithValue("@precio", producto.precio);
                cmd.Parameters.AddWithValue("@stock", producto.stock);
                cmd.Parameters.AddWithValue("@creado_por", producto.creado_por);
                cmd.Parameters.AddWithValue("@id_categoria", producto.id_categoria);
                cmd.Parameters.AddWithValue("@id_proveedor", producto.id_proveedor);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Actualizar(Productos producto)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("sp_actualizar_producto", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@id_producto", producto.id_producto);
                cmd.Parameters.AddWithValue("@nombre", producto.nombre);
                cmd.Parameters.AddWithValue("@precio", producto.precio);
                cmd.Parameters.AddWithValue("@stock", producto.stock);
                cmd.Parameters.AddWithValue("@id_categoria", producto.id_categoria);
                cmd.Parameters.AddWithValue("@id_proveedor", producto.id_proveedor);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Eliminar(Productos producto)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("sp_eliminar_producto", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@id_producto", producto.id_producto);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
