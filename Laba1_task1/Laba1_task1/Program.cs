namespace Laba1_task1
{
    class Program
    {
        static void Main(string[] args)
        {
            int x;
            List<int> list = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9 };

            Console.Write("Please enter a number X(from 1 to 9): ");
            if (!int.TryParse(Console.ReadLine(), out x))
            {
                Console.WriteLine("Incorrect input. Please enter a number");
                return;
            }

            int position = list.IndexOf(x);
            if (position == -1)
            {
                Console.WriteLine("Incorrect input. Enter a number from 1 to 9");
                return;
            }

            list.Reverse(0, position);
            list.Reverse(position + 1, list.Count - position - 1); 

            Console.WriteLine(string.Join(" ", list));
        }
    }
}
