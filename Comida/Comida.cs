using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Comida
{
    internal class Comida
    {
        public Comida(string nombre, int precio, string tamaño)
        {
            Nombre = nombre;
            Precio = precio;
            Tamaño = tamaño;
        }

        public string Nombre { get; set; }
        public int Precio { get; set; } 
        public string Tamaño { get; set; }
    }
}
