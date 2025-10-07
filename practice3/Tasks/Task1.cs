using System;
using System.Collections;
using System.Diagnostics;
using Microsoft.VisualBasic;
namespace Tasks
{
    class Task1
    {
        private static void Print(ArrayList list)
        {
            for (int i = 0; i < list.Count; i++)
            {
                Console.WriteLine($"[{i}] = {list[i]} ");
            }
        }
        private static ArrayList Task1a(ArrayList list)
        {

            Random random = new Random();
            for (int i = 0; i < 5; i++)
            {
                int randomNumber = random.Next(1, 101);
                list.Add(randomNumber);
            }
            return list;
        }
        private static ArrayList Task1b(ArrayList list, string str)
        {
            list.Add(str);
            return list;
        }
        private static ArrayList Task1c(ArrayList list)
        {
            string? input;
            int index = 0;
            Console.Write("Введите индекс элемента, который хотите удалить: ");
            input = Console.ReadLine();
            if (input is null)
            {
                Console.WriteLine("\n Введен неверный элемент! Список не был изменен.");
                return list;
            }
            index = int.Parse(input);
            list.RemoveAt(index);
            return list;

        }
        private static ArrayList Task1d(ArrayList list)
        {
            Console.WriteLine($"Количество элементов: {list.Count}");
            Print(list);
            return list;
        }
        private static int Task1e(ArrayList list)
        {
            Console.Write("Введите элемент, который хотите найти: ");
            string? input;
            input = Console.ReadLine();
            if (input is null)
            {
                Console.WriteLine("\n Введен неверный элемент!");
                return -1;
            }
            for (int i = 0; i < list.Count; i++)
            {
                if (input == list[i].ToString())
                {
                    return i;
                }
            }
            return -1;
        }
        public static void FullTask()
        {
            ArrayList list;
            int i;
            string str = "Строка";
            list = new ArrayList();

            list = Task1a(list);
            Console.WriteLine("Задание 1a выполнено. Итог:");
            Print(list);

            list = Task1b(list, str);
            Console.WriteLine("Задание 1b выполнено. Итог:");
            Print(list);

            list = Task1c(list);
            Console.WriteLine("Задание 1с выполнено. Итог:");
            Print(list);

            Console.WriteLine("Задание 1d выполнено. Итог:");
            list = Task1d(list);

            
            i = Task1e(list);
            /* Очевидно что для задания 1e легче было использовать метод IndexOf, но из-за того,
               что мы не можем считать object с помощью ReadLine было решено обойтись без него.
               Иначе Task1e выглядит так:
               static int Task1e(ArrayList list, object obj)
               {
                   return list.IndexOf(obj);
               }
            */
            if (i == -1)
            {
                Console.WriteLine("Такого элемента нет в списке");
                return;
            }
            Console.WriteLine($"Его индекс: {i}");
            return;

        }
    }
}