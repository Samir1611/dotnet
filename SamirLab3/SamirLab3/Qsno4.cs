using System;
using System.Linq;

public class QsnNo4
{
    public void DisplayCharFrequency()
    {
        Console.Write("Enter a string: ");
        string input = Console.ReadLine();

        // Using LINQ to group characters and count frequency
        var charFrequency = from c in input
            group c by c into g
            select new { Character = g.Key, Frequency = g.Count() };

        Console.WriteLine("\nCharacter frequencies:");
        foreach (var item in charFrequency)
        {
            Console.WriteLine($"Character '{item.Character}' occurs {item.Frequency} time(s)");
        }
    }
}