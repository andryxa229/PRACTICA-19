using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zadanie2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Stack<string> strings = new Stack<string>();
            Console.WriteLine("Введите строки (пустая строка для завершения):");
            while (true)
            {
                Console.Write("> ");
                string input = Console.ReadLine();
                if (string.IsNullOrEmpty(input))
                {
                    break;
                }
                strings.Push(input);
            }
            Console.WriteLine("\n Вывод в обратном порядке:");
            while (strings.Count > 0)
            {
                string stringelement = strings.Pop();
                Console.WriteLine(stringelement);
            }
            Console.ReadKey();
        }
    }
}
