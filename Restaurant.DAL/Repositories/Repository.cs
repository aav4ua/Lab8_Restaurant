using Restaurant.DAL.Interfaces;

namespace Restaurant.DAL.Repositories
{
    /// <summary>Репозиторій</summary>
    public class Repository<TEntity> : IRepository<TEntity> where TEntity : class, IEntity
    {
        private readonly List<TEntity> _items;

        public Repository(List<TEntity> items)
        {
            _items = items ?? throw new ArgumentNullException(nameof(items));
        }

        public IEnumerable<TEntity> GetAll()
        {
            return _items.ToList();
        }

        public TEntity? GetById(int id)
        {
            return _items.FirstOrDefault(item => item.Id == id);
        }

        public IEnumerable<TEntity> Find(Func<TEntity, bool> predicate)
        {
            return _items.Where(predicate).ToList();
        }

        public void Add(TEntity entity)
        {
            ArgumentNullException.ThrowIfNull(entity);
            entity.Id = _items.Count == 0 ? 1 : _items.Max(item => item.Id) + 1;
            _items.Add(entity);
        }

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

        public bool Remove(int id)
        {
            return _items.RemoveAll(item => item.Id == id) > 0;
        }
    }
}
