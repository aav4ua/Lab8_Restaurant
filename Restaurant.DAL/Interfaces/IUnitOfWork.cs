using Restaurant.DAL.Entities;

namespace Restaurant.DAL.Interfaces
{
    /// <summary>
    /// Єдина точка доступу до всіх репозиторіїв та збереження змін.
    /// </summary>
    public interface IUnitOfWork
    {
        /// <summary>
        /// Репозиторій інгредієнтів.
        /// </summary>
        IRepository<Ingredient> Ingredients { get; }

        /// <summary>
        /// Репозиторій страв.
        /// </summary>
        IRepository<Dish> Dishes { get; }

        /// <summary>
        /// Репозиторій замовлень.
        /// </summary>
        IRepository<Order> Orders { get; }

        /// <summary>
        /// Зберігає всі зміни у сховище.
        /// </summary>
        void Save();
    }
}
