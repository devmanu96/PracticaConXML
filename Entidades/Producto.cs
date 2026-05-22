using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class Producto
    {
        public int IdProducto  { get; set; }
        public string Nombre { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }

        public Producto() { }
        public Producto(int legajo, string nombre, decimal precio, int stock)
        {
            IdProducto = legajo;
            Nombre = nombre;
            Precio = precio;
            stock = stock;
        }
        public Producto(object[] o) : this((int)o[0], (string)o[1], (decimal)o[2], (int)o[3]) { }
    }
}
