namespace Restaurant.DAL.Interfaces
{
    /// <summary>
    /// Узагальнений репозиторій для роботи з колекцією сутностей.
    /// </summary>
    /// <typeparam name="TEntity">Тип сутності.</typeparam>
    public interface IRepository<TEntity> where TEntity : class, IEntity
    {
        /// <summary>
        /// Повертає всі сутності.
        /// </summary>
        /// <returns>Колекція сутностей.</returns>
        IEnumerable<TEntity> GetAll();

        /// <summary>
        /// Повертає сутність за ідентифікатором.
        /// </summary>
        /// <param name="id">Ідентифікатор сутності.</param>
        /// <returns>Знайдена сутність або null.</returns>
        TEntity? GetById(int id);

        /// <summary>
        /// Повертає сутності, що задовольняють умову.
        /// </summary>
        /// <param name="predicate">Умова відбору.</param>
        /// <returns>Колекція відібраних сутностей.</returns>
        IEnumerable<TEntity> Find(Func<TEntity, bool> predicate);

        /// <summary>
        /// Додає сутність та присвоює їй новий ідентифікатор.
        /// </summary>
        /// <param name="entity">Сутність для додавання.</param>
        void Add(TEntity entity);

        /// <summary>
        /// Оновлює існуючу сутність.
        /// </summary>
        /// <param name="entity">Сутність з новими даними.</param>
        void Update(TEntity entity);

        /// <summary>
        /// Видаляє сутність за ідентифікатором.
        /// </summary>
        /// <param name="id">Ідентифікатор сутності.</param>
        /// <returns>true, якщо сутність було видалено.</returns>
        bool Remove(int id);
    }
}
