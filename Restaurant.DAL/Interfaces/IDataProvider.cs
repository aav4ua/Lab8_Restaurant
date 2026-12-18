using Restaurant.DAL.Entities;

namespace Restaurant.DAL.Interfaces
{
    /// <summary>Завантаження та збереження даних</summary>
    public interface IDataProvider
    {
        RestaurantData Load();

        void Save(RestaurantData data);
    }
}
