// See https://aka.ms/new-console-template for more information
using System;

class Program
{
    static void Main(string[] args)
    {
        // -------------------------------
        // 1️⃣ Sum from 1 to N using for loop
        // -------------------------------
        Console.Write("Enter a number (N): ");
        int N = Convert.ToInt32(Console.ReadLine());
        int sum = 0;

        for (int i = 1; i <= N; i++)
        {
            sum += i;
        }

        Console.WriteLine("Sum from 1 to " + N + " is: " + sum);

        // -------------------------------
        // 2️⃣ Print numbers 1 to 20 using while loop
        //    - Skip multiples of 4 (continue)
        //    - Stop when number is 15 (break)
        // -------------------------------
        int num = 1;

        Console.WriteLine("\nNumbers from 1 to 20 (skip multiples of 4, stop at 15):");
        while (num <= 20)
        {
            if (num == 15)
                break; // stop when number is 15

            if (num % 4 == 0)
            {
                num++;
                continue; // skip multiples of 4
            }

            Console.WriteLine(num);
            num++;
        }

        // -------------------------------
        // 3️⃣ Sum of all elements in an array using foreach loop
        // -------------------------------
        int[] numbers = { 5, 10, 15, 20, 25 };
        int total = 0;

        foreach (int value in numbers)
        {
            total += value;
