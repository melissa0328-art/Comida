using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Comida
{
    internal interface IAcciones
    {
        void CrearPizza();
        void EliminarPizza();
        void ModificarPizza();
        void ConsultarPizza();
        void ExportarDatos();
    }
}
