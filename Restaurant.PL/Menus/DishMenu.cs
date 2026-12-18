using Restaurant.BLL.Models;
using Restaurant.BLL.Services;

namespace Restaurant.PL.Menus
{
    /// <summary>Меню керування стравами</summary>
    public class DishMenu : MenuBase
    {
        public DishMenu(RestaurantManager manager) : base(manager, "Страви (меню ресторану)")
        {
            AddItem("Переглянути меню", ShowAll);
            AddItem("Інформація про страву", ShowDetails);
            AddItem("Додати страву", Add);
            AddItem("Змінити страву", Edit);
            AddItem("Видалити страву", Remove);
        }

        private void ShowAll()
        {
            ConsolePrinter.PrintDishes(Manager.Dishes.GetAll());
        }

        private void ShowDetails()
        {
            int id = ConsoleInput.ReadInt("Id страви: ");
            ConsolePrinter.PrintDishDetails(Manager.Dishes.GetById(id));
        }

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

        private void Edit()
        {
            int id = ConsoleInput.ReadInt("Id страви: ");
            ConsolePrinter.PrintDishDetails(Manager.Dishes.GetById(id));
            new DishEditMenu(Manager, id).Run();
        }

        private void Remove()
        {
            int id = ConsoleInput.ReadInt("Id страви: ");
            Manager.Dishes.Remove(id);
            ConsolePrinter.Success("Страву видалено з меню.");
        }
    }

    /// <summary>Підменю зміни конкретної страви</summary>
    public class DishEditMenu : MenuBase
    {
        private readonly int _dishId;

        public DishEditMenu(RestaurantManager manager, int dishId) : base(manager, $"Зміна страви #{dishId}")
        {
            _dishId = dishId;
            AddItem("Додати інгредієнт", AddIngredient);
            AddItem("Видалити інгредієнт", RemoveIngredient);
            AddItem("Змінити назву", Rename);
            AddItem("Змінити ціну", ChangePrice);
            AddItem("Змінити час приготування", ChangeCookingTime);
        }

        private void AddIngredient()
        {
            ConsolePrinter.PrintIngredients(Manager.Ingredients.GetAll());
            int ingredientId = ConsoleInput.ReadInt("Id інгредієнта: ");
            Done(Manager.Dishes.AddIngredient(_dishId, ingredientId));
        }

        private void RemoveIngredient()
        {
            int ingredientId = ConsoleInput.ReadInt("Id інгредієнта: ");
            Done(Manager.Dishes.RemoveIngredient(_dishId, ingredientId));
        }

        private void Rename()
        {
            Done(Manager.Dishes.Rename(_dishId, ConsoleInput.ReadString("Нова назва: ")));
        }

        private void ChangePrice()
        {
            Done(Manager.Dishes.ChangePrice(_dishId, ConsoleInput.ReadDecimal("Нова ціна, грн: ")));
        }

        private void ChangeCookingTime()
        {
            Done(Manager.Dishes.ChangeCookingTime(_dishId, ConsoleInput.ReadInt("Новий час, хв: ")));
        }

        private static void Done(DishModel dish)
        {
            ConsolePrinter.Success("Зміни збережено.");
            ConsolePrinter.PrintDishDetails(dish);
        }
    }
}
