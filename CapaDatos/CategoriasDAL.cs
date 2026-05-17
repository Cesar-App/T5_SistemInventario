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
    public class CategoriasDAL
    {
        public List<Categorias> Listar()
        {
            List<Categorias> lista = new List<Categorias>();

            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("sp_listar_categorias", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    lista.Add(new Categorias
                    {
                        id_categoria = (int)dr["id_categoria"],
                        nombre = dr["nombre"].ToString()
                    });
                }
            }
            return lista;
        }

        public void Insertar(Categorias categoria)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("sp_crear_categoria", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@nombre", categoria.nombre);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Actualizar(Categorias categoria)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("sp_actualizar_categoria", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@id_categoria", categoria.id_categoria);
                cmd.Parameters.AddWithValue("@nombre", categoria.nombre);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
