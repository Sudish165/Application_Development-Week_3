// See https://aka.ms/new-console-template for more information
using System;
using Week_3;

class Program
{
    static void Main(string[] args)
    {
        // Create an object of Operators class
        Operators op = new Operators();

        // Call all methods
        op.Add(10, 5);
        op.Subtract(10, 5);
        op.Multiply(10, 5);
        op.Divide(10, 5);
        op.OddEvenFinder(7);

        Console.ReadLine();
    }
}

