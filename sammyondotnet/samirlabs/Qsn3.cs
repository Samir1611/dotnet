namespace SammyOnDotnet.Qsn3
{
    internal static class Qsn3
    {
        public static void Run()
        {
            int[] numbers = { 10, 20, 30, 40, 50 };

            Console.WriteLine("Original Array:");
            foreach (int num in numbers)
            {
                Console.Write(num + " ");
            }

            Console.WriteLine();

            Array.Reverse(numbers);

            Console.WriteLine("\nReversed Array:");
            foreach (int num in numbers)
            {
                Console.Write(num + " ");
            }

            Console.ReadLine();
        }
    }
}