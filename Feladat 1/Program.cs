using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Feladat_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Kérek egy egész számot: ");
            int szamBeker = int.Parse(Console.ReadLine());
            int eredetiSzamom =szamBeker;
            bool K = false;
            List<int> list = new List<int>();
            Console.WriteLine( );
            while (K !=true) 
                { 
                if (szamBeker % 2 == 0)
                {
                    szamBeker = szamBeker / 2;
                    list.Add(2);
                    
                }
                else
                {
                    list.Add(szamBeker);
                    K = true;
                }
            }
            Console.Write($"{eredetiSzamom} = ");
            foreach (var item in list)
            {
                Console.Write(item + " ");
            }
            Console.ReadKey();  

        }
    }
}
