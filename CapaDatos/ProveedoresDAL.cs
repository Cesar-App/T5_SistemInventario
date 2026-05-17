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
    public class ProveedoresDAL
    {
        public List<Proveedores> Listar()
        {
            var lista = new List<Proveedores>();

            using (SqlConnection cn = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_listar_proveedores", cn) { CommandType = CommandType.StoredProcedure })
            {
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    int ordId = dr.GetOrdinal("id_proveedor");
                    int ordNombre = dr.GetOrdinal("nombre");
                    int ordTelefono = dr.GetOrdinal("telefono");
                    int ordEmail = dr.GetOrdinal("email");
                    int ordDireccion = dr.GetOrdinal("direccion");
                    int ordEstado = dr.GetOrdinal("estado");

                    while (dr.Read())
                    {
                        lista.Add(new Proveedores
                        {
                            id_proveedor = dr.IsDBNull(ordId) ? 0 : dr.GetInt32(ordId),
                            nombre = dr.IsDBNull(ordNombre) ? string.Empty : dr.GetString(ordNombre),
                            telefono = dr.IsDBNull(ordTelefono) ? string.Empty : dr.GetString(ordTelefono),
                            email = dr.IsDBNull(ordEmail) ? string.Empty : dr.GetString(ordEmail),
                            direccion = dr.IsDBNull(ordDireccion) ? string.Empty : dr.GetString(ordDireccion),
                            // Convertir bool -> int de forma segura
                            estado = dr.IsDBNull(ordEstado) ? 0 : Convert.ToInt32(dr.GetBoolean(ordEstado))
                        });
                    }
                }
            }
            return lista;
        }

        public void Insertar(Proveedores proveedor)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("sp_crear_proveedor", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@nombre", proveedor.nombre);
                cmd.Parameters.AddWithValue("@telefono", proveedor.telefono);
                cmd.Parameters.AddWithValue("@email", proveedor.email);
                cmd.Parameters.AddWithValue("@direccion", proveedor.direccion);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Actualizar(Proveedores proveedor)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("sp_actualizar_proveedor", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@id_proveedor", proveedor.id_proveedor);
                cmd.Parameters.AddWithValue("@nombre", proveedor.nombre);
                cmd.Parameters.AddWithValue("@telefono", proveedor.telefono);
                cmd.Parameters.AddWithValue("@email", proveedor.email);
                cmd.Parameters.AddWithValue("@direccion", proveedor.direccion);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Eliminar(Proveedores proveedor)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("sp_eliminar_proveedor", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@id_proveedor", proveedor.id_proveedor);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
