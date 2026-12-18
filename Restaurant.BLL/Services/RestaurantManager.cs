using Restaurant.DAL.Interfaces;
using Restaurant.DAL.Providers;
using Restaurant.DAL.Repositories;

namespace Restaurant.BLL.Services
{
    /// <summary>Доступ до всіх сервісів</summary>
    public class RestaurantManager
    {
        public RestaurantManager(IUnitOfWork unitOfWork)
        {
            ArgumentNullException.ThrowIfNull(unitOfWork);
            Ingredients = new IngredientService(unitOfWork);
            Dishes = new DishService(unitOfWork);
            Orders = new OrderService(unitOfWork);
            Search = new SearchService(unitOfWork);
        }

        public IngredientService Ingredients { get; }

        public DishService Dishes { get; }

        public OrderService Orders { get; }

        public SearchService Search { get; }

        public static RestaurantManager CreateWithJsonFile(string filePath)
        {
            return new RestaurantManager(new UnitOfWork(new JsonDataProvider(filePath)));
        }

        public static RestaurantManager CreateInMemory()
        {
            return new RestaurantManager(new UnitOfWork(new MemoryDataProvider()));
        }
    }
}
