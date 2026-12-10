namespace CsharpLab6
{
    /// <summary>
    /// Представляет кота, способного отзываться в текстовой форме и мяукать заданное количество раз.
    /// </summary>
    public class Cat : IMeowable
    {
        /// <summary>
        /// Получает имя кота.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="Cat"/> с указанным именем.
        /// </summary>
        /// <param name="name">Имя кота.</param>
        /// <exception cref="ArgumentException">
        /// Выбрасывается, если <paramref name="name"/> является <see langword="null"/>, пустой строкой или 
        /// состоит только из пробелов.
        /// </exception>
        public Cat(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Имя кота не может быть пустым.", nameof(name));
            }

            Name = name.Trim();
        }

        /// <summary>
        /// Возвращает строковое представление кота в формате «кот: Имя».
        /// </summary>
        /// <returns>Строка вида <c>кот: {Name}</c>.</returns>
        public override string ToString() => $"кот: {Name}";

        /// <summary>
        /// Выводит в консоль одиночное мяуканье кота в соответствии с контрактом <see cref="IMeowable"/>.
        /// </summary>
        public void meow()
        {
            Console.WriteLine($"{Name}: мяу!");
        }

        /// <summary>
        /// Выводит в консоль одиночное мяуканье кота.
        /// </summary>
        public void Meow() => meow();

        /// <summary>
        /// Выводит в консоль серию из <paramref name="n"/> мяуканий кота, разделённых дефисом.
        /// </summary>
        /// <param name="n">Количество мяуканий (должно быть не меньше 1).</param>
        /// <exception cref="ArgumentOutOfRangeException">Выбрасывается, если <paramref name="n"/> меньше 1.</exception>
        public void Meow(int n)
        {
            if (n < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(n), "Количество мяуканий должно быть не меньше 1.");
            }

            string meows = string.Join("-", Enumerable.Repeat("мяу", n));
            Console.WriteLine($"{Name}: {meows}!");
        }
    }
}