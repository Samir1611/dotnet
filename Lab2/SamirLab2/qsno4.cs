using System;
using System.Collections.Generic;

class qsno4
{
    public static void Run()
    {
        // Create a generic List to hold integers
        List<int> numbers = new List<int>();

        // Add numbers 1 to 10 into the list
        for (int i = 1; i <= 10; i++)
        {
            numbers.Add(i);
        }

        // Print all numbers
        Console.WriteLine("Numbers from 1 to 10:");
        foreach (int num in numbers)
        {
            Console.WriteLine(num);
        }
    }
}