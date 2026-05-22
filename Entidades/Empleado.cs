namespace Entidades
{
    public class Empleado
    {
        public string Legajo { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }

        public Empleado() { }
        public Empleado(string legajo, string nombre, string apellido)
        {
            Legajo = legajo;
            Nombre = nombre;
            Apellido = apellido;
        }
        public Empleado(object[] o) : this( (string)o[0], (string)o[1], (string)o[2]) { }
    }
}
