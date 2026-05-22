using DAO;
using Entidades;
using System.Data;

namespace ORM
{
    
    public class ORM_Empleado
    {
        AccesoDatos dao;
        DataSet ds;
        public ORM_Empleado()
        {
            dao = new AccesoDatos();
            ds = new DataSet();
            ds = dao.RetornaDataSet();
        }


        public void NuevoEmpleado(Empleado e)
        {
            DataRow fila = ds.Tables[0].NewRow();
            fila.ItemArray = new object[] {e.Legajo,e.Nombre,e.Apellido };
            ds.Tables[0].Rows.Add(fila);

            dao.ActualizaDB(ds);

        }

        public DataTable TablaEmpleados() => dao.RetornaDataSet().Tables[0];

        public void QuitarEmpleadoDeTabla(Empleado e)
        {
            DataRow fila = ds.Tables[0].Rows.Find(e.Legajo);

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
