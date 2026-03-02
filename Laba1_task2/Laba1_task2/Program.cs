using System;
using System.Text.Json;

namespace Laba1_task2
{
    class Program
    {
        static void Main(string[] args)
        {
            int key;

            Dictionary<int, string> ingridients = new Dictionary<int, string>()
            {
                {1, "Flour"},
                {2, "Sugar"},
                {3, "Eggs"},
                {4, "Butter"},
                {5, "Milk"},
                {6, "Salt"},
                {7, "Baking Powder"},
                {8, "Vanilla Extract"},
                {9, "Cocoa Powder"},
                {10, "Yeast" },
                {11, "Olive Oil" },
                {12, "Garlic" },
                {13, "Onion" },
                {14, "Tomatoes" },
                {15, "Cheese" },
                {16, "Chicken" },
                {17, "Beef" },
                {18, "Pork" },
                {19, "Fish" },
                {20, "Shrimp" },
                {21, "Rice" },
                {22, "Pasta" },
                {23, "Beans" },
                {24, "Lentils" },
                {25, "Spinach" },
                {26, "Broccoli" },
                {27, "Carrots" },
                {28, "Potatoes" },
                {29, "Mushrooms" },
                {30, "Peppers" }
            };

            Console.Write("Please set a value of a key(number from 1 to 30): ");
            if (!int.TryParse(Console.ReadLine(), out key))
            {
                Console.WriteLine("Incorrect input. Please enter a number");
                return;
            }

            Dictionary<int, string> filteredItems = new Dictionary<int, string>();
            foreach (var item in ingridients)
            {
                if (item.Key >= key)
                {
                    filteredItems.Add(item.Key, item.Value);
                }
            }

            if (filteredItems.Count == 0)
            {
                filteredItems = null;
            }

            string jsonResult = JsonSerializer.Serialize(filteredItems);

            Console.WriteLine("\nJSON format:");
            Console.WriteLine(jsonResult);

            using (StreamWriter writer = new StreamWriter(@"E:\Uni\Programing\2Term\Laba1_task2\IngridientsJSON.txt"))
            {
                writer.Write(jsonResult);
            }
        }
    }
}