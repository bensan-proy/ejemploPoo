using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppPoo
{
    class Program
    {
        static void Main(string[] args)
        {
            Producto p1 = new ProductoTecnologia { Nombre = "Audifonos", Precio = 20000m };
            Producto p2 = new ProductoAlimenticio { Nombre = "Galletas", Precio = 2000m };

            Console.WriteLine($" {p1.Nombre} - Descuento {p1.CalcularDescuento():C}");
            Console.WriteLine($" {p2.Nombre} - Descuento {p2.CalcularDescuento():C}");
            Console.ReadKey();
        }
    }
}
