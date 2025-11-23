using System;
using System.Collections.Generic;
using System.Linq;

// Student class
public class Student
{
    public int Id { get; set; }
    public string Name { get; set; }
}

// Mark class
public class Mark
{
    public int StudentId { get; set; }
    public int Score { get; set; }
}

// QsnNo6 class
public class QsnNo6
{
    public static void Run()
    {
        // List of students
        List<Student> students = new List<Student>
        {
            new Student { Id = 1, Name = "Samir" },
            new Student { Id = 2, Name = "Aashish" },
            new Student { Id = 3, Name = "Sudip" }
        };

        // List of marks
        List<Mark> marks = new List<Mark>
        {
            new Mark { StudentId = 1, Score = 95 },
            new Mark { StudentId = 2, Score = 80 },
            new Mark { StudentId = 3, Score = 79 }
        };

        // LINQ join
        var studentScores = from s in students
            join m in marks
                on s.Id equals m.StudentId
            select new
            {
                s.Name,
                m.Score
            };

        // Display
        Console.WriteLine("Student Scores:");
        foreach (var item in studentScores)
        {
            Console.WriteLine($"{item.Name} - {item.Score}");
        }

        Console.ReadLine();
    }
}