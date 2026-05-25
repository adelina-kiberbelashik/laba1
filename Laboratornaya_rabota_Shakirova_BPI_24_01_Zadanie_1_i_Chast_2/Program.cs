using System;
using System.Diagnostics;

namespace Laboratornaya_rabota_Shakirova_BPI_24_01_Zadanie_1_i_Chast_2
{
    class Program
    {
        static void Main(string[] args)
        {
            int dlina = Prvk("Длина массива: ", 0, "Не правильно,зай. введи число больше 0");
            int mini = Prvk("Минимум: ", 0, "Не правильно,зай. введи число больше 0");
            int maxi = Prvk("Максимум: ", mini, "Не правильно,зай. максимум должен быть больше минимума");

            int[] mass = new int[dlina];
            Random rand = new Random();

            for (int i = 0; i < dlina; i++)
                mass[i] = rand.Next(mini, maxi + 1);

            Console.WriteLine("\nИсходный массив:");
            Vivod(mass);

           
            int[] mass1 = (int[])mass.Clone();
            Stopwatch sw1 = Stopwatch.StartNew();

            RadixSort(mass1);

            sw1.Stop();
            Console.WriteLine("\nRadix Sort:");
            Vivod(mass1);
            Console.WriteLine($"Время: {sw1.Elapsed.TotalMilliseconds} мс");

            
            int[] mass2 = (int[])mass.Clone();
            Stopwatch sw2 = Stopwatch.StartNew();

            ShellSort(mass2);

            sw2.Stop();
            Console.WriteLine("\nShell Sort:");
            Vivod(mass2);
            Console.WriteLine($"Время: {sw2.Elapsed.TotalMilliseconds} мс");

            
            int[] mass3 = (int[])mass.Clone();
            Stopwatch sw3 = Stopwatch.StartNew();

            HeapSort(mass3);

            sw3.Stop();
            Console.WriteLine("\nHeap Sort:");
            Vivod(mass3);
            Console.WriteLine($"Время: {sw3.Elapsed.TotalMilliseconds} мс");

            Console.ReadLine();
        }

        static int Prvk(string text, int min, string err)
        {
            int x;
            while (true)
            {
                Console.Write(text);
                if (int.TryParse(Console.ReadLine(), out x) && x > min)
                    return x;
                Console.WriteLine(err);
            }
        }

        static void Vivod(int[] mass)
        {
            foreach (int x in mass)
                Console.Write(x + " ");
            Console.WriteLine();
        }

        
        static void RadixSort(int[] mass)
        {
            int max = mass[0];
            foreach (int x in mass)
                if (x > max) max = x;

            for (int exp = 1; max / exp > 0; exp *= 10)
                CountSort(mass, exp);
        }

        static void CountSort(int[] mass, int exp)
        {
            int n = mass.Length;
            int[] output = new int[n];
            int[] count = new int[10];

            for (int i = 0; i < n; i++)
                count[(mass[i] / exp) % 10]++;

            for (int i = 1; i < 10; i++)
                count[i] += count[i - 1];

            for (int i = n - 1; i >= 0; i--)
            {
                int index = (mass[i] / exp) % 10;
                output[count[index] - 1] = mass[i];
                count[index]--;
            }

            for (int i = 0; i < n; i++)
                mass[i] = output[i];
        }

        
        static void ShellSort(int[] mass)
        {
            int n = mass.Length;

            for (int shag = n / 2; shag > 0; shag /= 2)
            {
                for (int i = shag; i < n; i++)
                {
                    int temp = mass[i];
                    int j;

                    for (j = i; j >= shag && mass[j - shag] > temp; j -= shag)
                        mass[j] = mass[j - shag];

                    mass[j] = temp;
                }
            }
        }

        
        static void HeapSort(int[] mass)
        {
            int n = mass.Length;

            for (int i = n / 2 - 1; i >= 0; i--)
                Heapify(mass, n, i);

            for (int i = n - 1; i > 0; i--)
            {
                Swap(mass, 0, i);
                Heapify(mass, i, 0);
            }
        }

        static void Heapify(int[] mass, int n , int i)
        {
            int largest = i;
            int left = 2 * i + 1;
            int right = 2 * i + 2;

            if (left < n && mass[left] > mass[largest])
                largest = left;

            if (right < n && mass[right] > mass[largest])
                largest = right;

            if (largest != i)
            {
                Swap(mass, i, largest);
                Heapify(mass, n, largest);
            }
        }

        static void Swap(int[] mass, int i, int j)
        {
            int temp = mass[i];
            mass[i] = mass[j];
            mass[j] = temp;
        }
    }
}
