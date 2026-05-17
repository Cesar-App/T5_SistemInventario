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
    public class ClientesDAL
    {
        public List<Clientes> Listar()
        {
            List<Clientes> lista = new List<Clientes>();

            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("sp_listar_clientes", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    int ordId = dr.GetOrdinal("id_cliente");
                    int ordNombre = dr.GetOrdinal("nombre");
                    int ordDireccion = dr.GetOrdinal("direccion");
                    int ordTelefono = dr.GetOrdinal("telefono");
                    int ordCorreo = dr.GetOrdinal("correo");
                    int ordEstado = dr.GetOrdinal("estado");

                    while (dr.Read())
                    {
                        lista.Add(new Clientes
                        {
                            id_cliente = dr.IsDBNull(ordId) ? 0 : dr.GetInt32(ordId),
                            nombre = dr.IsDBNull(ordNombre) ? string.Empty : dr.GetString(ordNombre),
                            direccion = dr.IsDBNull(ordDireccion) ? string.Empty : dr.GetString(ordDireccion),
                            telefono = dr.IsDBNull(ordTelefono) ? string.Empty : dr.GetString(ordTelefono),
                            correo = dr.IsDBNull(ordCorreo) ? string.Empty : dr.GetString(ordCorreo),
                            estado = dr.IsDBNull(ordEstado) ? false : dr.GetBoolean(ordEstado)
                        });
                    }
                }
            }
            return lista;
        }

        public void Insertar(Clientes cliente)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("sp_crear_cliente", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@nombre", cliente.nombre);
                cmd.Parameters.AddWithValue("@direccion", cliente.direccion);
                cmd.Parameters.AddWithValue("@telefono", cliente.telefono);
                cmd.Parameters.AddWithValue("@correo", cliente.correo);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Actualizar(Clientes cliente)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("sp_actualizar_cliente", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@id_cliente", cliente.id_cliente);
                cmd.Parameters.AddWithValue("@nombre", cliente.nombre);
                cmd.Parameters.AddWithValue("@direccion", cliente.direccion);
                cmd.Parameters.AddWithValue("@telefono", cliente.telefono);
                cmd.Parameters.AddWithValue("@correo", cliente.correo);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Eliminar(Clientes cliente)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("sp_eliminar_cliente", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@id_cliente", cliente.id_cliente);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
