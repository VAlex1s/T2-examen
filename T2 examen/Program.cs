using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Clases;

namespace T2_examen
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Pila almacen = new Pila();
            Pila auxiliar = new Pila();

            int n, numero, buscar;

            Console.Write("¿Cuantos contenedores desea ingresar?: ");
            n = int.Parse(Console.ReadLine());

            // INGRESAR DATOS
            for (int i = 1; i <= n; i++)
            {
                Console.Write("Ingrese contenedor " + i + ": ");
                numero = int.Parse(Console.ReadLine());

                almacen.apilar(numero);
            }

            Console.WriteLine("\nPILA ORIGINAL");
            almacen.mostrar();

            // CONTENEDOR A RETIRAR
            Console.Write("\nIngrese el contenedor que desea retirar: ");
            buscar = int.Parse(Console.ReadLine());

            bool encontrado = false;

            // BUSCAR Y RETIRAR
            while (!almacen.vacia())
            {
                int dato = almacen.desapilar();

                if (dato == buscar)
                {
                    Console.WriteLine("\nContenedor retirado: " + dato);
                    encontrado = true;
                    break;
                }
                else
                {
                    auxiliar.apilar(dato);
                }
            }

            // REGRESAR ELEMENTOS
            while (!auxiliar.vacia())
            {
                almacen.apilar(auxiliar.desapilar());
            }

            // SI NO EXISTE
            if (!encontrado)
            {
                Console.WriteLine("\nEl contenedor no existe.");
            }

            // MOSTRAR RESULTADO
            Console.WriteLine("\nPILA FINAL");
            almacen.mostrar();

            Console.ReadKey();
        }
    }
}
