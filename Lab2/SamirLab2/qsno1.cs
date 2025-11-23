using System;

class qno1
{
    public static void Run()
    {
        string original = "samir";  
        Console.WriteLine("Original string: " + original);

        string modified = original.Replace('r', 'e');
        Console.WriteLine("Modified string: " + modified);

        Console.WriteLine("Original string after modification: " + original);
    }
}