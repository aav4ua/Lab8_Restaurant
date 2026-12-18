using Restaurant.BLL.Services;

namespace Restaurant.PL.Menus
{
    /// <summary>Меню пошуку за ключовим словом</summary>
    public class SearchMenu : MenuBase
    {
        public SearchMenu(RestaurantManager manager) : base(manager, "Пошук")
        {
            AddItem("Пошук серед інгредієнтів", SearchIngredients);
            AddItem("Пошук серед замовлень", SearchOrders);
        }

        private void SearchIngredients()
        {
            string keyword = ConsoleInput.ReadString("Ключове слово: ");
            ConsolePrinter.PrintIngredients(Manager.Search.SearchIngredients(keyword));
        }

        private void SearchOrders()
        {
            string keyword = ConsoleInput.ReadString("Ключове слово (номер, столик або страва): ");
            ConsolePrinter.PrintOrders(Manager.Search.SearchOrders(keyword));
        }
    }
}
