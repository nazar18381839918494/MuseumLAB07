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

            const int Capacity = 100;

            // Паралельні масиви для зберігання полів сутності «Експонат»
            int[] inventoryNumbers = new int[Capacity];
            string[] titles = new string[Capacity];
            string[] authors = new string[Capacity];
            int[] creationYears = new int[Capacity];
            int[] sectionCodes = new int[Capacity];
            double[] exhibitValues = new double[Capacity];
            string[] conditions = new string[Capacity];
            bool[] isExhibited = new bool[Capacity];

            int count = 0;
            int nextId = 1;

            bool running = true;
            while (running)
            {
                ShowMenu();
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

                    case "4":
                        AddExhibit(
                            inventoryNumbers,
                            titles,
                            authors,
                            creationYears,
                            sectionCodes,
                            exhibitValues,
                            conditions,
                            isExhibited,
                            ref count,
                            ref nextId);
                        Pause();
                        break;

                    case "5":
                        PrintExhibitsTable(
                            inventoryNumbers,
                            titles,
                            authors,
                            creationYears,
                            sectionCodes,
                            exhibitValues,
                            conditions,
                            isExhibited,
                            count);

                        if (count > 0)
                        {
                            double totalValue = CalculateTotalValue(exhibitValues, count);
                            int[] uniqueSections = new int[Capacity];
                            int[] sectionCounts = new int[Capacity];
                            int uniqueCount = CalculateSectionDistribution(sectionCodes, count, uniqueSections, sectionCounts);

                            Console.WriteLine($"\nСумарна оцінна вартість: {totalValue:F2} тис. грн");
                            Console.WriteLine("Розподіл експонатів за розділами:");
                            for (int i = 0; i < uniqueCount; i++)
                            {
                                Console.WriteLine($"  Розділ {uniqueSections[i]}: {sectionCounts[i]} шт.");
                            }
                        }

                        Pause();
                        break;

                    case "6":
                        if (count == 0)
                        {
                            Console.WriteLine("Список експонатів порожній — видаляти нічого.");
                        }
                        else
                        {
                            PrintExhibitsTable(
                                inventoryNumbers,
                                titles,
                                authors,
                                creationYears,
                                sectionCodes,
                                exhibitValues,
                                conditions,
                                isExhibited,
                                count);

                            Console.Write($"\nВведіть порядковий номер рядка для видалення (1–{count}): ");
                            if (int.TryParse((Console.ReadLine() ?? "").Trim(), out int number))
                            {
                                RemoveAt(
                                    inventoryNumbers,
                                    titles,
                                    authors,
                                    creationYears,
                                    sectionCodes,
                                    exhibitValues,
                                    conditions,
                                    isExhibited,
                                    ref count,
                                    number - 1);
                            }
                            else
                            {
                                Console.WriteLine("Помилка: введено не ціле число.");
                            }
                        }
                        Pause();
                        break;

                    case "7":
                        if (count == 0)
                        {
                            Console.WriteLine("Набір порожній: неможливо обчислити статистику та максимум.");
                        }
                        else
                        {
                            Statistics(exhibitValues, count, out double totalValue, out double averageValue);
                            FindMax(exhibitValues, count, out double maxValue, out int maxIndex);

                            Console.WriteLine("=== Статистика оцінної вартості експонатів ===");
                            Console.WriteLine($"Кількість експонатів:      {count}");
                            Console.WriteLine($"Сумарна оцінна вартість:   {totalValue:F2} тис. грн");
                            Console.WriteLine($"Середня оцінна вартість:   {averageValue:F2} тис. грн");
                            Console.WriteLine($"Найдорожчий експонат:      інв. №{inventoryNumbers[maxIndex]} «{titles[maxIndex]}» ({maxValue:F2} тис. грн)");
                        }
                        Pause();
                        break;

                    case "8":
                        int sampleYear = 1925;
                        Console.WriteLine("=== Дослід: значимий тип (int) та посилальний (double[]) ===");
                        Console.WriteLine($"[int без ref] Рік створення ДО виклику методу:    {sampleYear}");
                        TryChangeInt(sampleYear);
                        Console.WriteLine($"[int без ref] Рік створення ПІСЛЯ виклику методу: {sampleYear}");
                        Console.WriteLine();

                        if (count == 0)
                        {
                            Console.WriteLine("[double[]] Додайте хоча б один експонат у пункті 4 або 9, щоб перевірити зміну елемента масиву.");
                        }
                        else
                        {
                            Console.WriteLine($"[double[]] Перший елемент масиву ДО виклику методу:    {exhibitValues[0]:F2} тис. грн");
                            ChangeFirstElement(exhibitValues, count);
                            Console.WriteLine($"[double[]] Перший елемент масиву ПІСЛЯ виклику методу: {exhibitValues[0]:F2} тис. грн");
                        }
                        Pause();
                        break;

                    case "9":
                        SeedExhibits(
                            inventoryNumbers,
                            titles,
                            authors,
                            creationYears,
                            sectionCodes,
                            exhibitValues,
                            conditions,
                            isExhibited,
                            ref count,
                            ref nextId);
                        Pause();
                        break;

                    case "0":
                        running = false;
                        break;

                    default:
                        Console.WriteLine("Немає такого пункту. Спробуйте ще раз.");
                        Pause();
                        break;
                }
            }

            Console.WriteLine("Роботу завершено.");
        }

        // Виведення головного меню
        static void ShowMenu()
        {
            Console.WriteLine("=== Музей ===");
            Console.WriteLine("1 - довідка про систему");
            Console.WriteLine("2 - розрахунок страхування та реставрації (табулювання)");
            Console.WriteLine("3 - облік експонатів за розділами та днями");
            Console.WriteLine("4 - додати експонат");
            Console.WriteLine("5 - показати таблицю експонатів і підсумки");
            Console.WriteLine("6 - видалити експонат за порядковим номером");
            Console.WriteLine("7 - показати статистику оцінних вартостей");
            Console.WriteLine("8 - дослід: передавання за значенням і за посиланням");
            Console.WriteLine("9 - заповнити сховище тестовими експонатами");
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
            Console.WriteLine("  1. int    - інвентарний номер (призначається автоматично)");
            Console.WriteLine("  2. string - назва");
            Console.WriteLine("  3. string - автор");
            Console.WriteLine("  4. int    - рік створення");
            Console.WriteLine("  5. int    - код розділу експозиції (з довідника)");
            Console.WriteLine("  6. double - оцінна вартість");
            Console.WriteLine("  7. string - стан");
            Console.WriteLine("  8. bool   - чи виставлений");
        }

        // Додавання нового експоната у паралельні масиви
        static void AddExhibit(
            int[] inventoryNumbers,
            string[] titles,
            string[] authors,
            int[] creationYears,
            int[] sectionCodes,
            double[] exhibitValues,
            string[] conditions,
            bool[] isExhibited,
            ref int count,
            ref int nextId)
        {
            if (count >= inventoryNumbers.Length)
            {
                Console.WriteLine("Сховище заповнене (максимум 100 експонатів).");
                return;
            }

            // Спочатку збираємо всі поля у локальні змінні з перевіркою
            string title = ReadText("Назва експоната: ");
            string author = ReadText("Автор: ");
            int year = ReadInt($"Рік створення (-3000–{DateTime.Now.Year}): ", -3000, DateTime.Now.Year);
            int sectionCode = ReadInt("Код розділу експозиції (1–20): ", 1, 20);
            double value = ReadDouble("Оцінна вартість (тис. грн, 0.1–100000): ", 0.1, 100000.0);
            string condition = ReadText("Стан (наприклад, відмінний / добрий / потребує реставрації): ");
            bool exhibited = ReadBool("Чи виставлений в експозиції (так/ні): ");

            // Записуємо всі поля синхронно під індексом count
            inventoryNumbers[count] = nextId;
            titles[count] = title;
            authors[count] = author;
            creationYears[count] = year;
            sectionCodes[count] = sectionCode;
            exhibitValues[count] = value;
            conditions[count] = condition;
            isExhibited[count] = exhibited;

            count++;
            nextId++;

            Console.WriteLine($"Додано експонат з інвентарним номером №{inventoryNumbers[count - 1]}.");
        }

        // Виведення всіх експонатів таблицею з вирівняними стовпцями
        static void PrintExhibitsTable(
            int[] inventoryNumbers,
            string[] titles,
            string[] authors,
            int[] creationYears,
            int[] sectionCodes,
            double[] exhibitValues,
            string[] conditions,
            bool[] isExhibited,
            int count)
        {
            if (count <= 0)
            {
                Console.WriteLine("Записів поки немає.");
                return;
            }

            Console.WriteLine("Таблиця експонатів музею:");
            Console.WriteLine(
                $"{"Інв.№",6} {"Назва",-26} {"Автор",-20} {"Рік",6} {"Розділ",7} {"Вартість, тис.",15} {"Стан",-22} {"Виставл.",9}");
            Console.WriteLine(new string('-', 118));

            for (int i = 0; i < count; i++)
            {
                string mark = isExhibited[i] ? "так" : "ні";
                Console.WriteLine(
                    $"{inventoryNumbers[i],6} {titles[i],-26} {authors[i],-20} {creationYears[i],6} {sectionCodes[i],7} {exhibitValues[i],15:F2} {conditions[i],-22} {mark,9}");
            }

            Console.WriteLine($"\nЗаписів: {count}.");
        }

        // Обчислення сумарної оцінної вартості експонатів (нічого не виводить)
        static double CalculateTotalValue(double[] values, int count)
        {
            if (count <= 0)
            {
                return 0.0;
            }

            double sum = 0.0;
            for (int i = 0; i < count; i++)
            {
                sum += values[i];
            }

            return sum;
        }

        // Обчислення розподілу експонатів за розділами на фіксованих масивах (нічого не виводить)
        static int CalculateSectionDistribution(int[] sectionCodes, int count, int[] uniqueSections, int[] sectionCounts)
        {
            if (count <= 0)
            {
                return 0;
            }

            int uniqueCount = 0;

            for (int i = 0; i < count; i++)
            {
                int code = sectionCodes[i];
                int foundIndex = -1;

                for (int j = 0; j < uniqueCount; j++)
                {
                    if (uniqueSections[j] == code)
                    {
                        foundIndex = j;
                        break;
                    }
                }

                if (foundIndex >= 0)
                {
                    sectionCounts[foundIndex]++;
                }
                else
                {
                    uniqueSections[uniqueCount] = code;
                    sectionCounts[uniqueCount] = 1;
                    uniqueCount++;
                }
            }

            return uniqueCount;
        }

        // Заповнення сховища 6 готовими тестовими записами без запитань
        static void SeedExhibits(
            int[] inventoryNumbers,
            string[] titles,
            string[] authors,
            int[] creationYears,
            int[] sectionCodes,
            double[] exhibitValues,
            string[] conditions,
            bool[] isExhibited,
            ref int count,
            ref int nextId)
        {
            string[] sampleTitles =
            {
                "Кобзар (першодрук)",
                "Пектораль із Товстої Могили",
                "Чорний квадрат",
                "Запорожці пишуть листа",
                "Скіфський меч акінак",
                "Квіти на синьому тлі"
            };

            string[] sampleAuthors =
            {
                "Т. Шевченко",
                "Невідомий майстер",
                "К. Малевич",
                "І. Рєпін",
                "Невідомий майстер",
                "М. Примаченко"
            };

            int[] sampleYears = { 1840, -350, 1915, 1891, -450, 1978 };
            int[] sampleSections = { 1, 2, 3, 1, 2, 3 };
            double[] sampleValues = { 1250.00, 8500.00, 6200.50, 4300.00, 980.75, 1540.25 };
            string[] sampleConditions =
            {
                "добрий",
                "відмінний",
                "добрий",
                "потребує реставрації",
                "задовільний",
                "відмінний"
            };
            bool[] sampleExhibited = { true, true, false, false, true, true };

            int added = 0;
            for (int i = 0; i < sampleTitles.Length; i++)
            {
                if (count >= inventoryNumbers.Length)
                {
                    Console.WriteLine("Сховище заповнене — частину тестових записів не додано.");
                    break;
                }

                inventoryNumbers[count] = nextId;
                titles[count] = sampleTitles[i];
                authors[count] = sampleAuthors[i];
                creationYears[count] = sampleYears[i];
                sectionCodes[count] = sampleSections[i];
                exhibitValues[count] = sampleValues[i];
                conditions[count] = sampleConditions[i];
                isExhibited[count] = sampleExhibited[i];

                count++;
                nextId++;
                added++;
            }

            Console.WriteLine($"Додано тестових експонатів: {added}. Усього записів у сховищі: {count}.");
        }

        // Пошук найбільшої оцінної вартості та її індексу через out-параметри
        static void FindMax(double[] values, int count, out double maxValue, out int maxIndex)
        {
            if (count <= 0)
            {
                maxValue = 0;
                maxIndex = -1;
                return;
            }

            maxValue = values[0];
            maxIndex = 0;

            for (int i = 1; i < count; i++)
            {
                if (values[i] > maxValue)
                {
                    maxValue = values[i];
                    maxIndex = i;
                }
            }
        }

        // Обчислення сумарної та середньої оцінної вартості через out-параметри
        static void Statistics(double[] values, int count, out double sum, out double average)
        {
            sum = 0;
            for (int i = 0; i < count; i++)
            {
                sum += values[i];
            }

            average = count > 0 ? sum / count : 0;
        }

        // Видалення запису за індексом зі зсувом усіх паралельних масивів вліво
        static void RemoveAt(
            int[] inventoryNumbers,
            string[] titles,
            string[] authors,
            int[] creationYears,
            int[] sectionCodes,
            double[] exhibitValues,
            string[] conditions,
            bool[] isExhibited,
            ref int count,
            int index)
        {
            if (index < 0 || index >= count)
            {
                Console.WriteLine("Помилка: неправильний порядковий номер запису. Змін не внесено.");
                return;
            }

            int removedId = inventoryNumbers[index];

            for (int i = index; i < count - 1; i++)
            {
                inventoryNumbers[i] = inventoryNumbers[i + 1];
                titles[i] = titles[i + 1];
                authors[i] = authors[i + 1];
                creationYears[i] = creationYears[i + 1];
                sectionCodes[i] = sectionCodes[i + 1];
                exhibitValues[i] = exhibitValues[i + 1];
                conditions[i] = conditions[i + 1];
                isExhibited[i] = isExhibited[i + 1];
            }

            inventoryNumbers[count - 1] = 0;
            titles[count - 1] = null;
            authors[count - 1] = null;
            creationYears[count - 1] = 0;
            sectionCodes[count - 1] = 0;
            exhibitValues[count - 1] = 0;
            conditions[count - 1] = null;
            isExhibited[count - 1] = false;

            count--;
            Console.WriteLine($"Запис №{index + 1} (інв. №{removedId}) видалено.");
        }

        // Спроба змінити значимий параметр int без ref (зміна лишається всередині методу)
        static void TryChangeInt(int year)
        {
            year += 100;
        }

        // Зміна елемента масиву (посилальний тип — зміна зберігається у Main)
        static void ChangeFirstElement(double[] values, int count)
        {
            if (count > 0)
            {
                values[0] += 10.0;
            }
        }

        // Зчитування непорожнього текстового рядка
        static string ReadText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? "").Trim();

                if (input.Length > 0)
                {
                    return input;
                }

                Console.WriteLine("Помилка: поле не може бути порожнім. Спробуйте ще раз.");
            }
        }

        // Зчитування логічного значення (так/ні)
        static bool ReadBool(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? "").Trim().ToLower();

                if (input == "так")
                {
                    return true;
                }

                if (input == "ні")
                {
                    return false;
                }

                Console.WriteLine("Помилка: введіть «так» або «ні».");
            }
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

            Console.Write($"{"Розділ \\ День",-15}");
            for (int c = 1; c <= cols; c++)
            {
                Console.Write($"{"День " + c,8}");
            }
            Console.WriteLine($"{"Разом",10}");
            Console.WriteLine(new string('-', 15 + cols * 8 + 10));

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