using System.Text;

namespace CsharpLab6
{
    internal class Program
    {
        private static readonly Calculator _calculator = new();

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            var menu = new LabMenu();
            menu.Add("1.1", "Калькулятор: базовый делегат MathOperation", Task1_1);
            menu.Add("1.2", "Калькулятор: делегат как параметр (Calculate)", Task1_2);

            menu.Run();
        }

        /// <summary>
        ///     Задание 1.1: создание и вызов экземпляров делегата MathOperation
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
        /// Задание 1.2: передача методов в Calculate через делегат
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

        static int Calculate(int a, int b, MathOperation op)
        {
            return _calculator.Calculate(a, b, op);
        }
    }
}