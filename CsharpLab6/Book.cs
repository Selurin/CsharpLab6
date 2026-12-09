namespace CsharpLab6
{
    /// <summary>
    /// Представляет модель книги с названием, автором и годом издания.
    /// </summary>
    public class Book
    {
        /// <summary>
        /// Получает или задаёт название книги.
        /// </summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Получает или задаёт автора книги.
        /// </summary>
        public string Author { get; set; } = string.Empty;

        /// <summary>
        /// Получает или задаёт год издания книги.
        /// </summary>
        public int Year { get; set; }
    }
}