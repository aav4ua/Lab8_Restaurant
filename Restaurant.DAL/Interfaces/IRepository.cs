namespace Restaurant.DAL.Interfaces
{
    /// <summary>Репозиторій</summary>
    public interface IRepository<TEntity> where TEntity : class, IEntity
    {
        IEnumerable<TEntity> GetAll();

        TEntity? GetById(int id);

        IEnumerable<TEntity> Find(Func<TEntity, bool> predicate);

        void Add(TEntity entity);

        void Update(TEntity entity);

        bool Remove(int id);
    }
}
