namespace samirlabs2
{
    class qno1
    {
        public static void Run()
        {
            string original = "Samir";
            Console.WriteLine("Original string: " + original);

            string modified = original.Replace('r', 'e');
            Console.WriteLine("Modified string: " + modified);

            Console.WriteLine("Original string after modification: " + original);
        }
    }
}