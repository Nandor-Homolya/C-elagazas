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

            Console.WriteLine("|----------------------------------------------------------------------->");

            Console.WriteLine("Add meg a hónap számát: ");
            int szama = int.Parse(Console.ReadLine());
            string month = " ";
            if (szama == 1) Console.WriteLine(month = "January");
            else if (szama == 2) Console.WriteLine(month = "February");
            else if (szama == 3) Console.WriteLine(month = "March");
            else if (szama == 4) Console.WriteLine(month = "April");
            else if (szama == 5) Console.WriteLine(month = "May");
            else if (szama == 6) Console.WriteLine(month = "June");
            else if (szama == 7) Console.WriteLine(month = "July");
            else if (szama == 8) Console.WriteLine(month = "August");
            else if (szama == 9) Console.WriteLine(month = "September");
            else if (szama == 10) Console.WriteLine(month = "October");
            else if (szama == 11) Console.WriteLine(month = "November");
            else if (szama == 12) Console.WriteLine(month = "December");
            else
                Console.WriteLine("Error");

        }
    }
}
