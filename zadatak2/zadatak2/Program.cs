using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zadatak2
{
    internal class Program
    {
        static void Main(string[] args)
        {


        
            int suma = 0;

            Console.WriteLine("Unosite pozitivne brojeve unesite stop za završetak:");

            while (true)
            {
                string unos = Console.ReadLine();

                if (unos == "stop")
                    break;

                if (int.TryParse(unos, out int broj) && broj > 0)
                {
                    suma += broj;
                }
                else
                {
                    Console.WriteLine("Samo pozitivni brojevi");
                }
            }

            Console.WriteLine("Suma unesenih brojeva iznosi: " + suma);
        }
    }


}
    

