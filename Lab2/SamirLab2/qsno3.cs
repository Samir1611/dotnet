namespace Lab2;

interface ICalculator
{
    int Add(int a, int b);
    int Subtract(int a, int b);
    int Multiply(int a, int b);
    double Divide(int a, int b);
}

// Implement the interface in the Calculator class
class Calculator : ICalculator
{
    public int Add(int a, int b) => a + b;
    public int Subtract(int a, int b) => a - b;
    public int Multiply(int a, int b) => a * b;
    public double Divide(int a, int b)
    {
        if (b == 0)
        {
            Console.WriteLine("Cannot divide by zero!");
            return 0;
        }
        return (double)a / b;
    }
}

public class qsno3
{
    public static void Run()
    {
        int num1 = 10;
        int num2 = 5;

        Calculator calc = new Calculator();

        Console.WriteLine($"Addition of {num1} and {num2} = {calc.Add(num1, num2)}");
        Console.WriteLine($"Subtraction of {num1} and {num2} = {calc.Subtract(num1, num2)}");
        Console.WriteLine($"Multiplication of {num1} and {num2} = {calc.Multiply(num1, num2)}");
        Console.WriteLine($"Division of {num1} and {num2} = {calc.Divide(num1, num2)}");
    }
}