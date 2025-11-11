// See https://aka.ms/new-console-template for more information
using System;

namespace MyApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Task 1: Sum from 1 to N using for loop
            Console.Write("Enter a number: ");
            int N = int.Parse(Console.ReadLine());
            int sum = 0;

            for (int i = 1; i <= N; i++)
            {
                sum += i;
            }

            Console.WriteLine("Sum from 1 to " + N + " = " + sum);
            Console.WriteLine();

            //Task 2: Print numbers from 1 to 20 using while loop
            int number = 1;
            while (number <= 20)
            {
                if (number % 4 == 0)
                {
                    number++;
                    continue; // skiping multiples of 4
                }

                if (number == 15)
                    break; // stoping when number is 15

                Console.WriteLine(number);
                number++;
            }
            Console.WriteLine();

            //Sum of array elements using foreach loop 
            int[] numbers = { 5, 10, 15, 20, 25 };
            int total = 0;

            foreach (int value in numbers)
            {
                total += value;
            }

            Console.WriteLine("Sum of array elements = " + total);

            Console.ReadLine();
        }
    }
}
