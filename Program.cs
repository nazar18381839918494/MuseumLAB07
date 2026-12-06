using System;
using System.Globalization;
using System.Text;

namespace Museum
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            // Тут лежить наш цикл та виконується сам код
            bool running = true;
            while (running)
            {
                ShowMenu();
                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1": ShowAbout(); Pause(); break;
                    case "2": ShowInsuranceTable(); Pause(); break;
                    case "3": ShowExpositionTable(); Pause(); break;
                    case "0": running = false; break;
                    default: Console.WriteLine("Немає такого пункту. Спробуйте ще раз."); Pause(); break;
                }
            }

            Console.WriteLine("Роботу завершено.");
        }
        // Далі ідуть методи та логіка программи

        // Виведення головного меню
        static void ShowMenu()
        {
            Console.WriteLine("=== Музей ===");
            Console.WriteLine("1 - довідка про систему");
            Console.WriteLine("2 - розрахунок страхування та реставрації (табулювання)");
            Console.WriteLine("3 - облік експонатів за розділами та днями");
            Console.WriteLine("0 - вихід");
            Console.Write("Ваш вибір: ");
        }

        // Пауза перед очищенням консолі
        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey(true);
            Console.Clear();
        }

        // Виведення довідки про тему, сутність та поля
        static void ShowAbout()
        {
            Console.WriteLine("Тема: Музей");
            Console.WriteLine("Головна сутність: Експонат (8 полів)");
            Console.WriteLine("Довідник: Розділ експозиції\n");
            Console.WriteLine("Поля сутності «Експонат»:");
            Console.WriteLine("  1. int    - інвентарний номер");
            Console.WriteLine("  2. string - назва");
            Console.WriteLine("  3. string - автор");
            Console.WriteLine("  4. int    - рік створення");
            Console.WriteLine("  5. int    - код розділу експозиції (з довідника)");
            Console.WriteLine("  6. double - оцінна вартість");
            Console.WriteLine("  7. string - стан");
            Console.WriteLine("  8. bool   - чи виставлений");
        }

        // Зчитування дробового числа в заданих межах
        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? "").Trim().Replace(',', '.');

                if (!double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out double value)
                    || double.IsNaN(value) || double.IsInfinity(value))
                {
                    Console.WriteLine("Помилка: введено не число. Спробуйте ще раз.");
                    continue;
                }

                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: значення має бути в межах від {min} до {max}.");
                    continue;
                }

                return value;
            }
        }

        // Зчитування цілого числа в заданих межах
        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? "").Trim();

                if (!int.TryParse(input, out int value))
                {
                    Console.WriteLine("Помилка: введено не ціле число. Спробуйте ще раз.");
                    continue;
                }

                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: значення має бути в межах від {min} до {max}.");
                    continue;
                }

                return value;
            }
        }

        // Розрахунок вартості страхування експоната (2.5% + базовий внесок)
        static double CalculateInsurance(double value)
        {
            return value * 0.025 + 0.15;
        }

        // Розрахунок резерву на реставрацію експоната
        static double CalculateRestorationFund(double value)
        {
            return Math.Sqrt(value) * 0.35;
        }

        // Розрахунок кількості оглянутих експонатів для розділу та дня
        static int CalculateExhibitsCount(int section, int day)
        {
            return (section * 3 + day * 2) % 9 + 1;
        }

        // Введення параметрів і запуск табулювання витрат
        static void ShowInsuranceTable()
        {
            double from = ReadDouble("Початкова оцінна вартість (тис. грн, 0.1–1000): ", 0.1, 1000.0);
            double to = ReadDouble($"Кінцева оцінна вартість (тис. грн, {from:F2}–1000): ", from, 1000.0);
            double step = ReadDouble("Крок табулювання (0.01–100): ", 0.01, 100.0);

            PrintInsuranceTable(from, to, step);
        }

        // Табулювання витрат на страхування та реставрацію
        static void PrintInsuranceTable(double from, double to, double step)
        {
            if (from < 0 || step <= 0 || from > to)
            {
                Console.WriteLine("Помилка: некоректні межі або крок табулювання.");
                return;
            }

            Console.WriteLine("\nЗалежність витрат від оцінної вартості експоната:");
            Console.WriteLine($"{"Вартість, тис.",15}{"Страхування",15}{"Фонд реставр.",15}");
            Console.WriteLine(new string('-', 45));

            for (double x = from; x <= to + 1e-9; x += step)
            {
                double insurance = CalculateInsurance(x);
                double restoration = CalculateRestorationFund(x);
                Console.WriteLine($"{x,15:F2}{insurance,15:F3}{restoration,15:F3}");
            }
        }

        // Введення розмірів і запуск таблиці обліку експонатів
        static void ShowExpositionTable()
        {
            int rows = ReadInt("Введіть кількість розділів експозиції (1–20): ", 1, 20);
            int cols = ReadInt("Введіть кількість днів огляду (1–14): ", 1, 14);

            PrintExpositionTable(rows, cols);
        }

        // Виведення таблиці обліку експонатів із підсумками
        static void PrintExpositionTable(int rows, int cols)
        {
            if (rows <= 0 || cols <= 0)
            {
                Console.WriteLine("Помилка: розміри таблиці мають бути додатними.");
                return;
            }

            Console.WriteLine("\nКількість оглянутих експонатів за розділами та днями:");

            int[] colTotals = new int[cols];
            int grandTotal = 0;

            // Шапка таблиці
            Console.Write($"{"Розділ \\ День",-15}");
            for (int c = 1; c <= cols; c++)
            {
                Console.Write($"{"День " + c,8}");
            }
            Console.WriteLine($"{"Разом",10}");
            Console.WriteLine(new string('-', 15 + cols * 8 + 10));

            // Основні рядки таблиці
            for (int r = 1; r <= rows; r++)
            {
                int rowSum = 0;
                Console.Write($"{"Розділ " + r,-15}");

                for (int c = 1; c <= cols; c++)
                {
                    int exhibits = CalculateExhibitsCount(r, c);
                    rowSum += exhibits;
                    colTotals[c - 1] += exhibits;
                    Console.Write($"{exhibits,8}");
                }

                grandTotal += rowSum;
                Console.WriteLine($"{rowSum,10}");
            }

            // Нижній рядок підсумків
            Console.WriteLine(new string('-', 15 + cols * 8 + 10));
            Console.Write($"{"Разом",-15}");
            for (int c = 0; c < cols; c++)
            {
                Console.Write($"{colTotals[c],8}");
            }
            Console.WriteLine($"{grandTotal,10}");
        }
    }
}