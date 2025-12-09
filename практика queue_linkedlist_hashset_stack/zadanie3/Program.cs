using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zadanie3_4_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            HashSet<string> uniqueNames = new HashSet<string>();
            Console.WriteLine("Введите имена (пустая строка для завершения):");
            while (true)
            {
                Console.Write("> ");
                string name = Console.ReadLine();
                if (string.IsNullOrEmpty(name))
                {
                    break;
                }
                uniqueNames.Add(name);
            }
            List<string> sortedNames = new List<string>(uniqueNames);
            sortedNames.Sort();
            Console.WriteLine("\nУникальные имена:");
            Console.WriteLine(string.Join(", ", sortedNames));
            Console.ReadKey();
        }
    }
}
