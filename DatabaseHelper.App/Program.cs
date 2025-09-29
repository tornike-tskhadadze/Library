namespace DatabaseHelper.App
{
    internal class Program
    {
        static void Main(string[] args)
        {
            PrintNumbers(1, 2, 3, 4, 5);
            PrintNumbers(10, 20);
        }

        static void PrintNumbers(params int[] numbers)
        {
            foreach (var number in numbers)
            {
                Console.WriteLine(number);
            }
        }
    }
}
