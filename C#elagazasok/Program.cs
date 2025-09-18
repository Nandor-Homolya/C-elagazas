using System;
using System.Collections.Generic;
using System.ComponentModel;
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

            Console.Write("Add meg a hónap számát: ");
            int szama = int.Parse(Console.ReadLine());
            if (szama == 1) Console.WriteLine("January");
            else if (szama == 2) Console.WriteLine("February");
            else if (szama == 3) Console.WriteLine("March");
            else if (szama == 4) Console.WriteLine("April");
            else if (szama == 5) Console.WriteLine("May");
            else if (szama == 6) Console.WriteLine("June");
            else if (szama == 7) Console.WriteLine("July");
            else if (szama == 8) Console.WriteLine( "August");
            else if (szama == 9) Console.WriteLine("September");
            else if (szama == 10) Console.WriteLine("October");
            else if (szama == 11) Console.WriteLine("November");
            else if (szama == 12) Console.WriteLine("December");
            else
                Console.WriteLine("Error");


            Console.WriteLine("|----------------------------------------------------------------------->");


            Console.Write("Hány éves vagy? ");
            int kor = int.Parse(Console.ReadLine());
            if (kor <= 17)
                Console.WriteLine("Nem szavazhat");
            else Console.WriteLine("Szavazhat");


            Console.WriteLine("|----------------------------------------------------------------------->");

            Console.Write("Add meg a jegyet: ");
            int jegy = int.Parse(Console.ReadLine());
            if (jegy < 6 && jegy >= 1)
                if (jegy == 1 || jegy == 2)
                    Console.WriteLine("Elégtelen");
                else if (jegy == 3)
                    Console.WriteLine("Elégséges");
                else if (jegy == 4) 
                    Console.WriteLine("Jó");
                else if (jegy == 5) 
                    Console.WriteLine("Jeles");
           else
                Console.WriteLine("Helytelen szám");


            Console.WriteLine("|----------------------------------------------------------------------->");



            int kitalalando = 32;
            Console.Write("Találd ki a számot: ");
            int kitalal = int.Parse(Console.ReadLine());
            if (kitalal < kitalalando)
                Console.WriteLine("A szám nagyobb");
            else if (kitalal > kitalalando)
                Console.WriteLine("A szám kisebb");
            else
                Console.WriteLine("Kitaláltad");

            Console.WriteLine("|----------------------------------------------------------------------->");

            Console.Write("Adj meg egy számot ");
            int parose = int.Parse(Console.ReadLine());
            if (parose % 2 == 0 && parose >= 0)
                Console.WriteLine("Igaz");
            else Console.WriteLine("Hamis");

            Console.WriteLine("|----------------------------------------------------------------------->");

            Console.WriteLine("Adj meg egy karaktert");
            char karakter = char.Parse(Console.ReadLine());

            if (karakter >= '0' && karakter <= '9')
                Console.WriteLine("Szám");
            else
                Console.WriteLine("Karakter");


            Console.WriteLine("|----------------------------------------------------------------------->");
            Console.Write("Add meg a jelszót: ");
            string jelszo = Console.ReadLine();
            if (jelszo == "titok123")
                Console.WriteLine("Helyes jelszó");
            else
                Console.WriteLine("Helytelen jelszó");

            Console.WriteLine("|----------------------------------------------------------------------->");

            
            Console.WriteLine("Adj meg 3 számot");
            int szamE = int.Parse(Console.ReadLine());
            int szamM = int.Parse(Console.ReadLine());
            int szamH = int.Parse(Console.ReadLine());
            if (szamE > szamM && szamE > szamH)
                Console.WriteLine("Az első a legnagyobb");
            else if (szamM > szamE && szamM > szamH)
                Console.WriteLine("Az második a legnagyobb");
            else 
                Console.WriteLine("A harmadik a legnagyobb");








        }
    }
}
