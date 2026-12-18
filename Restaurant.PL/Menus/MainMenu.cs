using Restaurant.BLL.Services;

namespace Restaurant.PL.Menus
{
    /// <summary>
    /// Головне меню застосунку.
    /// </summary>
    public class MainMenu : MenuBase
    {
        /// <summary>
        /// Створює головне меню.
        /// </summary>
        /// <param name="manager">Менеджер сервісів ресторану.</param>
        public MainMenu(RestaurantManager manager) : base(manager, "РЕСТОРАН: меню та замовлення")
        {
            AddItem("Інгредієнти", () => new IngredientMenu(Manager).Run());
            AddItem("Страви (меню)", () => new DishMenu(Manager).Run());
            AddItem("Замовлення", () => new OrderMenu(Manager).Run());
            AddItem("Пошук", () => new SearchMenu(Manager).Run());
        }

        /// <inheritdoc/>
        protected override string ExitText => "Вихід";
    }
}
