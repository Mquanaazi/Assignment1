using System;
using System.Globalization;
using System.Security.Cryptography.X509Certificates;

namespace Assignment1
{
    internal class Program
    {
        static bool IsOdd(int number)
        {
            return number % 2 != 0;
        }

        static void Main(string[] args)
        {
            int[] NumArr = { 2, 4, 6, 9 }; // initialize an array of integers

            string Numbers = "";
            // Create a string representation of the array for output
            for (int i = 0; i < NumArr.Length; i++)
            {
                Numbers += NumArr[i];

                if (i < NumArr.Length - 1)
                {
                    Numbers += ", ";
                }
            }
            // Check if the array contains any odd numbers using true or false and a for loop
            bool containsOdd = false;

            for (int i = 0; i < NumArr.Length; i++)
            {

                if (IsOdd(NumArr[i]))
                {
                    containsOdd = true;
                    break;
                }
            }
            // print the result to the console using if statement
            if (containsOdd)
            {
                Console.WriteLine($"The number array {Numbers} contains an odd number.");
            }
            else
            {
                Console.WriteLine($"The number array {Numbers} does not contain an odd number.");
            }
        }
    }
}