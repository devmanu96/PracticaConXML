using DAO;
using Entidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ORM
{
    public class ORM_Cliente
    {
        AccesoDatos dao;
        DataSet ds;
        public ORM_Cliente()
        {
            dao = new AccesoDatos();
            ds = new DataSet();
            ds = dao.RetornaDataSet();
        }

        public void NuevoCliente(Cliente e)
        {
            DataRow fila = ds.Tables[1].NewRow();
            fila.ItemArray = new object[] { e.DNI, e.Nombre, e.Apellido };
            ds.Tables[1].Rows.Add(fila);

            dao.ActualizaDB(ds);

        }
        public DataTable TablaClientes() => dao.RetornaDataSet().Tables[1];

        public void QuitarClienteDeTabla(Cliente e)
        {
            DataRow fila = ds.Tables[1].Rows.Find(e.DNI);

            //if (fila != null)
            //{
            //    fila.Delete();
            //    dao.ActualizaDB(ds);
            //}
            fila.Delete();
            dao.ActualizaDB(ds);
        }
    }
}
