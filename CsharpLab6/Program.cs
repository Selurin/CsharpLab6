using System.Text;

namespace CsharpLab6
{
    /// <summary>
    /// Главный класс приложения, содержащий точку входа и обработчики заданий лабораторной работы №6.
    /// </summary>
    internal class Program
    {
        /// <summary>
        /// Экземпляр калькулятора, используемый для демонстрации работы делегатов.
        /// </summary>
        private static readonly Calculator _calculator = new();

        /// <summary>
        /// Точка входа в приложение. Настраивает кодировку консоли, формирует меню заданий и запускает цикл выбора.
        /// </summary>
        /// <param name="args">Аргументы командной строки.</param>
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            var menu = new LabMenu();
            menu.Add("1.1", "Калькулятор: базовый делегат MathOperation", Task1_1);
            menu.Add("1.2", "Калькулятор: делегат как параметр (Calculate)", Task1_2);
            menu.Add("2.1", "Расширяющий метод string.IsPalindrome()", Task2_1);
            menu.Add("2.2", "Расширяющий метод List<int>.SumEven()", Task2_2);
            menu.Add("3.1", "Анонимный тип из объекта Book", Task3_1);
            menu.Add("3.2", "Массив анонимных типов (координаты)", Task3_2);
            menu.Add("4.1", "Кот и декоратор подсчёта мяуканий", Task4_1);
            menu.Add("4.2", "Интерфейс Мяуканье: вызов meow() для набора объектов", Task4_2);
            menu.Add("4.3", "Количество мяуканий: подсчёт после работы метода", Task4_3);

            menu.Run();
        }

        /// <summary>
        /// Задание 1.1: создание и вызов экземпляров делегата <see cref="MathOperation"/> для базовых арифметических 
        /// операций.
        /// </summary>
        static void Task1_1()
        {
            Console.WriteLine("\n--- Задание 1.1: Базовый делегат ---");

            int a = ConsoleHelper.ReadInt("Введите первое целое число (a)");
            int b = ConsoleHelper.ReadInt("Введите второе целое число (b)");

            MathOperation addOp = _calculator.Add;
            MathOperation subtractOp = _calculator.Subtract;
            MathOperation multiplyOp = _calculator.Multiply;

            try
            {
                Console.WriteLine($"Сложение:  {a} + {b} = {addOp(a, b)}");
                Console.WriteLine($"Вычитание: {a} - {b} = {subtractOp(a, b)}");
                Console.WriteLine($"Умножение: {a} * {b} = {multiplyOp(a, b)}");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Ошибка: результат вычисления вышел за пределы диапазона типа int.");
            }
        }

        /// <summary>
        /// Задание 1.2: передача методов калькулятора в метод <see cref="Calculate"/> через делегат.
        /// </summary>
        static void Task1_2()
        {
            Console.WriteLine("\n--- Задание 1.2: Делегат как параметр ---");

            int a = ConsoleHelper.ReadInt("Введите первое целое число (a)");
            int b = ConsoleHelper.ReadInt("Введите второе целое число (b)");

            try
            {
                int sum = Calculate(a, b, _calculator.Add);
                int diff = Calculate(a, b, _calculator.Subtract);
                int prod = Calculate(a, b, _calculator.Multiply);

                Console.WriteLine($"Calculate (Add):      {a} + {b} = {sum}");
                Console.WriteLine($"Calculate (Subtract): {a} - {b} = {diff}");
                Console.WriteLine($"Calculate (Multiply): {a} * {b} = {prod}");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Ошибка: результат вычисления вышел за пределы диапазона типа int.");
            }
        }

        /// <summary>
        /// Выполняет вычисление над двумя целыми числами с использованием переданного делегата операции.
        /// </summary>
        /// <param name="a">Первый операнд.</param>
        /// <param name="b">Второй операнд.</param>
        /// <param name="op">Делегат арифметической операции.</param>
        /// <returns>Результат выполнения операции <paramref name="op"/>.</returns>
        static int Calculate(int a, int b, MathOperation op)
        {
            return _calculator.Calculate(a, b, op);
        }

