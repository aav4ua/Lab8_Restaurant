using Restaurant.DAL.Entities;
using Restaurant.DAL.Interfaces;

namespace Restaurant.DAL.Providers
{
    /// <summary>
    /// Постачальник даних, що тримає дані лише в оперативній пам'яті (використовується в тестах).
    /// </summary>
    public class MemoryDataProvider : IDataProvider
    {
        private RestaurantData _data = new RestaurantData();

        /// <summary>
        /// Кількість викликів збереження (для перевірки в тестах).
        /// </summary>
        public int SaveCount { get; private set; }

        /// <inheritdoc/>
        public RestaurantData Load()
        {
            return _data;
        }

        /// <inheritdoc/>
        public void Save(RestaurantData data)
        {
            _data = data ?? throw new ArgumentNullException(nameof(data));
            SaveCount++;
        }
    }
}
