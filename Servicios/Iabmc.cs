using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicios
{
    public interface Iabmc<T>
    {
        void Alta(T obj);
        void Baja(T obj);
        void Modificacion(T obj);
        List<object> Consulta();
    }
}