        /// <summary>
        /// Задание 2.1: проверка введённой пользователем строки на палиндром с помощью расширяющего метода 
        /// <see cref="StringExtensions.IsPalindrome"/>.
        /// </summary>
        static void Task2_1()
        {
            Console.WriteLine("\n--- Задание 2.1: Расширяющий метод IsPalindrome ---");

            string text = ConsoleHelper.ReadString("Введите строку для проверки");
            bool isPalindrome = text.IsPalindrome();

            Console.WriteLine(isPalindrome
                ? $"Строка \"{text}\" является палиндромом."
                : $"Строка \"{text}\" не является палиндромом.");
        }

        /// <summary>
        /// Задание 2.2: вычисление суммы чётных элементов списка с помощью расширяющего метода 
        /// <see cref="ListExtensions.SumEven"/>.
        /// </summary>
        static void Task2_2()
        {
            Console.WriteLine("\n--- Задание 2.2: Расширяющий метод SumEven ---");

            int count = ConsoleHelper.ReadInt(
                "Введите количество элементов списка",
                validator: n => n >= 0,
                validationError: "Количество элементов не может быть отрицательным.");

            var numbers = new List<int>(count);
            for (int i = 0; i < count; i++)
            {
                int item = ConsoleHelper.ReadInt($"Введите элемент [{i + 1}]");
                numbers.Add(item);
            }

            try
            {
                int evenSum = numbers.SumEven();
                Console.WriteLine($"Список: [{string.Join(", ", numbers)}]");
                Console.WriteLine($"Сумма чётных элементов: {evenSum}");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Ошибка: сумма чётных элементов вышла за пределы диапазона типа int.");
            }
        }

        /// <summary>
        /// Задание 3.1: создание экземпляра <see cref="Book"/> и его проекция в объект анонимного типа со свойствами 
        /// названия и автора.
        /// </summary>
        static void Task3_1()
        {
            Console.WriteLine("\n--- Задание 3.1: Анонимный тип из объекта ---");

            string title = ConsoleHelper.ReadString("Введите название книги");
            string author = ConsoleHelper.ReadString("Введите автора книги");
            int currentYear = DateTime.Now.Year;
            int year = ConsoleHelper.ReadInt(
                "Введите год издания",
                validator: y => y >= 1 && y <= currentYear,
                validationError: $"Год издания должен быть от 1 до {currentYear}.");

            var book = new Book
            {
                Title = title,
                Author = author,
                Year = year
            };

            var bookInfo = new
            {
                book.Title,
                book.Author
            };

            Console.WriteLine($"Исходный объект Book: \"{book.Title}\", {book.Author} ({book.Year} г.)");
            Console.WriteLine($"Анонимный объект:     Title = \"{bookInfo.Title}\", Author = \"{bookInfo.Author}\"");
        }

        /// <summary>
        /// Задание 3.2: генерация и вывод массива из пяти объектов анонимного типа со случайными координатами.
        /// </summary>
        static void Task3_2()
        {
            Console.WriteLine("\n--- Задание 3.2: Массив анонимных типов ---");

            int min = ConsoleHelper.ReadInt("Введите минимальное значение координаты");


            int max = ConsoleHelper.ReadInt(
                "Введите максимальное значение координаты",
                validator: v => v >= min,
                validationError: $"Максимальное значение должно быть не меньше {min}");


            var coordinates = new[]
            {
                new { X = Random.Shared.Next(min, max + 1), Y = Random.Shared.Next(min, max + 1) },
                new { X = Random.Shared.Next(min, max + 1), Y = Random.Shared.Next(min, max + 1) },
                new { X = Random.Shared.Next(min, max + 1), Y = Random.Shared.Next(min, max + 1) },
                new { X = Random.Shared.Next(min, max + 1), Y = Random.Shared.Next(min, max + 1) },
                new { X = Random.Shared.Next(min, max + 1), Y = Random.Shared.Next(min, max + 1) }
            };

            Console.WriteLine("\nСгенерированные точки:");
            for (int i = 0; i < coordinates.Length; i++)
            {
                Console.WriteLine($"Точка {i + 1}: X = {coordinates[i].X}, Y = {coordinates[i].Y}");
            }
        }

