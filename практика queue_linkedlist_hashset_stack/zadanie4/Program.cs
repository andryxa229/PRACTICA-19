using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zadanie4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            LinkedList<string> history = new LinkedList<string>();

            history.AddLast("google.com");
            history.AddLast("youtube.com");
            history.AddLast("github.com");

            Console.WriteLine("Исходная история:");
            Console.WriteLine(string.Join(" -- ", history));
            Console.WriteLine("\nКоманда: back");

            LinkedListNode<string> current = history.Last.Previous;
            Console.WriteLine($"Текущая страница: {current.Value}");
            Console.WriteLine("\nКоманда: back");

            current = current.Previous;
            Console.WriteLine($"Текущая страница: {current.Value}");
            Console.ReadKey();
        }
    }
}
