using System;
using System.Collections.Generic;

class qsno5
{
    public static void Run()
    {
        // Create a dictionary to store CustomerId and CustomerName
        Dictionary<int, string> customers = new Dictionary<int, string>();

        // Add some customer data
        customers.Add(101, "Samir");
        customers.Add(102, "Rohan");
        customers.Add(103, "Aarav");
        customers.Add(104, "Bikash");
        customers.Add(105, "Sita");

        // Print the customers
        Console.WriteLine("Customer Details:\n");

        foreach (KeyValuePair<int, string> customer in customers)
        {
            Console.WriteLine($"Customer ID: {customer.Key}, Customer Name: {customer.Value}");
        }
    }
}