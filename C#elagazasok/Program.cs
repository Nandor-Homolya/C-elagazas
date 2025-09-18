using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_elagazasok
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Adj meg egy számot: ");
            int szam = int.Parse(Console.ReadLine());
            if (szam % 2 == 0 )
                Console.WriteLine("Páros");
            else
                Console.WriteLine("Páratlan");

            Console.WriteLine("|----------------------------------------------------------------------->");
            Console.WriteLine("Adj meg egy számot: ");
            int szam2 = int.Parse(Console.ReadLine());
            if (szam2 == 0)
                Console.WriteLine("Nulla");
            else if (szam2 % 2 == 0)
                Console.WriteLine("Páros");
            else
                Console.WriteLine("Páratlan");



        }
    }
}
