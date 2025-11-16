using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppPoo
{
    //Herencia + Polimorfismo
    class ProductoAlimenticio : Producto
    {
        public override decimal CalcularDescuento()
        {
            return Precio * 0.02m;
        }

    }
}
