using System;
using System.Collections.Generic;
using System.Text;

namespace caso_desarrollo__5
{

    public class Contado : Venta
    {
        public double calculaSubtotal()
        {
            return asignaPrecio() * cantidad;
        }
        // Atributos estáticos y constructor
        public static int n;

        public Contado()
        {
            n++;
        }

        public int getN()
        {
            return n;
        }

        // Métodos de la clase Contado
        public double calculaDescuento(double subtotal)
        {
            if (subtotal < 1000)
                return 2.0 / 100 * subtotal;
            else if (subtotal >= 1000 && subtotal <= 3000)
                return 5.0 / 100 * subtotal;
            else
                return 12.0 / 100 * subtotal;
        }

        public double calculaNeto(double subtotal, double descuento)
        {
            return subtotal - descuento;
        }
    }

}
