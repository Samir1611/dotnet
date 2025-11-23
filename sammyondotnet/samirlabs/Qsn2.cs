namespace SammyOnDotnet
{
    public class Student
    {
        public int StudentId { get; set; }
        public string Name { get; set; } = string.Empty;
    }
    public static class Qsn2
    {
        public static void Run()
        {
            var student = new Student
            {
                StudentId = 1,
                Name = "Samir Shakya"
            };

            Console.WriteLine("Student ID: " + student.StudentId);
            Console.WriteLine("Student Name: " + student.Name);
           
        }
    }
}