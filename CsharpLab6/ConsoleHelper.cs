using System.Globalization;

namespace CsharpLab6
{
    /// <summary>
    /// Предоставляет вспомогательные методы для безопасного чтения и валидации пользовательского ввода из консоли.
    /// </summary>
    public static class ConsoleHelper
    {
        /// <summary>
        /// Считывает из консоли значение типа <typeparamref name="T"/> с поддержкой значения по умолчанию и пользовательской проверки.
        /// </summary>
        /// <typeparam name="T">Значимый тип данных, поддерживающий парсинг через <see cref="IParsable{TSelf}"/>.</typeparam>
        /// <param name="prompt">Текст приглашения ко вводу.</param>
        /// <param name="errorMessage">Сообщение об ошибке при неверном формате введённых данных.</param>
        /// <param name="defaultValue">Значение по умолчанию, возвращаемое при пустом вводе (нажатии Enter).</param>
        /// <param name="validator">Дополнительный предикат для проверки корректности распарсенного значения.</param>
        /// <param name="validationError">Сообщение об ошибке, если значение не прошло проверку <paramref name="validator"/>.</param>
        /// <returns>Корректное значение типа <typeparamref name="T"/>, введённое пользователем или взятое по умолчанию.</returns>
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

        #region Короткие обёртки для самых частых типов
        /// <summary>
        /// Считывает из консоли целое число типа <see cref="int"/> с поддержкой значения по умолчанию и валидации.
        /// </summary>
        /// <param name="prompt">Текст приглашения ко вводу.</param>
        /// <param name="defaultValue">Значение по умолчанию при пустом вводе.</param>
        /// <param name="validator">Дополнительный предикат проверки числа.</param>
        /// <param name="validationError">Сообщение об ошибке при нарушении условия <paramref name="validator"/>.</param>
        /// <returns>Проверенное целое число.</returns>
        public static int ReadInt(
            string prompt,
            int? defaultValue = null,
            Func<int, bool>? validator = null,
            string validationError = "Число не подходит по условию.") =>
            Read(prompt, "Неверное значение! Ожидалось целое число.", defaultValue, validator, validationError);

        /// <summary>
        /// Считывает из консоли число с плавающей точкой типа <see cref="double"/> с поддержкой значения по умолчанию и валидации.
        /// </summary>
        /// <param name="prompt">Текст приглашения ко вводу.</param>
        /// <param name="defaultValue">Значение по умолчанию при пустом вводе.</param>
        /// <param name="validator">Дополнительный предикат проверки числа.</param>
        /// <param name="validationError">Сообщение об ошибке при нарушении условия <paramref name="validator"/>.</param>
        /// <returns>Проверенное вещественное число.</returns>
        public static double ReadDouble(
            string prompt,
            double? defaultValue = null,
            Func<double, bool>? validator = null,
            string validationError = "Число не подходит по условию.") =>
            Read(prompt, "Неверное значение! Ожидалось дробное число.", defaultValue, validator, validationError);

        /// <summary>
        /// Считывает из консоли дату типа <see cref="DateOnly"/> с поддержкой значения по умолчанию и валидации.
        /// </summary>
        /// <param name="prompt">Текст приглашения ко вводу.</param>
        /// <param name="defaultValue">Значение по умолчанию при пустом вводе.</param>
        /// <param name="validator">Дополнительный предикат проверки даты.</param>
        /// <param name="validationError">Сообщение об ошибке при нарушении условия <paramref name="validator"/>.</param>
        /// <returns>Проверенная дата.</returns>
        public static DateOnly ReadDate(
            string prompt,
            DateOnly? defaultValue = null,
            Func<DateOnly, bool>? validator = null,
            string validationError = "Дата не подходит по условию.") =>
            Read(prompt, "Неверное значение! Ожидалась дата в формате дд.мм.гггг.", defaultValue, validator, validationError);
        #endregion

        /// <summary>
        /// Считывает из консоли строку с поддержкой значения по умолчанию и проверкой на пустоту.
        /// </summary>
        /// <param name="prompt">Текст приглашения ко вводу.</param>
        /// <param name="defaultValue">Строка по умолчанию, возвращаемая при пустом вводе.</param>
        /// <param name="allowEmpty">Флаг, разрешающий возврат пустой строки, если не задано <paramref name="defaultValue"/>.</param>
        /// <returns>Введённая пользователем строка или значение по умолчанию.</returns>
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