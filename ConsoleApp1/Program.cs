using System;
// Задание 1: Первые 10 чисел Фибоначчи  
int a = 0, b = 1, c;
Console.WriteLine("Первые 10 чисел Фибоначчи:");
for (int i = 0; i < 10; i++)
{
    Console.WriteLine(a);
    c = a + b;
    a = b;
    b = c;
}

// Задание 2: Чётные числа от 2 до 20  
Console.WriteLine("\nЧётные числа от 2 до 20:");
for (int i = 2; i <= 20; i += 2)
{
    Console.WriteLine(i);
}

// Задание 3: Таблица умножения от 1 до 5  
Console.WriteLine("\nТаблица умножения от 1 до 5:");
for (int i = 1; i <= 5; i++)
{
    for (int j = 1; j <= 5; j++)
    {
        Console.Write($"{i * j}\t");
    }
    Console.WriteLine();
}

// Задание 4: Ввод пароля с проверкой  
string password = "qwerty";
string userInput;
do
{
    Console.Write("Введите пароль: ");
    userInput = Console.ReadLine();
} while (userInput != password);

Console.WriteLine("Пароль принят!");
