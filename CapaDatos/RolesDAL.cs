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
    public class RolesDAL
    {
        public List<Roles> Listar()
        {
            List<Roles> lista = new List<Roles>();

            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("sp_listar_rol", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    lista.Add(new Roles
                    {
                        id_rol = (int)dr["id_rol"],
                        nombre = dr["nombre"].ToString()
                    });
                }
            }
            return lista;
        }

        public void Insertar(Roles rol)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("sp_crear_rol", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@nombre", rol.nombre);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Actualizar(Roles rol)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("sp_actualizar_rol", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@id_proveedor", rol.id_rol);
                cmd.Parameters.AddWithValue("@nombre", rol.nombre);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

    }
}
