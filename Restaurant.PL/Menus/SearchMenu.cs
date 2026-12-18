using Restaurant.BLL.Services;

namespace Restaurant.PL.Menus
{
    /// <summary>
    /// Меню пошуку за ключовим словом.
    /// </summary>
    public class SearchMenu : MenuBase
    {
        /// <summary>
        /// Створює меню пошуку.
        /// </summary>
        /// <param name="manager">Менеджер сервісів ресторану.</param>
        public SearchMenu(RestaurantManager manager) : base(manager, "Пошук")
        {
            AddItem("Пошук серед інгредієнтів", SearchIngredients);
            AddItem("Пошук серед замовлень", SearchOrders);
        }

        /// <summary>
        /// Шукає інгредієнти за ключовим словом.
        /// </summary>
        private void SearchIngredients()
        {
            string keyword = ConsoleInput.ReadString("Ключове слово: ");
            ConsolePrinter.PrintIngredients(Manager.Search.SearchIngredients(keyword));
        }

        /// <summary>
        /// Шукає замовлення за ключовим словом (номер, столик або назва страви).
        /// </summary>
        private void SearchOrders()
        {
            string keyword = ConsoleInput.ReadString("Ключове слово (номер, столик або страва): ");
            ConsolePrinter.PrintOrders(Manager.Search.SearchOrders(keyword));
        }
    }
}
