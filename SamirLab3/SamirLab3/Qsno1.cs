using System;
using System.Linq;

public class QsnNo1
{
    public void FindHighScorers()
    {
        int[] marks = { 75, 88, 92, 67, 81, 59, 95 };

        var highScorers = from m in marks
            where m > 80
            select m;

        Console.WriteLine("Marks greater than 80:");
        foreach (var mark in highScorers)
        {
            Console.WriteLine(mark);
        }

        Console.WriteLine($"\nTotal  students  scoring > 80: {highScorers.Count()}");
    }
}