using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class Pila
    {
        Nodo cima = null;

        // APILAR
        public void apilar(int d)
        {
            Nodo nuevo = new Nodo();
            nuevo.dato = d;

            if (cima == null)
            {
                cima = nuevo;
            }
            else
            {
                nuevo.sig = cima;
                cima = nuevo;
            }
        }

        // DESAPILAR
        public int desapilar()
        {
            int dato = 0;

            if (cima != null)
            {
                dato = cima.dato;
                cima = cima.sig;
            }

            return dato;
        }

        // VERIFICAR SI ESTA VACIA
        public bool vacia()
        {
            return cima == null;
        }

        // MOSTRAR
        public void mostrar()
        {
            Nodo aux = cima;

            Console.WriteLine("----- PILA -----");

            while (aux != null)
            {
                Console.WriteLine(aux.dato);
                aux = aux.sig;
            }

            Console.WriteLine("----------------");
        }
    }
}
