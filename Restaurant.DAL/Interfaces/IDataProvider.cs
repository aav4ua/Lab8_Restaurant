using Restaurant.DAL.Entities;

namespace Restaurant.DAL.Interfaces
{
    /// <summary>
    /// Постачальник даних: відповідає за завантаження та збереження даних ресторану.
    /// </summary>
    public interface IDataProvider
    {
        /// <summary>
        /// Завантажує дані ресторану зі сховища.
        /// </summary>
        /// <returns>Завантажені дані (порожні, якщо сховище ще не створене).</returns>
        RestaurantData Load();

        /// <summary>
        /// Зберігає дані ресторану у сховище.
        /// </summary>
        /// <param name="data">Дані для збереження.</param>
        void Save(RestaurantData data);
    }
}
