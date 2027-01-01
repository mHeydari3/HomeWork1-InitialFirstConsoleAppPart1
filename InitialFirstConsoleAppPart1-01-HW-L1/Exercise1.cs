using System;
using System.Collections.Generic;
using System.Text;

namespace InitialFirstConsoleAppPart1_01_HW_L1
{
    internal class Exercise1
    {
        


        static void Main(string[] args)
        {
            int age = 28;
            const string Wellcome_Message = "Wellcome to C#";
            Console.WriteLine(Wellcome_Message);

            Console.WriteLine($"You have entered the value {age} for the variable named `AGE` ");


            Console.ReadKey();

        }
    }
}
