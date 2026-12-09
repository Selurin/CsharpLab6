namespace CsharpLab6
{
    public class Cat : IMeowable
    {
        public string Name { get; }

        public Cat(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Имя кота не может быть пустым.", nameof(name));
            }

            Name = name.Trim();
        }

        public override string ToString() => $"кот: {Name}";

        public void meow()
        {
            Console.WriteLine($"{Name}: мяу!");
        }

        public void Meow() => meow();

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