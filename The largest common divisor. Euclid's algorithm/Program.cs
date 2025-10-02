using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Сокращение дроби");
        
        Console.Write("Введите числитель: ");
        int numerator = int.Parse(Console.ReadLine());
        
        Console.Write("Введите знаменатель: ");
        int denominator = int.Parse(Console.ReadLine());
        
        // Проверка знаменателя на ноль
        if (denominator == 0)
        {
            Console.WriteLine("Ошибка: знаменатель не может быть равен нулю!");
            return;
        }
        
        // Сохраняем знак дроби
        int sign = 1;
        if (numerator < 0 && denominator < 0)
        {
            numerator = Math.Abs(numerator);
            denominator = Math.Abs(denominator);
        }
        else if (numerator < 0)
        {
            numerator = Math.Abs(numerator);
            sign = -1;
        }
        else if (denominator < 0)
        {
            denominator = Math.Abs(denominator);
            sign = -1;
        }
        
        // Находим НОД с помощью алгоритма Евклида
        int gcd = FindGCD(numerator, denominator);
        
        // Сокращаем дробь
        int reducedNumerator = numerator / gcd;
        int reducedDenominator = denominator / gcd;
        
        // Учитываем знак
        reducedNumerator *= sign;
        
        Console.WriteLine($"Результат: {reducedNumerator} / {reducedDenominator}");
    }
    
    // Функция нахождения НОД
    static int FindGCD(int a, int b)
    {
        a = Math.Abs(a);
        b = Math.Abs(b);
        
        while (b != 0)
        {
            int temp = b;
            b = a % b;
            a = temp;
        }
        
        return a;
    }
}