using Restaurant.DAL.Entities;
using Restaurant.DAL.Interfaces;

namespace Restaurant.DAL.Providers
{
    /// <summary>Зберігання даних у пам'яті (для тестів)</summary>
    public class MemoryDataProvider : IDataProvider
    {
        private RestaurantData _data = new RestaurantData();

        public int SaveCount { get; private set; }

        public RestaurantData Load()
        {
            return _data;
        }

        public void Save(RestaurantData data)
        {
            _data = data ?? throw new ArgumentNullException(nameof(data));
            SaveCount++;
        }
    }
}
