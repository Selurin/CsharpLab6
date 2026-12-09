namespace CsharpLab6
{
    public class MeowCounterDecorator<T> : IMeowable where T : IMeowable
    {
        private readonly T _meowable;

        public T Meowable => _meowable;

        public int MeowCount { get; private set; }

        public MeowCounterDecorator(T meowable)
        {
            ArgumentNullException.ThrowIfNull(meowable);
            _meowable = meowable;
        }

        public void meow()
        {
            MeowCount++;
            _meowable.meow();
        }

        public void Meow() => meow();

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

        public override string ToString() => _meowable.ToString() ?? string.Empty;
    }
}