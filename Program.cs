using System;

class Program
{
    static void Main(string[] args)
    {
        double a, b, c, дискриминант, корень1, корень2;

        Console.WriteLine("Введите коэффициенты квадратного уравнения (ax^2 + bx + c = 0):");

        Console.Write("a: ");
        if (!double.TryParse(Console.ReadLine(), out a))
        {
            Console.WriteLine("Неверный ввод для a. Пожалуйста, введите корректное число.");
            return;
        }

        Console.Write("b: ");
        if (!double.TryParse(Console.ReadLine(), out b))
        {
            Console.WriteLine("Неверный ввод для b. Пожалуйста, введите корректное число.");
            return;
        }

        Console.Write("c: ");
        if (!double.TryParse(Console.ReadLine(), out c))
        {
            Console.WriteLine("Неверный ввод для c. Пожалуйста, введите корректное число.");
            return;
        }

        дискриминант = b * b - 4 * a * c;

        if (дискриминант > 0)
        {
            корень1 = (-b + Math.Sqrt(дискриминант)) / (2 * a);
            корень2 = (-b - Math.Sqrt(дискриминант)) / (2 * a);

            Console.WriteLine("Корни действительные и различные:");
            Console.WriteLine("Корень 1: " + корень1);
            Console.WriteLine("Корень 2: " + корень2);
        }
        else if (дискриминант == 0)
        {
            корень1 = (-b) / (2 * a);
            Console.WriteLine("Корни действительные и равные:");
            Console.WriteLine("Корень: " + корень1);
        }
        else
        {
            double действительнаяЧасть = (-b) / (2 * a);
            double мнимаяЧасть = Math.Sqrt(-дискриминант) / (2 * a);

            Console.WriteLine("Корни комплексные и сопряженные:");
            Console.WriteLine("Корень 1: " + действительнаяЧасть + " + " + мнимаяЧасть + "i");
            Console.WriteLine("Корень 2: " + действительнаяЧасть + " - " + мнимаяЧасть + "i");
        }
    }
}
