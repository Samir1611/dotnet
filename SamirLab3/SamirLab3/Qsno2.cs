using System;
using System.Linq;

public class QsnNo2
{
    public void FindUpperCaseLetters()
    {
        string input = "My Name is Samir Shakya";

        // Using LINQ to filter uppercase letters
        var upperCaseLetters = from c in input
            where char.IsUpper(c)
            select c;

        Console.WriteLine("Uppercase letters :");
        foreach (var c in upperCaseLetters)
        {
            Console.Write(c + " ");
        }

        Console.WriteLine($"\n {upperCaseLetters.Count()}");
    }
}