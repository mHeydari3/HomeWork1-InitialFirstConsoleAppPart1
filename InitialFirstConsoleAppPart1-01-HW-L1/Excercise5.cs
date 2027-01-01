using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace InitialFirstConsoleAppPart1_01_HW_L1
{
    internal class Excercise5
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Excercise 5:");

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("---------------- Sum of Odd Numbers ---------------- ");

            


            Console.WriteLine("Please enter a positive integer number: ");
            string userInput = Console.ReadLine();            
            int userInputInt = int.Parse(userInput);

            while(userInputInt < 1)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Your entered value, is not `positive interger number`. ");
                Console.WriteLine("Please enter a positive integer number: ");
                userInput = Console.ReadLine();
                userInputInt = int.Parse(userInput);
            }

            int sum = 0;
            for (int i = 1; i <= userInputInt; i++)
            {
                if (i % 2 != 0)
                {
                    sum = sum + i;
                }
            }

           
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Total sum of odd numbers: " + sum);


            Console.ResetColor();
            Console.ReadKey();
        }
    }
}