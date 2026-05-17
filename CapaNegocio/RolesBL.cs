using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using CapaEntidades;

namespace CapaNegocio
{
    public class RolesBL
    {
        RolesDAL RolDAL = new RolesDAL();

        public List<Roles> ListarRol()
        {
            return RolDAL.Listar();
        }

        public void InsertarRol(Roles rol)
        {
            if (rol.id_rol == 0)
                RolDAL.Insertar(rol);
            else
                RolDAL.Actualizar(rol);
        }
    }
}
