namespace CsharpLab6
{
    public class LabMenu
    {
        private readonly Dictionary<string, (string Description, Action Task)> _tasks = new();

        public void Add(string number, string description, Action task)
        {
            _tasks[number] = (description, task);
        }

        public void Run()
        {
            string choice;
            do
            {
                PrintMenu();
                Console.Write("Введите номер задачи (например, 1.3 или 13) или 0 для выхода: ");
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