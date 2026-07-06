using System;

namespace Arrays
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Задание 1: Массив чисел Фибоначчи  
            int[] fibonacci = new int[8];
            fibonacci[0] = 0;
            fibonacci[1] = 1;
            for (int i = 2; i < fibonacci.Length; i++)
            {
                fibonacci[i] = fibonacci[i - 1] + fibonacci[i - 2];
            }

            // Задание 2: Массив названий месяцев  
            string[] months = { "January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December" };

            // Задание 3: Двумерный массив 3x3  
            int[,] matrix = new int[3, 3];
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    matrix[i, j] = (int)Math.Pow(i + 2, j + 1);
                }
            }

            // Задание 4: Ломанный массив  
            double[][] jaggedArray = new double[3][];
            jaggedArray[0] = new double[5] { 1, 2, 3, 4, 5 };
            jaggedArray[1] = new double[2] { Math.E, Math.PI };
            jaggedArray[2] = new double[4] { Math.Log10(1), Math.Log10(10), Math.Log10(100), Math.Log10(1000) };

            // Задания 5 и 6  
            int[] array = { 1, 2, 3, 4, 5 };
            int[] array2 = { 7, 8, 9, 10, 11, 12, 13 };
            CopyArrays(array, array2, 3); // Копируем первые 3 элемента

            Array.Resize(ref array, array.Length * 2); // Увеличиваем размер массива в 2 раза

            // Вывод результатов  
            Console.WriteLine("Массив Фибоначчи: " + string.Join(", ", fibonacci));
            Console.WriteLine("Месяцы: " + string.Join(", ", months));
            Console.WriteLine("Матрица 3x3:");
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    Console.Write(matrix[i, j] + "\t");
                }
                Console.WriteLine();
            }
            Console.WriteLine("Ломанный массив:");
            foreach (var arr in jaggedArray)
            {
                Console.WriteLine(string.Join(", ", arr));
            }
            Console.WriteLine("Первый массив после изменения размера: " + string.Join(", ", array));
        }

        static void CopyArrays(int[] source, int[] destination, int count)
        {
            Array.Copy(source, destination, count);
        }
    }
}

