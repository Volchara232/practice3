using System.Diagnostics.Contracts;
using System.Collections.Generic;
using System.Reflection.Metadata;
namespace Task2
{
    class Task2ABC
    {
        private static void Task2a(List<float> firstCollection)
        {
            int i = 0;
            foreach (float el in firstCollection)
            {
                Console.WriteLine($"[{i}] = {el}");
                i++;
            }
        }
        private static List<float> Task2b(List<float> collection, int n)
        {
            collection.RemoveRange(0, n);
            return collection;
        }
        private static List<float> Task2c(List<float> collection)
        {
            float []arr = {1.1f, 2.4f, 4.4f};

            collection.Add(0.4f);
            collection.AddRange(arr);

            return collection;
        }
        public static List<float> TaskABC(List<float> collect)
        {
            Console.WriteLine("Задание 2a. Элементы коллекции List<float>:");
            Task2a(collect);

            Console.WriteLine("Задание 2b. Удаление n элементов(В данном случае двух):");
            collect = Task2b(collect, 2);
            Task2a(collect);

            Console.WriteLine("Задание 2c. Добавление других элеметов всеми возможными способами(Add, AddRange):");
            collect = Task2c(collect);
            Task2a(collect);

            return collect;

        }


    }
}