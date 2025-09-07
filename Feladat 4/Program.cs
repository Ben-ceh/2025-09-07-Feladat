using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Feladat_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Kérlek adj meg egy számot: ");
            int szamBeker = int.Parse(Console.ReadLine());
           
            for (int i = 1; i <= 10; i++) 
                {
                Console.WriteLine($"{i}*{szamBeker} = {i*szamBeker}");
            }
            Console.ReadKey();  
        }
    }
}
