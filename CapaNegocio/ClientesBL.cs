using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaEntidades;
using CapaDatos;

namespace CapaNegocio
{
    public class ClientesBL
    {
        ClientesDAL CliDAL = new ClientesDAL();

        public List<Clientes> ListarCli()
        {
            return CliDAL.Listar();
        }

        public void InsertarCli(Clientes cliente)
        {
            if (cliente.id_cliente == 0)
            {
                CliDAL.Insertar(cliente);
            }
            else
            {
                CliDAL.Actualizar(cliente);
            }

        }

        public void EliminarProd(Clientes id_cliente)
        {
            CliDAL.Eliminar(id_cliente);
        }
    }
}