        /// <summary>
        /// Задание 4.1: демонстрация работы класса <see cref="Cat"/> и подсчёта мяуканий через декоратор 
        /// <see cref="MeowCounterDecorator{T}"/>.
        /// </summary>
        static void Task4_1()
        {
            Console.WriteLine("\n--- Задание 4: Кот ---");

            Cat barsik = new Cat("Барсик");
            var decoratedBarsik = new MeowCounterDecorator<Cat>(barsik);

            Console.WriteLine(decoratedBarsik);
            decoratedBarsik.Meow();
            decoratedBarsik.Meow(3);
            Console.WriteLine($"Всего мяуканий (по счётчику декоратора): {decoratedBarsik.MeowCount}");

            Console.WriteLine("\n--- Проверка с пользовательским вводом ---");
            string customName = ConsoleHelper.ReadString("Введите имя нового кота", defaultValue: "Мурзик");
            int repeatCount = ConsoleHelper.ReadInt(
                "Сколько раз кот должен помяукать (N)",
                defaultValue: 2,
                validator: n => n >= 1 && n <= 100,
                validationError: "Количество мяуканий должно быть целым числом от 1 до 100.");

            var customCatDecorator = new MeowCounterDecorator<Cat>(new Cat(customName));
            Console.WriteLine(customCatDecorator);
            customCatDecorator.Meow();
            customCatDecorator.Meow(repeatCount);
            Console.WriteLine($"Всего мяуканий для \"{customName}\": {customCatDecorator.MeowCount}");
        }

        /// <summary>
        /// Вызывает метод <see cref="IMeowable.meow"/> у каждого объекта в переданной коллекции.
        /// </summary>
        /// <param name="meowables">Набор объектов, реализующих интерфейс <see cref="IMeowable"/>.</param>
        /// <exception cref="ArgumentNullException">Выбрасывается, если коллекция <paramref name="meowables"/> равна 
        /// <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException">Выбрасывается, если один из элементов коллекции равен 
        /// <see langword="null"/>.</exception>
        static void MakeAllMeow(IEnumerable<IMeowable> meowables)
        {
            ArgumentNullException.ThrowIfNull(meowables);

            foreach (IMeowable item in meowables)
            {
                if (item is null)
                {
                    throw new ArgumentException("Коллекция содержит пустой элемент (null).", nameof(meowables));
                }

                item.meow();
            }
        }

        /// <summary>
        /// Перегрузка метода <see cref="MakeAllMeow(IEnumerable{IMeowable})"/> для передачи одного или нескольких 
        /// мяукающих объектов напрямую.
        /// </summary>
        /// <param name="meowables">Массив объектов, реализующих интерфейс <see cref="IMeowable"/>.</param>
        static void MakeAllMeow(params IMeowable[] meowables) => MakeAllMeow((IEnumerable<IMeowable>)meowables);

