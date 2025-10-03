using ClosedXML.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Comida
{
    internal class Acciones
    {
        private List<Pizza> pizzas = new List<Pizza>();
        public void CrearPizza(Pizza pizza)
        {
            Console.WriteLine("Ingrese el nombre de la pizza");
            string nombre = Console.ReadLine();
            Console.WriteLine("Ingrese el precio de la pizza");
            int precio = int.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese el tamaño de la pizza");
            string tamaño = Console.ReadLine();
            Console.WriteLine("Ingrese los ingredientes de la pizza");
            string ingredientes = Console.ReadLine();
            Console.WriteLine("Ingrese el tipo de masa de la pizza");
            string tipoMasa = Console.ReadLine();

        }
        public void EliminarPizza(Pizza pizza)
        {
            Console.WriteLine("ingrese el nombre de la pizza a eliminar:");
            string nombre = Console.ReadLine();
            int cantidadEliminada = pizzas.RemoveAll(p => p.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase));
            if (cantidadEliminada > 0)
            {
                Console.WriteLine("Pizza eliminada exitosamente.");
            }
            else
            {
                Console.WriteLine("No se encontró una pizza con ese nombre.");
            }
        }
        public void ModificarPizza(int index)
        {
            if (index >= 0 && index < pizzas.Count)
            {
                var pizzaAModificar = pizzas[index];

                Console.WriteLine("Ingrese el nuevo nombre de la pizza:");
                pizzaAModificar.Nombre = Console.ReadLine();

                Console.WriteLine("Ingrese el nuevo precio de la pizza:");
                pizzaAModificar.Precio = int.Parse(Console.ReadLine());

                Console.WriteLine("Ingrese el nuevo tamaño de la pizza:");
                pizzaAModificar.Tamaño = Console.ReadLine();

                Console.WriteLine("Ingrese los nuevos ingredientes de la pizza:");
                pizzaAModificar.Ingredientes = Console.ReadLine();

                Console.WriteLine("Ingrese el nuevo tipo de masa de la pizza:");
                pizzaAModificar.TipoMasa = Console.ReadLine();

                Console.WriteLine("Pizza modificada exitosamente.");
            }
            else
            {
                Console.WriteLine("No se encontró una pizza con ese índice.");
            }
        }
        public Pizza ConsultarPizza(int index)
        {
            if (index >= 0 && index < pizzas.Count)
            {
                var pizza = pizzas[index];
                Console.WriteLine($"Nombre: {pizza.Nombre}");
                Console.WriteLine($"Precio: {pizza.Precio}");
                Console.WriteLine($"Tamaño: {pizza.Tamaño}");
                Console.WriteLine($"Ingredientes: {pizza.Ingredientes}");
                Console.WriteLine($"Tipo de masa: {pizza.TipoMasa}");
                return pizza;
            }
            else
            {
                Console.WriteLine("No se encontró una pizza con ese índice.");
                return null;
            }
        }

        public void ExportarDatos(string filePath)
        {
            var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Pizzas");

            worksheet.Cell(1, 1).Value = "Nombre";
            worksheet.Cell(1, 2).Value = "Precio";
            worksheet.Cell(1, 3).Value = "Tamaño";
            worksheet.Cell(1, 4).Value = "Ingredientes";
            worksheet.Cell(1, 5).Value = "Tipo de Masa";

            for (int i = 0; i < pizzas.Count; i++)
            {
                var pizza = pizzas[i];
                worksheet.Cell(i + 2, 1).Value = pizza.Nombre;
                worksheet.Cell(i + 2, 2).Value = pizza.Precio;
                worksheet.Cell(i + 2, 3).Value = pizza.Tamaño;
                worksheet.Cell(i + 2, 4).Value = pizza.Ingredientes;
                worksheet.Cell(i + 2, 5).Value = pizza.TipoMasa;
            }

            workbook.SaveAs("C:\\Users\\melis\\Downloads");
            Console.WriteLine($"Datos exportados a {"Comida.xlsx"}");
        }
    }
}
