using System.Data;

namespace DAO
{
    public class AccesoDatos
    {
        DataSet ds;
        DataTable dtEmpleado,dtCliente,dtProducto;

        public AccesoDatos()
        {
            ds = new DataSet("Comercio");
            
            if (!File.Exists("Datos.xml"))
            {
                CrearArchivo();
            }
            else
            {
                ds.ReadXml("Datos.xml");
            }

        }
        
        public void CrearArchivo()
        {
            dtEmpleado = new DataTable("Empleados");
            dtCliente = new DataTable("Clientes");
            //dtProducto = new DataTable("Productos");

            dtEmpleado.Columns.Add("Legajo", typeof(string));
            dtEmpleado.Columns.Add("Nombre", typeof(string));
            dtEmpleado.Columns.Add("Apellido", typeof(string));

            dtEmpleado.PrimaryKey = new DataColumn[] {dtEmpleado.Columns[0]};

            dtCliente.Columns.Add("DNI",typeof(string));
            dtCliente.Columns.Add("Nombre", typeof(string));
            dtCliente.Columns.Add("Apellido", typeof(string));

            dtCliente.PrimaryKey = new DataColumn[] {dtCliente.Columns[0]};

            ds.Tables.Add(dtEmpleado);
            ds.Tables.Add(dtCliente);


        }

        public void ActualizaDB(DataSet ds)
        {
            ds.WriteXml("Datos.xml", XmlWriteMode.WriteSchema);
        }

        public DataSet RetornaDataSet()
        {
            if (File.Exists("Datos.xml"))
            {
                ds.Clear();
                ds.ReadXml("Datos.xml");
            }
            return ds;
        }

    }
}
