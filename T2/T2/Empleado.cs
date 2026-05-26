using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T2
{
    internal class Empleado
    {
        public int codigo { get; set; }
        public int Antiguedad { get; set; }
        public string Nombre { get; set; }

        public Empleado(int codigo, string nombre, int antiguedad)
        {
            this.codigo = codigo;
            Nombre = nombre;
            Antiguedad = antiguedad;
        }

        public override string? ToString()
        {
            return $"Código: {codigo}, Nombre: {Nombre}, Antiguedad: {Antiguedad}";
        }
    }
}
