namespace CsharpLab6
{
    /// <summary>
    /// Предоставляет расширяющие методы для работы со строками.
    /// </summary>
    public static class StringExtensions
    {
        /// <summary>
        /// Проверяет, является ли строка палиндромом (читается одинаково слева направо и справа налево),
        /// без использования встроенных методов обработки строк.
        /// </summary>
        /// <param name="str">Проверяемая строка.</param>
        /// <param name="ignoreCase">Если <see langword="true"/>, регистр символов при сравнении игнорируется.</param>
        /// <param name="ignoreSpaces">Если <see langword="true"/>, пробелы при сравнении пропускаются.</param>
        /// <returns><see langword="true"/>, если строка является палиндромом; иначе — <see langword="false"/>.
        /// </returns>
        /// <exception cref="ArgumentNullException">Выбрасывается, если строка <paramref name="str"/> равна 
        /// <see langword="null"/>.</exception>
        public static bool IsPalindrome(this string str, bool ignoreCase = true, bool ignoreSpaces = true)
        {
            if (str is null)
            {
                throw new ArgumentNullException(nameof(str));
            }

            int left = 0;
            int right = str.Length - 1;

            while (left < right)
            {
                if (ignoreSpaces)
                {
                    while (left < right && str[left] == ' ')
                    {
                        left++;
                    }

                    while (left < right && str[right] == ' ')
                    {
                        right--;
                    }
                }

                char leftChar = ignoreCase ? ToLowerManual(str[left]) : str[left];
                char rightChar = ignoreCase ? ToLowerManual(str[right]) : str[right];

                if (leftChar != rightChar)
                {
                    return false;
                }

                left++;
                right--;
            }

            return true;
        }

        /// <summary>
        /// Переводит заглавную букву латинского или русского алфавита в строчную по смещению кодов символов.
        /// </summary>
        /// <param name="c">Исходный символ.</param>
        /// <returns>Символ в нижнем регистре, если <paramref name="c"/> является заглавной буквой; иначе — 
        /// исходный символ.</returns>
        private static char ToLowerManual(char c)
        {
            if (c >= 'A' && c <= 'Z')
            {
                return (char)(c + ('a' - 'A'));
            }

            if (c >= 'А' && c <= 'Я')
            {
                return (char)(c + ('а' - 'А'));
            }

            if (c == 'Ё')
            {
                return 'ё';
            }

            return c;
        }
    }
}