using System;

// Define a custom exception
class InsufficientBalanceException : Exception
{
    public InsufficientBalanceException(string message) : base(message)
    {
    }
}

class qsno6
{
    public static void Run()
    {
        try
        {
            // Read balance
            Console.Write("Enter  balance: ");
            double balance = Convert.ToDouble(Console.ReadLine());

            // Read withdraw amount
            Console.Write("Enter withdraw amount: ");
            double withdraw = Convert.ToDouble(Console.ReadLine());

            // Check balance condition
            if (withdraw > balance)
            {
                throw new InsufficientBalanceException("Not enough balance to withdraw");
            }

            // Calculate and display remaining balance
            double remaining = balance - withdraw;
            Console.WriteLine($"Withdrawal successful!: {remaining}");
        }
        catch (InsufficientBalanceException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch (FormatException)
        {
            Console.WriteLine("Please enter numbers only");
        }
    }
}