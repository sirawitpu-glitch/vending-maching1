using System;

namespace ConsoleApp1_Vending_Machine
{
    internal class Vending_Machine
    {
        // Initial ingredients
        private int water = 2000;
        private int coffee = 200;
        private int milk = 100;
        private int chocolate = 100;

        public void MakeDrink(int menu)
        {
            switch (menu)
            {
                case 1:
                    MakeBlackCoffee();
                    break;
                case 2:
                    MakeMocha();
                    break;
                case 3:
                    MakeLatte();
                    break;
                case 4:
                    MakeChocolate();
                    break;
                default:
                    Console.WriteLine("Invalid menu selection.");
                    break;
            }
        }

        private void MakeBlackCoffee()
        {
            if (water >= 300 && coffee >= 20)
            {
                water -= 300;
                coffee -= 20;
                Console.WriteLine("Preparing Black Coffee ");
            }
            else
            {
                Console.WriteLine("Insufficient ingredients for Black Coffee.");
            }
        }

        private void MakeMocha()
        {
            if (water >= 300 && coffee >= 20 && chocolate >= 10)
            {
                water -= 300;
                coffee -= 20;
                chocolate -= 10;
                Console.WriteLine("Preparing Mocha ");
            }
            else
            {
                Console.WriteLine("Insufficient ingredients for Mocha.");
            }
        }

        private void MakeLatte()
        {
            if (water >= 300 && coffee >= 20 && milk >= 10)
            {
                water -= 300;
                coffee -= 20;
                milk -= 10;
                Console.WriteLine("Preparing Latte ");
            }
            else
            {
                Console.WriteLine("Insufficient ingredients for Latte.");
            }
        }

        private void MakeChocolate()
        {
            if (water >= 300 && chocolate >= 20)
            {
                water -= 300;
                chocolate -= 20;
                Console.WriteLine("Preparing Chocolate ");
            }
            else
            {
                Console.WriteLine("Insufficient ingredients for Chocolate.");
            }
        }
    }
}
