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
    public class MovimientosDAL
    {
        public List<Movimientos> Listar()
        {
            List<Movimientos> lista = new List<Movimientos>();

            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                using (SqlCommand cmd = new SqlCommand("sp_listar_movimientosDG", cn) { CommandType = CommandType.StoredProcedure })
                {
                    cn.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        int idxId = dr.GetOrdinal("id_movimiento");
                        int idxTipo = dr.GetOrdinal("tipo_movimiento");
                        int idxFecha = dr.GetOrdinal("fecha");
                        int idxUsuario = dr.GetOrdinal("usuario");
                        int idxProveedor = dr.GetOrdinal("proveedor");
                        int idxCliente = dr.GetOrdinal("cliente");

                        while (dr.Read())
                        {
                            lista.Add(new Movimientos
                            {
                                id_movimiento = dr.GetInt32(idxId),
                                tipo_movimiento = dr.IsDBNull(idxTipo) ? null : dr.GetString(idxTipo),
                                fecha = dr.GetDateTime(idxFecha),

                                usuario = dr.IsDBNull(idxUsuario) ? null : dr.GetString(idxUsuario),
                                proveedor = dr.IsDBNull(idxProveedor) ? null : dr.GetString(idxProveedor),
                                cliente = dr.IsDBNull(idxCliente) ? null : dr.GetString(idxCliente)
                            });
                        }
                    }
                }
            }
            return lista;
        }
        public void Insertar(Movimientos movimiento)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_crear_movimiento", cn) { CommandType = CommandType.StoredProcedure })
            {
                cmd.Parameters.AddWithValue("@tipo_movimiento", movimiento.tipo_movimiento);
                cmd.Parameters.AddWithValue("@id_usuario", movimiento.id_usuario);
                cmd.Parameters.AddWithValue("@id_proveedor", (object)movimiento.id_proveedor ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@id_cliente", (object)movimiento.id_cliente ?? DBNull.Value);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
