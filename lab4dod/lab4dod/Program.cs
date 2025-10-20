using System;

namespace ConsoleApp_NonlinearSolvers
{
    class Program
    {
        // ---------------- Функція ----------------
        public static double f(double x)
        {
            // Приклад функції: f(x) = x^2 - 4
            return x * x - 4;
        }

        // ---------------- Метод ділення навпіл ----------------
        public static void BisectionMethod(double a, double b, double Eps)
        {
            double c;
            int iterations = 0;

            if (f(a) * f(b) > 0)
            {
                Console.WriteLine("На проміжку немає кореня.");
                return;
            }

            while (Math.Abs(b - a) > Eps)
            {
                c = 0.5 * (a + b);
                iterations++;

                if (Math.Abs(f(c)) < Eps)
                {
                    Console.WriteLine($"Корінь знайдено: x ≈ {c}, ітерацій: {iterations}");
                    return;
                }

                if (f(a) * f(c) < 0) b = c;
                else a = c;
            }

            Console.WriteLine($"Корінь знайдено: x ≈ {(a + b) / 2}, ітерацій: {iterations}");
        }

        // ---------------- Метод Ньютона ----------------
        public static void NewtonMethod(double a, double b, double Eps, int Kmax)
        {
            double D = Eps / 100.0;
            double x, Dx;
            int i;
            bool rootFound = false;

            // Вибір початкового x для збіжності
            if (f(b) * f2p(b, D) < 0)
                x = b;
            else if (f(a) * f2p(a, D) < 0)
                x = a;
            else
            {
                Console.WriteLine("Збіжність методу Ньютона не гарантується на цьому проміжку.");
                return;
            }

            for (i = 1; i <= Kmax; i++)
            {
                Dx = f(x) / fp(x, D);
                x = x - Dx;

                if (Math.Abs(Dx) <= Eps)
                {
                    Console.WriteLine($"Корінь знайдено: x ≈ {x}, ітерацій: {i}");
                    rootFound = true;
                    break;
                }
            }

            if (!rootFound)
                Console.WriteLine($"За {Kmax} ітерацій корінь з точністю {Eps} не знайдено");
        }

        // ---------------- Перша похідна (чисельно) ----------------
        public static double fp(double x, double D)
        {
            return (f(x + D) - f(x)) / D;
        }

        // ---------------- Друга похідна (чисельно) ----------------
        public static double f2p(double x, double D)
        {
            return (f(x + D) + f(x - D) - 2 * f(x)) / (D * D);
        }

        // ---------------- Main ----------------
        static void Main(string[] args)
        {
            double a, b, Eps;
            int Kmax;

            // Введення даних
            Console.Write("Введіть a (ліва межа): ");
            a = Convert.ToDouble(Console.ReadLine());

            Console.Write("Введіть b (права межа): ");
            b = Convert.ToDouble(Console.ReadLine());

            Console.Write("Введіть точність Eps: ");
            Eps = Convert.ToDouble(Console.ReadLine());

            Console.Write("Введіть максимально допустиму кількість ітерацій для методу Ньютона Kmax: ");
            Kmax = Convert.ToInt32(Console.ReadLine());

            // Вибір методу
            Console.WriteLine("Оберіть метод розв’язання:");
            Console.WriteLine("1 – Метод ділення навпіл (МДН)");
            Console.WriteLine("2 – Метод Ньютона (МН)");
            Console.Write("Ваш вибір: ");
            string choice = Console.ReadLine();

            Console.WriteLine();

            if (choice == "1")
                BisectionMethod(a, b, Eps);
            else if (choice == "2")
                NewtonMethod(a, b, Eps, Kmax);
            else
                Console.WriteLine("Невірний вибір методу.");

            Console.ReadLine(); // Затримка екрану
        }
    }
}
