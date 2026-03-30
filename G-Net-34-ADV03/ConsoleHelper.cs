using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_34_ADV03
{
    internal class ConsoleHelper
    {
        public static void PrintHeader(string title)
        {
            Console.WriteLine($"\n--- {title.ToUpper()} ---");
        }

        public static void PrintList(string message, List<int> list)
        {
            Console.WriteLine($"{message}: {string.Join(", ", list)}");
        }

        public static void PrintValue(string message, object value)
        {
            Console.WriteLine($"{message}: {value}");
        }

        public static void PrintFormatted(List<string> list)
        {
            Console.WriteLine("\nFormatting Grades:");
            list.ForEach(item => Console.WriteLine($" >> {item}"));
        }

        public static void PrintAllNumbers(Dictionary<string, string> phoneBook)
        {
            Console.WriteLine("All Names (Keys):");
            string allNames = string.Join(" | ", phoneBook.Keys);
            Console.WriteLine(allNames);

            Console.WriteLine(new string('-', 30));    

            Console.WriteLine("All Numbers (Values):");
            string allNumbers = string.Join(" | ", phoneBook.Values);
            Console.WriteLine(allNumbers);
        }
    }
}
