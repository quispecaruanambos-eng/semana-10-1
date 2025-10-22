using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace semana10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int N;
            Console.WriteLine("Ingrese el número de personas (N) :");
            int.TryParse(Console.ReadLine(), out N);

            if (N <= 0)
            {
                Console.WriteLine("El número de personas debe ser mayor que cero.");
                return;
            }

            

            Random rand = new Random();
            List<int> edades = new List<int>();
            int edadMayor = 0;
            double sumaEdades = 0;

            
                for (int i = 0; i < N; i++)
                {
                    int edad = rand.Next(5, 31);
                    edades.Add(edad);
                    sumaEdades += edad;

                    if (edad > edadMayor)
                    {
                        edadMayor = edad;
                    }
                }

           
            double promedioEdades = sumaEdades / N;

                Console.WriteLine("Edades generadas: " + string.Join(", ", edades));
                Console.WriteLine("Edad mayor: " + edadMayor);
                Console.WriteLine("Promedio de edades: " + promedioEdades.ToString("F2"));
            
        }
    }
}
