using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exprecoes_Lambda
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> numeros = new List<int> { 12, 52, 74, 55, 12, 35, 74, 15, 97, 71, 15, 54 };

            List<int> resultado = numeros.Where(x => x >20)
                .OrderByDescending(x => x).ToList()
                .ToList();

            foreach(int numero in resultado)
            {
                Console.WriteLine(numero);
            }
        }
    }
}
