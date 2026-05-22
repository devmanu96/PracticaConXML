using Entidades;
using ORM;
using Servicios;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class BLL_Cliente : Iabmc<Cliente>
    {
        ORM_Cliente orm_c;
        public BLL_Cliente()
        {
            orm_c = new ORM_Cliente();
        }
        public void Alta(Cliente obj)
        {
            orm_c.NuevoCliente(obj);
        }

        public void Baja(Cliente obj)
        {
            orm_c.QuitarClienteDeTabla(obj);
        }

        public List<object> Consulta() => (from a in ListaClientes() select a).ToList<object>();

        public void Modificacion(Cliente obj)
        {
            throw new NotImplementedException();
        }
        public void CrearCliente(object[] o)
        {
            Cliente nuevo = new Cliente(o);
            Alta(nuevo);
        }
        public List<Cliente> ListaClientes()
        {
            List<Cliente> lista = new List<Cliente>();
            foreach (DataRow a in orm_c.TablaClientes().Rows)
            {
                lista.Add(new Cliente(a.ItemArray));
            }
            return lista;

        }
        public void Eliminar(object[] o)
        {
            Cliente cli = new Cliente(o);
            Baja(cli);
        }
    }
}
