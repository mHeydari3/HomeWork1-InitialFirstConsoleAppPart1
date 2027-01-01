using System;
using System.Collections.Generic;
using System.Text;

namespace InitialFirstConsoleAppPart1_01_HW_L1
{
    internal class Exercise2
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Excercise 2:");
            Console.WriteLine("Please enter your NAME and AGE (with this format ==> Hossein 28 <===): ");
            string userInput = Console.ReadLine();
            string[] userDetails = userInput.Split(" ");


            if(userInput.Contains(" ") )
            {
                string userName = userDetails[0];
                string userAge = userDetails[1];

                int numAgeOut = 0;
                bool flag = false;
                if (int.TryParse(userAge , out numAgeOut) )
                {
                    if (numAgeOut > 0 )
                    {
                        flag = true;
                    }
                }


                if(flag == true)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"\n\n\n Hello, {userName}. You are {numAgeOut} years old.");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("You did not entered the correct value in the requested format.");
                }

                Console.ResetColor();




            }
            else
            {
                Console.WriteLine("You did not entered the correct value in the requested format.");
            }

            Console.WriteLine();


            Console.ReadKey();
        }
    }
}
