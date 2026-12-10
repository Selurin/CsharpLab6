namespace CsharpLab6
{
    /// <summary>
    /// Обобщённый класс-декоратор, подсчитывающий количество мяуканий обёрнутого объекта типа <typeparamref name="T"/>.
    /// </summary>
    /// <typeparam name="T">Тип мяукающего объекта, реализующий интерфейс <see cref="IMeowable"/>.</typeparam>
    public class MeowCounterDecorator<T> : IMeowable where T : IMeowable
    {
        private readonly T _meowable;

        /// <summary>
        /// Получает исходный декорируемый объект.
        /// </summary>
        public T Meowable => _meowable;

        /// <summary>
        /// Получает общее количество выполненных мяуканий.
        /// </summary>
        public int MeowCount { get; private set; }

        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="MeowCounterDecorator{T}"/> для указанного объекта.
        /// </summary>
        /// <param name="meowable">Объект, вызовы мяуканья которого необходимо подсчитывать.</param>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="meowable"/> равен 
        /// <see langword="null"/>.</exception>
        public MeowCounterDecorator(T meowable)
        {
            ArgumentNullException.ThrowIfNull(meowable);
            _meowable = meowable;
        }

        /// <summary>
        /// Увеличивает счётчик мяуканий на 1 и делегирует одиночное мяуканье обёрнутому объекту.
        /// </summary>
        public void meow()
        {
            MeowCount++;
            _meowable.meow();
        }

        /// <summary>
        /// Увеличивает счётчик мяуканий на 1 и выполняет одиночное мяуканье.
        /// </summary>
        public void Meow() => meow();

        /// <summary>
        /// Увеличивает счётчик на <paramref name="n"/> и вызывает серию из <paramref name="n"/> мяуканий у 
        /// обёрнутого объекта.
        /// </summary>
        /// <param name="n">Количество мяуканий (должно быть не меньше 1).</param>
        /// <exception cref="ArgumentOutOfRangeException">Выбрасывается, если <paramref name="n"/> меньше 1.</exception>
        public void Meow(int n)
        {
            if (n < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(n), "Количество мяуканий должно быть не меньше 1.");
            }

            MeowCount += n;

            if (_meowable is Cat cat)
            {
                cat.Meow(n);
            }
            else
            {
                for (int i = 0; i < n; i++)
                {
                    _meowable.meow();
                }
            }
        }

        /// <summary>
        /// Возвращает строковое представление обёрнутого объекта.
        /// </summary>
        /// <returns>Строка, возвращаемая методом <see cref="object.ToString"/> исходного объекта, или пустая строка.
        /// </returns>
        public override string ToString() => _meowable.ToString() ?? string.Empty;
    }
}