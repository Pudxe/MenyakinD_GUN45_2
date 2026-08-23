using System;

class Program
{
    static void Main()
    {
        // Ввод первого числа  
        Console.WriteLine("Please enter the first number:");
        if (!int.TryParse(Console.ReadLine(), out int a))
        {
            Console.WriteLine("Error! Invalid input for the first number.");
            return;
        }

        // Ввод второго числа  
        Console.WriteLine("Please enter the second number:");
        if (!int.TryParse(Console.ReadLine(), out int b))
        {
            Console.WriteLine("Error! Invalid input for the second number.");
            return;
        }

        // Ввод оператора  
        Console.WriteLine("Please enter the operator (&, |, ^):");
        char operation = Console.ReadKey().KeyChar;
        Console.WriteLine(); // Для переноса на новую строку

        // Проверка и выполнение операции  
        int result;
        switch (operation)
        {
            case '&':
                result = a & b;
                break;
            case '|':
                result = a | b;
                break;
            case '^':
                result = a ^ b;
                break;
            default:
                Console.WriteLine("Error! Invalid operator.");
                return;
        }

        // Вывод результата  
        Console.WriteLine($"Result in decimal: {result}");
        Console.WriteLine($"Result in binary: {Convert.ToString(result, 2)}");
        Console.WriteLine($"Result in hexadecimal: {Convert.ToString(result, 16).ToUpper()}");
    }
}
