namespace CsharpLab6
{
    /// <summary>
    /// Предоставляет расширяющие методы для работы со списками целочисленных значений.
    /// </summary>
    public static class ListExtensions
    {
        /// <summary>
        /// Вычисляет сумму всех чётных чисел в списке с контролем переполнения.
        /// </summary>
        /// <param name="numbers">Исходный список целых чисел.</param>
        /// <returns>Сумма чётных элементов списка <paramref name="numbers"/>.</returns>
        /// <exception cref="ArgumentNullException">Выбрасывается, если список <paramref name="numbers"/> равен 
        /// <see langword="null"/>.</exception>
        /// <exception cref="OverflowException">Выбрасывается, если сумма чётных чисел выходит за пределы диапазона типа
        /// <see cref="int"/>.</exception>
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