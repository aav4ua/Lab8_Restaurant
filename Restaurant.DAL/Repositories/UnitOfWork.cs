using Restaurant.DAL.Entities;
using Restaurant.DAL.Interfaces;

namespace Restaurant.DAL.Repositories
{
    /// <summary>
    /// Реалізація одиниці роботи: тримає дані в пам'яті та зберігає їх через постачальника даних.
    /// </summary>
    public class UnitOfWork : IUnitOfWork
    {
        private readonly IDataProvider _dataProvider;
        private readonly RestaurantData _data;

        /// <summary>
        /// Створює одиницю роботи та завантажує дані з постачальника.
        /// </summary>
        /// <param name="dataProvider">Постачальник даних.</param>
        public UnitOfWork(IDataProvider dataProvider)
        {
            _dataProvider = dataProvider ?? throw new ArgumentNullException(nameof(dataProvider));
            _data = _dataProvider.Load();
            Ingredients = new Repository<Ingredient>(_data.Ingredients);
            Dishes = new Repository<Dish>(_data.Dishes);
            Orders = new Repository<Order>(_data.Orders);
        }

        /// <inheritdoc/>
        public IRepository<Ingredient> Ingredients { get; }

        /// <inheritdoc/>
        public IRepository<Dish> Dishes { get; }

        /// <inheritdoc/>
        public IRepository<Order> Orders { get; }

        /// <inheritdoc/>
        public void Save()
        {
            _dataProvider.Save(_data);
        }
    }
}
