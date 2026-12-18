using Restaurant.BLL.Models;
using Restaurant.BLL.Services;

namespace Restaurant.PL.Menus
{
    /// <summary>
    /// Меню керування інгредієнтами.
    /// </summary>
    public class IngredientMenu : MenuBase
    {
        /// <summary>
        /// Створює меню інгредієнтів.
        /// </summary>
        /// <param name="manager">Менеджер сервісів ресторану.</param>
        public IngredientMenu(RestaurantManager manager) : base(manager, "Інгредієнти")
        {
            AddItem("Переглянути всі інгредієнти", ShowAll);
            AddItem("Додати інгредієнт", Add);
            AddItem("Змінити інгредієнт", Update);
            AddItem("Видалити інгредієнт", Remove);
        }

        /// <summary>
        /// Виводить усі інгредієнти.
        /// </summary>
        private void ShowAll()
        {
            ConsolePrinter.PrintIngredients(Manager.Ingredients.GetAll());
        }

        /// <summary>
        /// Додає інгредієнт за даними користувача.
        /// </summary>
        private void Add()
        {
            string name = ConsoleInput.ReadString("Назва: ");
            string unit = ConsoleInput.ReadString("Одиниця виміру (г, мл, шт): ");
            IngredientModel ingredient = Manager.Ingredients.Add(name, unit);
            ConsolePrinter.Success($"Додано інгредієнт {ingredient}.");
        }

        /// <summary>
        /// Змінює інгредієнт; порожнє введення залишає старе значення.
        /// </summary>
        private void Update()
        {
            int id = ConsoleInput.ReadInt("Id інгредієнта: ");
            IngredientModel current = Manager.Ingredients.GetById(id);
            Console.WriteLine($"Поточні дані: {current}");
            string name = ConsoleInput.ReadOptionalString("Нова назва (Enter — без змін): ");
            string unit = ConsoleInput.ReadOptionalString("Нова одиниця (Enter — без змін): ");
            IngredientModel updated = Manager.Ingredients.Update(
                id,
                name.Length == 0 ? current.Name : name,
                unit.Length == 0 ? current.Unit : unit);
            ConsolePrinter.Success($"Інгредієнт змінено: {updated}.");
        }

        /// <summary>
        /// Видаляє інгредієнт.
        /// </summary>
        private void Remove()
        {
            int id = ConsoleInput.ReadInt("Id інгредієнта: ");
            Manager.Ingredients.Remove(id);
            ConsolePrinter.Success("Інгредієнт видалено.");
        }
    }
}
