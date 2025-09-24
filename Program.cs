using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Cantidad de números pares entre 100 y 148
            int n1 = ((148 - 100) / 2) + 1;
            int suma1 = (n1 * (100 + 148)) / 2;

            // Cantidad de números pares entre 178 y 200
            int n2 = ((200 - 178) / 2) + 1;
            int suma2 = (n2 * (178 + 200)) / 2;

            // Suma total
            int sumaTotal = suma1 + suma2;

            Console.WriteLine("La suma de los pares entre 100 y 200(excluyendo 150 a 176) es: " + sumaTotal); 
            Console.ReadKey(); 
        }
    }
}