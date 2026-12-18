using Restaurant.DAL.Interfaces;

namespace Restaurant.DAL.Repositories
{
    /// <summary>
    /// Репозиторій, що працює зі списком сутностей у пам'яті.
    /// </summary>
    /// <typeparam name="TEntity">Тип сутності.</typeparam>
    public class Repository<TEntity> : IRepository<TEntity> where TEntity : class, IEntity
    {
        private readonly List<TEntity> _items;

        /// <summary>
        /// Створює репозиторій над заданим списком.
        /// </summary>
        /// <param name="items">Список, у якому зберігаються сутності.</param>
        public Repository(List<TEntity> items)
        {
            _items = items ?? throw new ArgumentNullException(nameof(items));
        }

        /// <inheritdoc/>
        public IEnumerable<TEntity> GetAll()
        {
            return _items.ToList();
        }

        /// <inheritdoc/>
        public TEntity? GetById(int id)
        {
            return _items.FirstOrDefault(item => item.Id == id);
        }

        /// <inheritdoc/>
        public IEnumerable<TEntity> Find(Func<TEntity, bool> predicate)
        {
            return _items.Where(predicate).ToList();
        }

        /// <inheritdoc/>
        public void Add(TEntity entity)
        {
            ArgumentNullException.ThrowIfNull(entity);
            entity.Id = _items.Count == 0 ? 1 : _items.Max(item => item.Id) + 1;
            _items.Add(entity);
        }

        /// <inheritdoc/>
        public void Update(TEntity entity)
        {
            ArgumentNullException.ThrowIfNull(entity);
            int index = _items.FindIndex(item => item.Id == entity.Id);
            if (index < 0)
            {
                throw new KeyNotFoundException($"Сутність з Id = {entity.Id} не знайдена.");
            }

            _items[index] = entity;
        }

        /// <inheritdoc/>
        public bool Remove(int id)
        {
            return _items.RemoveAll(item => item.Id == id) > 0;
        }
    }
}
