using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1_Vending_Machine
{


    internal class Program
    {
        static void Main(string[] args)
        {
            Vending_Machine machine = new Vending_Machine();

            Console.WriteLine("---------------------------------");
            Console.WriteLine("=== Automatic Vending Machine ===");
            Console.WriteLine("---------------------------------");
            Console.WriteLine("1. Black Coffee");
            Console.WriteLine("2. Mocha");
            Console.WriteLine("3. Latte");
            Console.WriteLine("4. Chocolate");
            Console.WriteLine("Please select a drink (1-4):");
            Console.WriteLine("---------------------------------");

            int choice = int.Parse(Console.ReadLine());
            machine.MakeDrink(choice);

            Console.ReadKey();

        }
    }

}
