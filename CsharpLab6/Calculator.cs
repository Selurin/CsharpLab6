namespace CsharpLab6
{
    /// <summary>
    /// Представляет метод, выполняющий бинарную арифметическую операцию над двумя целыми числами.
    /// </summary>
    /// <param name="a">Первый операнд.</param>
    /// <param name="b">Второй операнд.</param>
    /// <returns>Целочисленный результат выполнения операции.</returns>
    public delegate int MathOperation(int a, int b);

    /// <summary>
    /// Предоставляет базовые арифметические операции с контролем переполнения и вычисление через делегат.
    /// </summary>
    public class Calculator
    {
        /// <summary>
        /// Вычисляет сумму двух целых чисел с проверкой переполнения.
        /// </summary>
        /// <param name="a">Первое слагаемое.</param>
        /// <param name="b">Второе слагаемое.</param>
        /// <returns>Сумма чисел <paramref name="a"/> и <paramref name="b"/>.</returns>
        /// <exception cref="OverflowException">Выбрасывается, если результат выходит за пределы диапазона типа 
        /// <see cref="int"/>.</exception>
        public int Add(int a, int b) => checked(a + b);

        /// <summary>
        /// Вычисляет разность двух целых чисел с проверкой переполнения.
        /// </summary>
        /// <param name="a">Уменьшаемое.</param>
        /// <param name="b">Вычитаемое.</param>
        /// <returns>Разность чисел <paramref name="a"/> и <paramref name="b"/>.</returns>
        /// <exception cref="OverflowException">Выбрасывается, если результат выходит за пределы диапазона типа 
        /// <see cref="int"/>.</exception>
        public int Subtract(int a, int b) => checked(a - b);

        /// <summary>
        /// Вычисляет произведение двух целых чисел с проверкой переполнения.
        /// </summary>
        /// <param name="a">Первый множитель.</param>
        /// <param name="b">Второй множитель.</param>
        /// <returns>Произведение чисел <paramref name="a"/> и <paramref name="b"/>.</returns>
        /// <exception cref="OverflowException">Выбрасывается, если результат выходит за пределы диапазона типа 
        /// <see cref="int"/>.</exception>
        public int Multiply(int a, int b) => checked(a * b);

        /// <summary>
        /// Выполняет переданную арифметическую операцию над двумя целыми числами.
        /// </summary>
        /// <param name="a">Первый операнд.</param>
        /// <param name="b">Второй операнд.</param>
        /// <param name="op">Делегат операции, применяемой к числам <paramref name="a"/> и <paramref name="b"/>.</param>
        /// <returns>Результат выполнения операции <paramref name="op"/>.</returns>
        /// <exception cref="ArgumentNullException">Выбрасывается, если делегат <paramref name="op"/> равен 
        /// <see langword="null"/>.</exception>
        /// <exception cref="OverflowException">Выбрасывается при переполнении в ходе выполнения операции.</exception>
        public int Calculate(int a, int b, MathOperation op)
        {
            ArgumentNullException.ThrowIfNull(op);
            return op(a, b);
        }
    }
}