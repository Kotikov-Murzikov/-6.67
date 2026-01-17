
using System;
class Program
{
    static void Main()
    {
        Console.Write("Введите a: ");
        int a = int.Parse(Console.ReadLine());
        Console.Write("Введите b: ");
        int b = int.Parse(Console.ReadLine());

        int v(int x, int y)
        {
            while (y != 0)
            {
                int t = y;
                y = x % y;
                x = t;
            }
            return x;
        }
        int g = v(a, b);
        int r = (a / g) * b;
        Console.WriteLine($"НОД({a}, {b}) = {r}");

    }
}