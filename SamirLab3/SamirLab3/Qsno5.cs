using System;
using System.Linq;

public class QsnNo5
{
    public void Main()
    {
        string[] cities = { "ROME", "LONDON", "NAIROBI", "CALIFORNIA", "ZURICH", 
            "NEWDELHI", "AMSTERDAM", "ABU DHABI", "PARIS" };

        Console.Write("Enter  starting  character: ");
      char start =char.ToUpper(Console.ReadKey().KeyChar);
      Console.Write("\n Enter ending character: ");
      char end =char.ToUpper(Console.ReadKey().KeyChar);
      var result = cities.Where(city => city.StartsWith(start.ToString()) && city.EndsWith(end.ToString()));
      Console.WriteLine("\n Cities starigin & ending with given characters");

      foreach (var city in result)
      {
          Console.WriteLine(city);
      }
    }
}