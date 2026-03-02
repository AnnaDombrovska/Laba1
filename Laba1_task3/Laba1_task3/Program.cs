namespace Laba1_task3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int D;

            List<int> A = new List<int>
            {
                15, 42, -5, 35, 15, 10, 0, 25, -15, 35, 8, 45, 15, 99, 105, 35
            };

            Console.WriteLine("initial sequence A:");
            Console.WriteLine(string.Join(", ", A));

            Console.Write("Enter a serched number D(from 0 to 9): ");

            if (!int.TryParse(Console.ReadLine(), out D) || D < 0 || D > 9)
            {
                Console.WriteLine("Incorrect input. Enter a one number from 0 to 9");
                return;
            }

            var result = A
                .Where(x => x > 0)          // Беремо лише додатні
                .Where(x => x % 10 == D)    // Ті, що закінчуються на D
                .Reverse()                  // Перевертаємо
                .Distinct()                 // Залишаємо унікальні (ті, що були останніми)
                .Reverse();                 // Повертаємо вихідний порядок


            if (result.Any())
            {
                Console.WriteLine($"\nResult (positive number, which end with {D}, without dublication):");
                Console.WriteLine(string.Join(", ", result));
            }
            else
            {
                Console.WriteLine("There are no numbers in the sequence that meet the conditions");
            }
        }
    }
}
