using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Comida
{
    internal class Pizza : Comida
    {
        public Pizza(string nombre, int precio, string tamaño, string ingredientes, string tipoMasa) 
            : base(nombre, precio, tamaño)
        {
           this.Ingredientes = ingredientes;
           this.TipoMasa = tipoMasa;

        }

        public string Ingredientes { get; set; }
        public string TipoMasa { get; set; }

    }
}
