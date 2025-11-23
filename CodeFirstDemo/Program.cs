using System;
using System.Linq;

namespace CodeFirstDemo
{
    class Program
    {
        static void Main()
        {
            using var db = new AppDbContext();

            // Add sample data if table is empty
            if (!db.Employees.Any())
            {
                db.Employees.AddRange(
                    new Employee { Name = "Samir Shakya", Salary = 50000 },
                    new Employee { Name = "Abhi Shrestha", Salary = 55000 },
                    new Employee { Name = "Aashish Lee", Salary = 48000 }
                );
                db.SaveChanges();
            }

            // Display first 5 employees
            var employees = db.Employees.Take(5).ToList();

            Console.WriteLine("=== Employees List ===");
            foreach (var emp in employees)
            {
                Console.WriteLine($"ID: {emp.Id}, Name: {emp.Name}, Salary: {emp.Salary}");
            }
        }
    }
}