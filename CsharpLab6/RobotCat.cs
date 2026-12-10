namespace CsharpLab6
{
    /// <summary>
    /// Представляет механического робокота, реализующего интерфейс мяуканья <see cref="IMeowable"/>.
    /// </summary>
    public class RobotCat : IMeowable
    {
        /// <summary>
        /// Получает название модели робокота.
        /// </summary>
        public string Model { get; }

        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="RobotCat"/> с указанным названием модели.
        /// </summary>
        /// <param name="model">Название модели робокота.</param>
        /// <exception cref="ArgumentException">
        /// Выбрасывается, если <paramref name="model"/> является <see langword="null"/>, пустой строкой или состоит 
        /// только из пробелов.
        /// </exception>
        public RobotCat(string model)
        {
            if (string.IsNullOrWhiteSpace(model))
            {
                throw new ArgumentException("Модель робокота не может быть пустой.", nameof(model));
            }

            Model = model.Trim();
        }

        /// <summary>
        /// Возвращает строковое представление робокота в формате «робокот: Модель».
        /// </summary>
        /// <returns>Строка вида <c>робокот: {Model}</c>.</returns>
        public override string ToString() => $"робокот: {Model}";

        /// <summary>
        /// Выводит в консоль электронное мяуканье робокота в соответствии с контрактом <see cref="IMeowable"/>.
        /// </summary>
        public void meow()
        {
            Console.WriteLine($"Робокот {Model}: бип-мяу!");
        }
    }
}