        /// <summary>
        /// Задание 4.2: тестирование полиморфного вызова <see cref="MakeAllMeow(IEnumerable{IMeowable})"/> 
        /// на нескольких котах и объектах <see cref="RobotCat"/>.
        /// </summary>
        static void Task4_2()
        {
            Console.WriteLine("\n--- Задание 4.2: Интерфейс Мяуканье ---");

            var trackedBarsik = new MeowCounterDecorator<Cat>(new Cat("Барсик"));
            var trackedRobot = new MeowCounterDecorator<RobotCat>(new RobotCat("RX-78"));

            var presetGroup = new List<IMeowable>
            {
                trackedBarsik,
                new Cat("Мурзик"),
                new Cat("Рыжик"),
                trackedRobot,
                new RobotCat("NekoBot-2000")
            };

            Console.WriteLine("Вызов MakeAllMeow для готового набора объектов:");
            MakeAllMeow(presetGroup);
            Console.WriteLine($"Счётчик декоратора для Барсика: {trackedBarsik.MeowCount}");
            Console.WriteLine($"Счётчик декоратора для RX-78:   {trackedRobot.MeowCount}");

            Console.WriteLine("\n--- Добавление своих объектов в общий список ---");
            int catsCount = ConsoleHelper.ReadInt(
                "Сколько котов добавить",
                defaultValue: 1,
                validator: n => n >= 0 && n <= 20,
                validationError: "Введите целое число от 0 до 20.");

            int robotsCount = ConsoleHelper.ReadInt(
                "Сколько робокотов добавить",
                defaultValue: 1,
                validator: n => n >= 0 && n <= 20,
                validationError: "Введите целое число от 0 до 20.");

            var userGroup = new List<IMeowable>(catsCount + robotsCount);

            for (int i = 0; i < catsCount; i++)
            {
                string catName = ConsoleHelper.ReadString($"Введите имя кота [{i + 1}]");
                userGroup.Add(new Cat(catName));
            }

            for (int i = 0; i < robotsCount; i++)
            {
                string modelName = ConsoleHelper.ReadString($"Введите модель робокота [{i + 1}]");
                userGroup.Add(new RobotCat(modelName));
            }

            if (userGroup.Count == 0)
            {
                Console.WriteLine("Список пуст — некому мяукать.");
                return;
            }

            Console.WriteLine("\nРезультат вызова MakeAllMeow для введённых объектов:");
            MakeAllMeow(userGroup);
        }

        /// <summary>
        /// Задание 4.3: подсчёт количества мяуканий кота после завершения работы метода 
        /// <see cref="MakeAllMeow(IMeowable[])"/>.
        /// </summary>
        static void Task4_3()
        {
            Console.WriteLine("\n--- Задание 4.3: Количество мяуканий ---");

            // Создаём кота и оборачиваем в шаблонный декоратор, реализующий IMeowable
            var m = new MeowCounterDecorator<Cat>(new Cat("Барсик"));

            // Передаём ссылку на обёрнутого кота в метод из предыдущего задания
            for (int i = 0; i < 5; i++)
            {
                MakeAllMeow(m);
            }

            // Вывод: кот мяукал 5 раз
            Console.WriteLine($"кот мяукал {m.MeowCount} {GetTimesWord(m.MeowCount)}");

            Console.WriteLine("\n--- Проверка с пользовательским вводом ---");
            string catName = ConsoleHelper.ReadString("Введите имя кота", defaultValue: "Мурзик");
            int callsCount = ConsoleHelper.ReadInt(
                "Сколько раз вызвать метод MakeAllMeow для кота",
                defaultValue: 3,
                validator: n => n >= 1 && n <= 100,
                validationError: "Количество вызовов должно быть целым числом от 1 до 100.");

            var customCat = new MeowCounterDecorator<Cat>(new Cat(catName));

            for (int i = 0; i < callsCount; i++)
            {
                MakeAllMeow(customCat);
            }

            Console.WriteLine($"кот ({customCat.Meowable.Name}) мяукал {customCat.MeowCount} " +
                $"{GetTimesWord(customCat.MeowCount)}");
        }

        /// <summary>
        /// Возвращает правильную форму слова «раз» в зависимости от переданного числительного.
        /// </summary>
        /// <param name="count">Количественное числительное.</param>
        /// <returns>Слово «раз» или «раза», согласованное с числом <paramref name="count"/>.</returns>
        static string GetTimesWord(int count)
        {
            int mod100 = count % 100;
            if (mod100 >= 11 && mod100 <= 14)
            {
                return "раз";
            }

            return (count % 10) switch
            {
                2 or 3 or 4 => "раза",
                _ => "раз"
            };
        }
    }
}