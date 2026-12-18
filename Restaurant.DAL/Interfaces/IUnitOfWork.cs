using Restaurant.DAL.Entities;

namespace Restaurant.DAL.Interfaces
{
    /// <summary>Unit of Work</summary>
    public interface IUnitOfWork
    {
        IRepository<Ingredient> Ingredients { get; }

        IRepository<Dish> Dishes { get; }

        IRepository<Order> Orders { get; }

        void Save();
    }
}
