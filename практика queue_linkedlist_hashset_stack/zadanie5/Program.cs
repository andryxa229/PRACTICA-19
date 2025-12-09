using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zadanie5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<string, bool> cache = new Dictionary<string, bool>();
            Queue<string> cacheQueue = new Queue<string>();

            
            void AddToCache(string page)
            {
                Console.WriteLine($"\n+ {page}");

                if (cache.ContainsKey(page))
                {
                    Console.WriteLine($"Страница '{page}' уже в кэше");
                    return;
                }

                if (cacheQueue.Count >= 3)
                {
                    string oldestPage = cacheQueue.Dequeue();
                    cache.Remove(oldestPage);
                    Console.WriteLine($"-- удаляется {oldestPage}");
                }

                cacheQueue.Enqueue(page);
                cache[page] = true;

                Console.Write("Текущий кэш: ");
                Console.WriteLine(string.Join(", ", cacheQueue));
            }

            AddToCache("google.com");
            AddToCache("youtube.com");
            AddToCache("github.com");
            AddToCache("vk.com");

            Console.WriteLine("\n=== Все задания выполнены ===");
            Console.ReadLine();
            Console.ReadKey();
        }
    }
}
