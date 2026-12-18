using Restaurant.DAL.Entities;
using Restaurant.DAL.Interfaces;

namespace Restaurant.DAL.Repositories
{
    /// <summary>Unit of Work</summary>
    public class UnitOfWork : IUnitOfWork
    {
        private readonly IDataProvider _dataProvider;
        private readonly RestaurantData _data;

        public UnitOfWork(IDataProvider dataProvider)
        {
            _dataProvider = dataProvider ?? throw new ArgumentNullException(nameof(dataProvider));
            _data = _dataProvider.Load();
            Ingredients = new Repository<Ingredient>(_data.Ingredients);
            Dishes = new Repository<Dish>(_data.Dishes);
            Orders = new Repository<Order>(_data.Orders);
        }

        public IRepository<Ingredient> Ingredients { get; }

        public IRepository<Dish> Dishes { get; }

        public IRepository<Order> Orders { get; }

        public void Save()
        {
            _dataProvider.Save(_data);
        }
    }
}
