using System;
using System.Linq;
using AdoNetMySqlDemo.Models;

namespace AdoNetMySqlDemo
{
    class Program
    {
        static void Main()
        {
            using var db = new MyDbContext();

            Console.WriteLine("=== Employees List ===");
            var employees = db.Employees.Take(5).ToList();

            foreach (var emp in employees)
            {
                Console.WriteLine($"ID: {emp.Id}, Name: {emp.Name}, Salary: {emp.Salary}");
            }
        }
    }
}