using Restaurant.BLL.Models;
using Restaurant.BLL.Services;

namespace Restaurant.PL.Menus
{
    /// <summary>
    /// Меню керування стравами.
    /// </summary>
    public class DishMenu : MenuBase
    {
        /// <summary>
        /// Створює меню страв.
        /// </summary>
        /// <param name="manager">Менеджер сервісів ресторану.</param>
        public DishMenu(RestaurantManager manager) : base(manager, "Страви (меню ресторану)")
        {
            AddItem("Переглянути меню", ShowAll);
            AddItem("Інформація про страву", ShowDetails);
            AddItem("Додати страву", Add);
            AddItem("Змінити страву", Edit);
            AddItem("Видалити страву", Remove);
        }

        /// <summary>
        /// Виводить усе меню.
        /// </summary>
        private void ShowAll()
        {
            ConsolePrinter.PrintDishes(Manager.Dishes.GetAll());
        }

        /// <summary>
        /// Виводить інформацію про конкретну страву.
        /// </summary>
        private void ShowDetails()
        {
            int id = ConsoleInput.ReadInt("Id страви: ");
            ConsolePrinter.PrintDishDetails(Manager.Dishes.GetById(id));
        }

        /// <summary>
        /// Додає страву за даними користувача.
        /// </summary>
        private void Add()
        {
            string name = ConsoleInput.ReadString("Назва: ");
            decimal price = ConsoleInput.ReadDecimal("Ціна, грн: ");
            int cookingTime = ConsoleInput.ReadInt("Час приготування, хв: ");
            ConsolePrinter.PrintIngredients(Manager.Ingredients.GetAll());
            List<int> ingredientIds = ConsoleInput.ReadIntList("Id інгредієнтів через пробіл: ");
            DishModel dish = Manager.Dishes.Add(name, price, cookingTime, ingredientIds);
            ConsolePrinter.Success("Страву додано:");
            ConsolePrinter.PrintDishDetails(dish);
        }

        /// <summary>
        /// Відкриває підменю зміни страви.
        /// </summary>
        private void Edit()
        {
            int id = ConsoleInput.ReadInt("Id страви: ");
            ConsolePrinter.PrintDishDetails(Manager.Dishes.GetById(id));
            new DishEditMenu(Manager, id).Run();
        }

        /// <summary>
        /// Видаляє страву.
        /// </summary>
        private void Remove()
        {
            int id = ConsoleInput.ReadInt("Id страви: ");
            Manager.Dishes.Remove(id);
            ConsolePrinter.Success("Страву видалено з меню.");
        }
    }

    /// <summary>
    /// Підменю зміни конкретної страви.
    /// </summary>
    public class DishEditMenu : MenuBase
    {
        private readonly int _dishId;

        /// <summary>
        /// Створює підменю для заданої страви.
        /// </summary>
        /// <param name="manager">Менеджер сервісів ресторану.</param>
        /// <param name="dishId">Ідентифікатор страви.</param>
        public DishEditMenu(RestaurantManager manager, int dishId) : base(manager, $"Зміна страви #{dishId}")
        {
            _dishId = dishId;
            AddItem("Додати інгредієнт", AddIngredient);
            AddItem("Видалити інгредієнт", RemoveIngredient);
            AddItem("Змінити назву", Rename);
            AddItem("Змінити ціну", ChangePrice);
            AddItem("Змінити час приготування", ChangeCookingTime);
        }

        /// <summary>
        /// Додає інгредієнт до страви.
        /// </summary>
        private void AddIngredient()
        {
            ConsolePrinter.PrintIngredients(Manager.Ingredients.GetAll());
            int ingredientId = ConsoleInput.ReadInt("Id інгредієнта: ");
            Done(Manager.Dishes.AddIngredient(_dishId, ingredientId));
        }

        /// <summary>
        /// Видаляє інгредієнт зі страви.
        /// </summary>
        private void RemoveIngredient()
        {
            int ingredientId = ConsoleInput.ReadInt("Id інгредієнта: ");
            Done(Manager.Dishes.RemoveIngredient(_dishId, ingredientId));
        }

        /// <summary>
        /// Змінює назву страви.
        /// </summary>
        private void Rename()
        {
            Done(Manager.Dishes.Rename(_dishId, ConsoleInput.ReadString("Нова назва: ")));
        }

        /// <summary>
        /// Змінює ціну страви.
        /// </summary>
        private void ChangePrice()
        {
            Done(Manager.Dishes.ChangePrice(_dishId, ConsoleInput.ReadDecimal("Нова ціна, грн: ")));
        }

        /// <summary>
        /// Змінює час приготування страви.
        /// </summary>
        private void ChangeCookingTime()
        {
            Done(Manager.Dishes.ChangeCookingTime(_dishId, ConsoleInput.ReadInt("Новий час, хв: ")));
        }

        /// <summary>
        /// Повідомляє про успішну зміну та показує актуальні дані.
        /// </summary>
        /// <param name="dish">Змінена страва.</param>
        private static void Done(DishModel dish)
        {
            ConsolePrinter.Success("Зміни збережено.");
            ConsolePrinter.PrintDishDetails(dish);
        }
    }
}
