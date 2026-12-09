namespace CsharpLab6
{
    public class RobotCat : IMeowable
    {
        public string Model { get; }

        public RobotCat(string model)
        {
            if (string.IsNullOrWhiteSpace(model))
            {
                throw new ArgumentException("Модель робокота не может быть пустой.", nameof(model));
            }

            Model = model.Trim();
        }

        public override string ToString() => $"робокот: {Model}";

        public void meow()
        {
            Console.WriteLine($"Робокот {Model}: бип-мяу!");
        }
    }
}