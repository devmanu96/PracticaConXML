using Servicios;
using Entidades;
using ORM;
using System.Data;

namespace BLL
{
    public class BLL_Empleado : Iabmc<Empleado>
    {
        ORM_Empleado orm_e;

        public BLL_Empleado()
        {
            orm_e = new ORM_Empleado();
        }

        public void Alta(Empleado obj)
        {
            orm_e.NuevoEmpleado(obj);
        }

        public void Baja(Empleado obj)
        {
            orm_e.QuitarEmpleadoDeTabla(obj);
        }

        public List<object> Consulta() => (from a in ListaEmpleados() select a).ToList<object>();

        public void Modificacion(Empleado obj)
        {
            throw new NotImplementedException();
        }

        //Reglas
        public void CrearEmpleado(object[] o)
        {
            Empleado nuevo = new Empleado(o);
            Alta(nuevo);
        }
        public List<Empleado> ListaEmpleados()
        {
            List<Empleado> lista = new List<Empleado>();
            foreach (DataRow a in orm_e.TablaEmpleados().Rows)
            {
                lista.Add(new Empleado(a.ItemArray) );
            }
            return lista;
            
        }
        public bool Existe(string s)
        {
            return ListaEmpleados().Exists(x => x.Legajo == s);
        }
        public void Eliminar(object[] o)
        {
            Empleado emp = new Empleado(o);
            Baja(emp);
        }
    }
}
