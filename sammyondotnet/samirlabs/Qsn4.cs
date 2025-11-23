using System;

namespace SammyOnDotnet.Qsn4
{

    public class Students
    {
        private string[] names = new string[4];

        public int Length => names.Length;
        public string this[int index]
        {
            get { return names[index]; }
            set { names[index] = value; }
        }



        public static void Run()
        {
            Students studentList = new Students();

            studentList[0] = "Sammir";
            studentList[1] = "Sudip";
            studentList[2] = "Sudipa";
            studentList[3] = "Shank";

            Console.WriteLine("List of Students:");
            for (int i = 0; i < studentList.Length; i++)
            {
                Console.WriteLine("Student " + (i + 1) + ": " + studentList[i]);
            }

           
        }
    }
}