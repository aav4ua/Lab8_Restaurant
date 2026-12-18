using Restaurant.BLL.Exceptions;
using Restaurant.BLL.Services;

namespace Restaurant.PL.Menus
{
    /// <summary>Базове консольне меню</summary>
    public abstract class MenuBase
    {
        private readonly List<KeyValuePair<string, Action>> _items = new List<KeyValuePair<string, Action>>();

        protected MenuBase(RestaurantManager manager, string title)
        {
            Manager = manager ?? throw new ArgumentNullException(nameof(manager));
            Title = title;
        }

        protected RestaurantManager Manager { get; }

        protected string Title { get; }

        protected virtual string ExitText => "Назад";

        public void Run()
        {
            while (true)
            {
                ConsolePrinter.Header(Title);
                for (int i = 0; i < _items.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {_items[i].Key}");
                }

                Console.WriteLine($"0. {ExitText}");
                int choice = ConsoleInput.ReadInt("Ваш вибір: ");
                if (choice == 0)
                {
                    return;
                }

                if (choice < 1 || choice > _items.Count)
                {
                    ConsolePrinter.Error("Немає такого пункту меню.");
                    continue;
                }

                Execute(_items[choice - 1].Value);
            }
        }

        protected void AddItem(string text, Action action)
        {
            _items.Add(new KeyValuePair<string, Action>(text, action));
        }

        private static void Execute(Action action)
        {
            try
            {
                action();
            }
            catch (RestaurantException exception)
            {
                ConsolePrinter.Error(exception.Message);
            }
            catch (IOException exception)
            {
                ConsolePrinter.Error($"Помилка роботи з файлом: {exception.Message}");
            }
        }
    }
}
