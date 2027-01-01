using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Channels;

namespace InitialFirstConsoleAppPart1_01_HW_L1
{
    internal class Exercise3
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Excercise 3:");
            Console.WriteLine("---------------- Number Guessing Game ---------------- ");
            Random rnd = new Random();
            int secretNumber = rnd.Next(1, 11);
            int totalGuessChances = 5;



            bool shouldStop = false;
            bool isGuessCorrect = false;
            while (!shouldStop)
            {
                int chance = 0;

                for (; chance < totalGuessChances; chance++)
                {
                    Console.Write("Please guess a number between 1 to 10 ");
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.Write($"[ Remaining Chance ({totalGuessChances - chance } of {totalGuessChances}) ] : ");
                    Console.ResetColor();


                    string userInput = Console.ReadLine();

                    int userInputInt = 0;
                    if (int.TryParse(userInput, out userInputInt) && (userInputInt > 0))
                    {

                        if (userInputInt == secretNumber)
                        {
                            isGuessCorrect = true;
                            shouldStop = true;
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine($"You have guessed the number correctly :D   You WON!  Congrats!! \n\n\n");
                            Console.ResetColor();
                            break;
                        }
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.WriteLine($"That wasn't a good try!  You just entered a number, which isn't correct. Try once again :D !!   ");
                        }


                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("You did not entered the correct value. Please enter once again.");
                    }


                    Console.ResetColor();

                }

                if (chance >= totalGuessChances  && isGuessCorrect == false)
                {
                    shouldStop = true;
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("You losed!\n\n\n");

                }

            }



            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("The game finished!\n\n\n");

            




            Console.ResetColor();
            Console.ReadKey();
        }
    }
}
