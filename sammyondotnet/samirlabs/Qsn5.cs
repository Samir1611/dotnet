// using System;
//
// class Person
// {
//     public void ShowName()
//     {
//         Console.WriteLine("Single Inheritance:");
//         Console.WriteLine("Name: Ram\n");
//     }
// }
//
// class Employee : Person
// {
//     public void ShowJob()
//     {
//         Console.WriteLine("Job: Accountant\n");
//     }
// }
//
// // -------- Multilevel Inheritance --------
// class Base
// {
//     public void ShowLevel1()
//     {
//         Console.WriteLine("Multilevel Inheritance:");
//         Console.WriteLine("Level 1: Base class");
//     }
// }
//
// class MidLevel : Base
// {
//     public void ShowLevel2()
//     {
//         Console.WriteLine("Level 2: MidLevel class");
//     }
// }
//
// class TopLevel : MidLevel
// {
//     public void ShowLevel3()
//     {
//         Console.WriteLine("Level 3: TopLevel class\n");
//     }
// }
//
// // -------- Multiple Inheritance (via interfaces) --------
// interface IWork
// {
//     void DoWork();
// }
//
// interface IAttend
// {
//     void AttendMeeting();
// }
//
// class Staff : IWork, IAttend
// {
//     public void DoWork()
//     {
//         Console.WriteLine("Multiple Inheritance (via Interface):");
//         Console.WriteLine("Doing work on assigned project...");
//     }
//
//     public void AttendMeeting()
//     {
//         Console.WriteLine("Attending the department meeting\n");
//     }
// }
//
// // -------- Hierarchical Inheritance --------
// class BaseEmployee
// {
//     public void ShowInfo()
//     {
//         Console.WriteLine("Hierarchical Inheritance:");
//         Console.WriteLine("Common Employee Info");
//     }
// }
//
// class Developer : BaseEmployee
// {
//     public void Code()
//     {
//         Console.WriteLine("Developer is coding.");
//     }
// }
//
// class Designer : BaseEmployee
// {
//     public void Design()
//     {
//         Console.WriteLine("Designer is designing.\n");
//     }
// }
//
// class Program
// {
//     static void Main()
//     {
//         // Single Inheritance
//         Employee emp = new Employee();
//         emp.ShowName();
//         emp.ShowJob();
//
//         // Multilevel Inheritance
//         TopLevel top = new TopLevel();
//         top.ShowLevel1();
//         top.ShowLevel2();
//         top.ShowLevel3();
//
//         // Multiple Inheritance (via interface)
//         Staff staff = new Staff();
//         staff.DoWork();
//         staff.AttendMeeting();
//
//         // Hierarchical Inheritance
//         Developer dev = new Developer();
//         dev.ShowInfo();
//         dev.Code();
//
//         Designer des = new Designer();
//         des.ShowInfo();
//         des.Design();
//     }
// }