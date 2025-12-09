using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zadanie1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Задание 1
            Queue<string> clients = new Queue<string>();
            clients.Enqueue("Анна");
            clients.Enqueue("Петр");
            clients.Enqueue("Ольга");
            clients.Enqueue("Иван");
            clients.Enqueue("Мария");
            Console.Write("Очередь: ");
            Console.WriteLine(string.Join(", ", clients));
            while (clients.Count > 0)
            {
                string currentClient = clients.Dequeue();
                Console.WriteLine($"Обслуживаем: {currentClient}");
            }
            Console.WriteLine();
            Console.WriteLine("Очередь пуста");
            Console.ReadKey();
        }
    }
}
