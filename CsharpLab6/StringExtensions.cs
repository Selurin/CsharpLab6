namespace CsharpLab6
{
    public static class StringExtensions
    {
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