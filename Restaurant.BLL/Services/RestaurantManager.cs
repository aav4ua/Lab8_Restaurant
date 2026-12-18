using Restaurant.DAL.Interfaces;
using Restaurant.DAL.Providers;
using Restaurant.DAL.Repositories;

namespace Restaurant.BLL.Services
{
    /// <summary>
    /// Точка входу до бізнес-логіки: створює всі сервіси над спільним сховищем даних.
    /// </summary>
    public class RestaurantManager
    {
        /// <summary>
        /// Створює менеджер над заданою одиницею роботи.
        /// </summary>
        /// <param name="unitOfWork">Доступ до даних.</param>
        public RestaurantManager(IUnitOfWork unitOfWork)
        {
            ArgumentNullException.ThrowIfNull(unitOfWork);
            Ingredients = new IngredientService(unitOfWork);
            Dishes = new DishService(unitOfWork);
            Orders = new OrderService(unitOfWork);
            Search = new SearchService(unitOfWork);
        }

        /// <summary>
        /// Сервіс інгредієнтів.
        /// </summary>
        public IngredientService Ingredients { get; }

        /// <summary>
        /// Сервіс страв.
        /// </summary>
        public DishService Dishes { get; }

        /// <summary>
        /// Сервіс замовлень.
        /// </summary>
        public OrderService Orders { get; }

        /// <summary>
        /// Сервіс пошуку.
        /// </summary>
        public SearchService Search { get; }

        /// <summary>
        /// Створює менеджер, що зберігає дані у JSON-файлі.
        /// </summary>
        /// <param name="filePath">Шлях до файлу даних.</param>
        /// <returns>Готовий менеджер.</returns>
        public static RestaurantManager CreateWithJsonFile(string filePath)
        {
            return new RestaurantManager(new UnitOfWork(new JsonDataProvider(filePath)));
        }

        /// <summary>
        /// Створює менеджер, що тримає дані лише в пам'яті.
        /// </summary>
        /// <returns>Готовий менеджер.</returns>
        public static RestaurantManager CreateInMemory()
        {
            return new RestaurantManager(new UnitOfWork(new MemoryDataProvider()));
        }
    }
}
