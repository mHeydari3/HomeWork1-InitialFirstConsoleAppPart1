using System;
using System.Collections.Generic;
using System.Text;

namespace InitialFirstConsoleAppPart1_01_HW_L1
{
    internal class Exercise4
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Excercise 4:");
            string secretWord = "csharp";
            Console.WriteLine("---------------- Word Guessing Game ---------------- ");

            int counter = 1;
            bool isGuessCorrect = false;
            while (!isGuessCorrect)
            {
                Console.WriteLine($"(Num of your tries: {counter})    Enter the word you guess:");

                string userInput = Console.ReadLine();


                if (userInput == secretWord)
                {
                    isGuessCorrect = true;
                }else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("You did not entered the correct `WORD`.  Try once again.\n");
                    Console.ResetColor();
                    counter++;
                }


                
            }


            if (isGuessCorrect == true)
            {
                Console.ForegroundColor= ConsoleColor.Green;
                Console.WriteLine($"You have guessed the word correctly !! Congrats !!   The word was '{secretWord}' ");
            }


            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("The game finished!\n\n\n");



            Console.ReadKey();
        }

    }
}
