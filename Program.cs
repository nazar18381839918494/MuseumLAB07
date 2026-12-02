using System;
using System.Text;

namespace Museum
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            bool running = true;
            while (running)
            {
                Console.WriteLine("=== Музей ===");
                Console.WriteLine("1 — довідка про систему");
                Console.WriteLine("2 — розрахунок страхування та реставрації (табулювання)");
                Console.WriteLine("3 — облік експонатів за розділами та днями");
                Console.WriteLine("0 — вихід");
                Console.Write("Ваш вибір: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        ShowAbout();
                        Pause();
                        break;
                    case "2":
                        ShowInsuranceTable();
                        Pause();
                        break;
                    case "3":
                        ShowExpositionTable();
                        Pause();
                        break;
                    case "0":
                        running = false;
                        Console.WriteLine("Роботу завершено.");
                        break;
                    default:
                        Console.WriteLine("Немає такого пункту. Спробуйте ще раз.");
                        Pause();
                        break;
                }
            }
        }

        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey(true);
            Console.Clear();
        }

        static void ShowAbout()
        {
            Console.WriteLine("Тема: Музей");
            Console.WriteLine("Головна сутність: Експонат (8 полів)");
            Console.WriteLine("Довідник: Розділ експозиції\n");
            Console.WriteLine("Поля сутності «Експонат»:");
            Console.WriteLine("  1. int    — інвентарний номер");
            Console.WriteLine("  2. string — назва");
            Console.WriteLine("  3. string — автор");
            Console.WriteLine("  4. int    — рік створення");
            Console.WriteLine("  5. int    — код розділу експозиції (з довідника)");
            Console.WriteLine("  6. double — оцінна вартість");
            Console.WriteLine("  7. string — стан");
            Console.WriteLine("  8. bool   — чи виставлений");
        }
        static void ShowInsuranceTable()
        {
            double from = 1.0;   // початкова оцінна вартість (тис. грн)
            double to = 5.0;     // кінцева оцінна вартість (тис. грн)
            double step = 0.5;   // крок (9 рядків)

            Console.WriteLine("Залежність витрат від оцінної вартості експоната:");
            Console.WriteLine($"{"Вартість, тис.",15}{"Страхування",15}{"Фонд реставр.",15}");
            Console.WriteLine(new string('-', 45));

            for (double x = from; x <= to + 1e-9; x += step)
            {
                double insurance = x * 0.025 + 0.15;          // 2.5% + базовий внесок
                double restoration = Math.Sqrt(x) * 0.35;     // нелінійний резерв на реставрацію
                Console.WriteLine($"{x,15:F2}{insurance,15:F3}{restoration,15:F3}");
            }
        }
        static void ShowExpositionTable()
        {
            Console.Write("Введіть кількість розділів експозиції (рядків): ");
            if (!int.TryParse(Console.ReadLine(), out int rows) || rows <= 0)
            {
                Console.WriteLine("Помилка: кількість рядків має бути додатним цілим числом.");
                return;
            }

            Console.Write("Введіть кількість днів огляду (стовпців): ");
            if (!int.TryParse(Console.ReadLine(), out int cols) || cols <= 0)
            {
                Console.WriteLine("Помилка: кількість стовпців має бути додатним цілим числом.");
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

            // Рядки таблиці
            for (int r = 1; r <= rows; r++)
            {
                int rowSum = 0;
                Console.Write($"{"Розділ " + r,-15}");

                for (int c = 1; c <= cols; c++)
                {
                    int exhibits = (r * 3 + c * 2) % 9 + 1;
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