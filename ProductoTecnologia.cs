using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppPoo
{
    class ProductoTecnologia : Producto
    {

        public override decimal CalcularDescuento()
        {
            return Precio * 0.10m;
        }

    }
}
