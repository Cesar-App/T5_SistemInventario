using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using CapaEntidades;

namespace CapaNegocio
{
    public class UsuariosBL
    {
        UsuariosDAL UsuarioDAL = new UsuariosDAL();
        RolesDAL RolesDAL = new RolesDAL();

        public List<Usuarios> ListarUsuario()
        {
            return UsuarioDAL.Listar();
        }

        public void InsertarUsuario(Usuarios usuario)
        {
            if (usuario.id_usuario == 0)
                UsuarioDAL.Insertar(usuario);
            else
                UsuarioDAL.Actualizar(usuario);
        }

        public void EliminarUsuario(Usuarios id_usuario)
        {
            UsuarioDAL.Eliminar(id_usuario);
        }

        public bool ValidarUsuario(string username, string contraseña)
        {
            return UsuarioDAL.ValidarUsuario(username, contraseña);
        }

        // UsuariosBL: añadir método que devuelva el id (implementar en DAL)
        public int ObtenerIdUsuario(string usuario)
        {
            // consultar BD y retornar id; ejemplo de firma
            return UsuarioDAL.ObtenerIdPorUsuario(usuario);
        }
    }
}