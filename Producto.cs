using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppPoo
{
    //Encapsulamiento + Abstraccion
    class Producto
    {
        public string Nombre { get; set; }

        private decimal precio;
      
        public decimal Precio
        {
            get { return precio; }

            set {
                if (value > 0)
                {
                    precio = value;
                }
                else {
                    Console.WriteLine("El precio debe ser mayor que cero");
                
                }
            }
        }

        public virtual decimal CalcularDescuento() {
            return Precio * 0.05m;        
        }
    }
}
