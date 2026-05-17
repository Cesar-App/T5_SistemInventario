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
    public class UsuariosDAL
    {
        public List<Usuarios> Listar()
        {
            List<Usuarios> lista = new List<Usuarios>();

            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("sp_listar_usuarios", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    lista.Add(new Usuarios
                    {
                        id_usuario = dr["id_usuario"] != DBNull.Value ? Convert.ToInt32(dr["id_usuario"]) : 0,
                        nombre = dr["nombre"] != DBNull.Value ? dr["nombre"].ToString() : string.Empty,
                        username = dr["username"] != DBNull.Value ? dr["username"].ToString() : string.Empty,
                        contraseña = dr["contraseña"] != DBNull.Value ? dr["contraseña"].ToString() : string.Empty,
                        id_rol = dr["id_rol"] != DBNull.Value ? Convert.ToInt32(dr["id_rol"]) : 0,
                        estado = dr["estado"] != DBNull.Value ? Convert.ToBoolean(dr["estado"]) : false
                    });
                }
            }
            return lista;
        }

        public void Insertar(Usuarios usuario)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("sp_crear_usuario", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@nombre", usuario.nombre);
                cmd.Parameters.AddWithValue("@username", usuario.username);
                cmd.Parameters.AddWithValue("@contraseña", usuario.contraseña);
                cmd.Parameters.AddWithValue("@id_rol", usuario.id_rol);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Actualizar(Usuarios usuario)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("sp_actualizar_usuario", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@id_proveedor", usuario.id_usuario);
                cmd.Parameters.AddWithValue("@nombre", usuario.nombre);
                cmd.Parameters.AddWithValue("@username", usuario.username);
                cmd.Parameters.AddWithValue("@contraseña", usuario.contraseña);
                cmd.Parameters.AddWithValue("@id_rol", usuario.id_rol);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Eliminar(Usuarios usuario)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("sp_eliminar_usuario", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@id_usuario", usuario.id_usuario);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public bool ValidarUsuario(string username, string contraseña)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(1) FROM usuarios WHERE username = @username AND contraseña = @contraseña", cn);
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@contraseña", contraseña);
                cn.Open();
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                return count > 0;
            }
        }

        public int ObtenerIdPorUsuario(string usuario)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("SELECT id_usuario FROM usuarios WHERE username = @username", cn);
                cmd.Parameters.AddWithValue("@username", usuario);
                cn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }
    }
}
