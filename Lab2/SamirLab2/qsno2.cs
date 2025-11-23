namespace Lab2;

public class qno2
{
// Declare a delegate that takes two integers and returns an integer
delegate int AddDelegate(int a, int b);

public static void Run()
{
    // Create delegate instance using a lambda expression
    AddDelegate add = (a, b) => a + b;

    // Fixed values
    int num1 = 18;
    int num2 = 16;

    // Call delegate
    int result = add(num1, num2);

    // Output result
    Console.WriteLine($"The sum of {num1} and {num2} is: {result}");
}
}