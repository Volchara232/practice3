using System;
using System.Collections;
using System.Diagnostics;
namespace Practice3
{
    class Program
    {
        static void Print(ArrayList list)
        {
            for (int i = 0; i < list.Count; i++)
            {
                Console.WriteLine($"[{i}] = {list[i]} ");
            }
        }
        static ArrayList Task1a(ArrayList list)
        {

            Random random = new Random();
            for (int i = 0; i < 5; i++)
            {
                int randomNumber = random.Next(1, 101);
                list.Add(randomNumber);
            }
            return list;
        }
        static ArrayList Task1b(ArrayList list, string str)
        {
            list.Add(str);
            return list;
        }
        static ArrayList Task1c(ArrayList list)
        {
            string? input;
            int index = 0;
            Console.Write("Введите индекс элемента, который хотите удалить: ");
            input = Console.ReadLine();
            if (input is null)
            {
                Console.WriteLine("\n Введен неверный элемент! Список не был измене.");
                return list;
            }
            index = int.Parse(input);
            list.RemoveAt(index);
            return list;

        }
        static void Main()
        {
            ArrayList list;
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


        }
    }
}