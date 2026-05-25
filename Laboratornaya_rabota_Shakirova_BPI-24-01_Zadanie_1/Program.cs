using System;
using System.Diagnostics;

namespace Laboratornaya_rabota_Shakirova_BPI_24_01_Zadanie_1
{
    class Program
    {
        static void Main(string[] args)
        {
            int dlina = Prvk("Длина массива: ", 0, "неправильный ввод,надо больше 0");
            int mini = Prvk("Минимум: ", 0, "неправильный ввод, надо больше 0");
            int maxi = Prvk("Максимум: ", mini, $"не правильно,солнце, максимум должен быть больше минимума {mini}");

            int[] numb = new int[dlina];
            Random rand = new Random();

            for (int i = 0; i < dlina; i++)
            {
                numb[i] = rand.Next(mini, maxi + 1);
            }

            Console.WriteLine("Исходный массив:");
            Vivod(numb);

            
            Array.Sort(numb);

            Console.WriteLine("Отсортированный массив:");
            Vivod(numb);

            int a = Prvk("\nВыбери число для поиска: ", mini - 1, "неправильно, введи число");

           
            Stopwatch sw1 = new Stopwatch();
            sw1.Start();

            int res = BinPoisk(numb, a);

            sw1.Stop();

            if (res != -1)
                Console.WriteLine($"Бинарный поиск: число найдено на позиции {res}");
            else
                Console.WriteLine("Бинарный поиск: число не найдено");

            Console.WriteLine($"Время бинарного поиска: {sw1.Elapsed.TotalMilliseconds} мс");

           
            Stopwatch sw2 = new Stopwatch();
            sw2.Start();

            int res2 = IntPoisk(numb, a);

            sw2.Stop();

            if (res2 != -1)
                Console.WriteLine($"Интерполяционный поиск: число найдено на позиции {res2}");
            else
                Console.WriteLine("Интерполяционный поиск: число не найдено");

            Console.WriteLine($"Время интерполяционного поиска: {sw2.Elapsed.TotalMilliseconds} мс");

            Console.ReadLine();
        }

        static int Prvk(string text, int mini, string oshb)
        {
            int a;
            while (true)
            {
                Console.Write(text);
                string input = Console.ReadLine();

                if (int.TryParse(input, out a) && a > mini)
                {
                    return a;
                }
                Console.WriteLine(oshb);
            }
        }

        static void Vivod(int[] arr)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write(arr[i] + " ");
                if ((i + 1) % 20 == 0) Console.WriteLine();
            }
            Console.WriteLine();
        }

        static int BinPoisk(int[] numb, int a)
        {
            int lev = 0;
            int prav = numb.Length - 1;

            while (lev <= prav)
            {
                int sr = (lev + prav) / 2;

                if (numb[sr] == a)
                    return sr;
                else if (numb[sr] < a)
                    lev = sr + 1;
                else
                    prav = sr - 1;
            }
            return -1;
        }

        static int IntPoisk(int[] numb, int a)
        {
            int left = 0;
            int right = numb.Length - 1;

            while (left <= right && a >= numb[left] && a <= numb[right])
            {
                if (numb[right] == numb[left])
                {
                    int mid = (left + right) / 2;
                    if (numb[mid] == a) return mid;
                    if (numb[mid] < a) left = mid + 1;
                    else right = mid - 1;
                    continue;
                }

                int pos = left + (a - numb[left]) * (right - left) / (numb[right] - numb[left]);

                if (pos < left || pos > right)
                    pos = (left + right) / 2;

                if (numb[pos] == a)
                    return pos;
                else if (numb[pos] < a)
                    left = pos + 1;
                else
                    right = pos - 1;
            }
            return -1;
        }
    }
}
    
