using System;
using System.Linq;

public class QsnNo3
{
    public void FindSquares()
    {
        int[] numbers = { 2, 4, 6, 8, 10 };

        // Using LINQ to get number and its square
        var squares = from n in numbers
            select new { Number = n, Square = n * n };

        foreach (var item in squares)
        {
            Console.WriteLine($"Square of Number {item.Number} is {item.Square}");
        }
    }
}