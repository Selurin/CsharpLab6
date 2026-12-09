namespace CsharpLab6
{
    public static class ListExtensions
    {
        public static int SumEven(this List<int> numbers)
        {
            ArgumentNullException.ThrowIfNull(numbers);

            int sum = 0;
            checked
            {
                foreach (int number in numbers)
                {
                    if (number % 2 == 0)
                    {
                        sum += number;
                    }
                }
            }

            return sum;
        }
    }
}