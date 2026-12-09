using System.Globalization;

namespace CsharpLab6
{
    public static class ConsoleHelper
    {
        // Универсальный метод для любых чисел, дат, bool и т.д.
        public static T Read<T>(
            string prompt,
            string errorMessage = "Неверный формат данных. Попробуйте ещё раз.",
            T? defaultValue = null,
            Func<T, bool>? validator = null,
            string validationError = "Значение не соответствует условиям.")
            where T : struct, IParsable<T>
        {
            while (true)
            {
                Console.Write(defaultValue.HasValue
                    ? $"{prompt} (Enter — {defaultValue.Value}): "
                    : $"{prompt}: ");

                string input = Console.ReadLine()?.Trim() ?? string.Empty;

                // Если нажали Enter и передано значение по умолчанию
                if (string.IsNullOrWhiteSpace(input) && defaultValue.HasValue)
                {
                    return defaultValue.Value;
                }

                // Парсим в нужный тип T
                if (T.TryParse(input, CultureInfo.CurrentCulture, out T result))
                {
                    // Если задано дополнительное условие (например, x => x > 0), проверяем его
                    if (validator != null && !validator(result))
                    {
                        Console.WriteLine(validationError);
                        continue;
                    }

                    return result;
                }

                Console.WriteLine(errorMessage);
            }
        }

        // Короткие обёртки для самых частых типов
        public static int ReadInt(
            string prompt,
            int? defaultValue = null,
            Func<int, bool>? validator = null,
            string validationError = "Число не подходит по условию.") =>
            Read(prompt, "Неверное значение! Ожидалось целое число.", defaultValue, validator, validationError);

        public static double ReadDouble(
            string prompt,
            double? defaultValue = null,
            Func<double, bool>? validator = null,
            string validationError = "Число не подходит по условию.") =>
            Read(prompt, "Неверное значение! Ожидалось дробное число.", defaultValue, validator, validationError);

        public static DateOnly ReadDate(
            string prompt,
            DateOnly? defaultValue = null,
            Func<DateOnly, bool>? validator = null,
            string validationError = "Дата не подходит по условию.") =>
            Read(prompt, "Неверное значение! Ожидалась дата в формате дд.мм.гггг.", defaultValue, validator, validationError);

        // Отдельный метод для строк (так как string — ссылочный тип)
        public static string ReadString(string prompt, string? defaultValue = null, bool allowEmpty = false)
        {
            while (true)
            {
                Console.Write(defaultValue != null
                    ? $"{prompt} (Enter — {defaultValue}): "
                    : $"{prompt}: ");

                string input = Console.ReadLine()?.Trim() ?? string.Empty;

                if (string.IsNullOrWhiteSpace(input))
                {
                    if (defaultValue != null) return defaultValue;
                    if (allowEmpty) return string.Empty;

                    Console.WriteLine("Строка не может быть пустой!");
                    continue;
                }

                return input;
            }
        }
    }
}