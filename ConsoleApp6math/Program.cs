using System;
using System.Text;
class Program
{
    // Функція f(x) = x^3 + b*x + c
    static double f(double x, double b, double c)
    {
        return Math.Pow(x, 3) + b * x + c;
    }
    // Похідна f'(x) = 3x^2 + b
    static double fDer(double x, double b)
    {
        return 3 * Math.Pow(x, 2) + b;
    }
    // Метод ньютона
    static double Newton(double b, double c, double x0, double eps, out int iterations)
    {
        iterations = 0;
        double x = x0;
        double xNext;

        do
        {
            iterations++;
            double fx = f(x, b, c);
            double fdx = fDer(x, b);

            xNext = x - fx / fdx;

            if (Math.Abs(xNext - x) < eps)
                break;

            x = xNext;
        }
        while (iterations < 1000); // обмеження ітерацій, щоб не було нескінченного циклу

        return xNext;
    }
    static void Main()
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;
        // Вихідні дані
        double b = 11.0;
        double c = 10.0;
        double x0 = -3.0;   // початкове наближення
        double eps = 1e-6;  // точність
        // основне обчислення
        int iters;
        double root = Newton(b, c, x0, eps, out iters);

        Console.WriteLine("=== Завдання #2 (варіант 11) ===");
        Console.WriteLine($"Рівняння: x^3 + {b}x + {c} = 0");
        Console.WriteLine($"Метод Ньютона, початкове x0 = {x0}");
        Console.WriteLine($"Знайдений корінь x = {root:F15}");
        Console.WriteLine($"Кількість ітерацій: {iters}");
        Console.WriteLine();
        // --- Аналіз впливу похибки Δb ---
        double deltaB = 1e-3;

        double bMinus = b - deltaB;
        double bPlus = b + deltaB;

        int itersMinus, itersPlus;
        double rootMinus = Newton(bMinus, c, x0, eps, out itersMinus);
        double rootPlus = Newton(bPlus, c, x0, eps, out itersPlus);

        double experimentalDiameter = Math.Abs(rootMinus - rootPlus);
        // Теоретична оцінка (формула dx/db = -x / (3x^2 + b))
        double dxdb = -root / (3 * Math.Pow(root, 2) + b);
        double theoreticalRadius = Math.Abs(dxdb * deltaB);
        double theoreticalDiameter = 2 * theoreticalRadius;

        Console.WriteLine("=== Аналіз похибки Δb ===");
        Console.WriteLine($"b- = {bMinus}, b+ = {bPlus}");
        Console.WriteLine($"Корінь при b-: x- = {rootMinus:F15}");
        Console.WriteLine($"Корінь при b+: x+ = {rootPlus:F15}");
        Console.WriteLine($"Експериментальний діаметр =(приблизно) {experimentalDiameter:E8}");
        Console.WriteLine($"Теоретичний діаметр =(приблизно) {theoreticalDiameter:E8}");
        Console.WriteLine();
        Console.WriteLine("Програма завершена успішно");
    }
}
