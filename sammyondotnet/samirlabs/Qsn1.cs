using System;

namespace samirlabs
{
    public class AddTwoDigits
    {
        private int num1; 
        private int num2;

        public AddTwoDigits(int a, int b)
        {
            num1 = a;
            num2 = b;
            Console.WriteLine($"The sum of {num1} and {num2} is: {num1 + num2}");
        }
    }
}