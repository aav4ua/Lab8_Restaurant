using Restaurant.BLL.Exceptions;
using Restaurant.BLL.Services;

namespace Restaurant.PL.Menus
{
    /// <summary>
    /// Базовий клас консольного меню з пунктами та циклом обробки вибору.
    /// </summary>
    public abstract class MenuBase
    {
        private readonly List<KeyValuePair<string, Action>> _items = new List<KeyValuePair<string, Action>>();

        /// <summary>
        /// Створює меню з доступом до бізнес-логіки.
        /// </summary>
        /// <param name="manager">Менеджер сервісів ресторану.</param>
        /// <param name="title">Заголовок меню.</param>
        protected MenuBase(RestaurantManager manager, string title)
        {
            Manager = manager ?? throw new ArgumentNullException(nameof(manager));
            Title = title;
        }

        /// <summary>
        /// Менеджер сервісів ресторану.
        /// </summary>
        protected RestaurantManager Manager { get; }

        /// <summary>
        /// Заголовок меню.
        /// </summary>
        protected string Title { get; }

        /// <summary>
        /// Текст пункту виходу з меню.
        /// </summary>
        protected virtual string ExitText => "Назад";

        /// <summary>
        /// Показує меню та обробляє вибір, доки користувач не вибере вихід.
        /// </summary>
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

        /// <summary>
        /// Додає пункт меню.
        /// </summary>
        /// <param name="text">Текст пункту.</param>
        /// <param name="action">Дія, що виконується при виборі.</param>
        protected void AddItem(string text, Action action)
        {
            _items.Add(new KeyValuePair<string, Action>(text, action));
        }

        /// <summary>
        /// Виконує дію та виводить помилки бізнес-логіки без аварійного завершення.
        /// </summary>
        /// <param name="action">Дія для виконання.</param>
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
