using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practicaMetodos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hola, este es un programa de practica de metodos, se practicaran 3 metodos diferentes que tu no notaras pero se veran reflejados en el codigo");

            //---->Metodo void sin argumentos<----

            metodoDivision();

            //---->Metodo con argumentos y return<----

            Console.WriteLine("Ingrese el primer valor para la suma");
            int a=int.Parse(Console.ReadLine());

            Console.WriteLine("Ingrese el segundo valor para la suma");
            int b=int.Parse(Console.ReadLine());    

            Console.WriteLine($"El resultado de la suma es {metodoSuma(a,b)}");

            //---->Metodo con argumentos de una linea<----

            Console.WriteLine("Ingrese el primer valor apra la resta: ");
            int c=int.Parse(Console.ReadLine());

            Console.WriteLine("Ingrese el segundo valor para la resta: ");
            int d=int.Parse(Console.ReadLine());

            Console.WriteLine($"El resultado de la operacion es: {metodoResta(c,d)}");
        }

        static void metodoDivision()
        {
            Console.WriteLine("Ingrese el primer valor para la division: ");
            float a=float.Parse(Console.ReadLine());

            Console.WriteLine("Ingrese el segundo valor para la division: ");
            float b=float.Parse(Console.ReadLine());

            Console.WriteLine($"El resultado de la division es {a/b}");
        }
        static int metodoSuma(int a,int b)
        {
            return a + b;
        }
        static int metodoResta(int a, int b) => a - b; 
    }
}
