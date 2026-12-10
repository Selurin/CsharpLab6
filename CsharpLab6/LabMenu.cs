namespace CsharpLab6
{
    /// <summary>
    /// Управляет консольным меню лабораторной работы: хранит список задач и запускает цикл выбора.
    /// </summary>
    public class LabMenu
    {
        /// <summary>
        /// Словарь зарегистрированных задач, где ключ — номер задачи, а значение — кортеж из описания и делегата действия.
        /// </summary>
        private readonly Dictionary<string, (string Description, Action Task)> _tasks = new();

        /// <summary>
        /// Регистрирует новую задачу в меню.
        /// </summary>
        /// <param name="number">Номер задачи (например, <c>"1.1"</c>).</param>
        /// <param name="description">Текстовое описание задачи, отображаемое в меню.</param>
        /// <param name="task">Делегат метода, выполняющего задачу.</param>
        public void Add(string number, string description, Action task)
        {
            _tasks[number] = (description, task);
        }

        /// <summary>
        /// Запускает основной цикл отображения меню, чтения выбора пользователя и вызова соответствующей задачи.
        /// </summary>
        public void Run()
        {
            string choice;
            do
            {
                PrintMenu();
                Console.Write("Введите номер задачи (например, 1.1 или 11) или 0 для выхода: ");
                choice = Console.ReadLine()?.Trim() ?? "";

                if (choice == "0")
                {
                    Console.WriteLine("До свидания!");
                    break;
                }

                var matchedKey = _tasks.Keys.FirstOrDefault(k =>
                    k == choice || k.Replace(".", "") == choice);

                if (matchedKey != null)
                {
                    _tasks[matchedKey].Task.Invoke();
                }
                else
                {
                    Console.WriteLine("Неверный выбор! Введите корректный номер задачи");
                }

            } while (choice != "0");
        }

        /// <summary>
        /// Выводит в консоль список всех зарегистрированных задач и пункт выхода.
        /// </summary>
        private void PrintMenu()
        {
            Console.WriteLine("\n--- Меню задач ---");
            foreach (var (number, info) in _tasks)
            {
                Console.WriteLine($"{number} - {info.Description}");
            }
            Console.WriteLine("0 - Выход");
            Console.WriteLine("------------------");
        }
    }
}