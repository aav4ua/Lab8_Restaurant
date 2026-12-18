using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using Restaurant.DAL.Entities;
using Restaurant.DAL.Interfaces;

namespace Restaurant.DAL.Providers
{
    /// <summary>
    /// Постачальник даних, що зберігає дані ресторану у JSON-файлі.
    /// </summary>
    public class JsonDataProvider : IDataProvider
    {
        private static readonly JsonSerializerOptions SerializerOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
        };

        private readonly string _filePath;

        /// <summary>
        /// Створює постачальника для заданого файлу.
        /// </summary>
        /// <param name="filePath">Шлях до JSON-файлу.</param>
        public JsonDataProvider(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("Шлях до файлу не може бути порожнім.", nameof(filePath));
            }

            _filePath = filePath;
        }

        /// <inheritdoc/>
        public RestaurantData Load()
        {
            if (!File.Exists(_filePath))
            {
                return new RestaurantData();
            }

            string json = File.ReadAllText(_filePath);
            if (string.IsNullOrWhiteSpace(json))
            {
                return new RestaurantData();
            }

            return JsonSerializer.Deserialize<RestaurantData>(json, SerializerOptions) ?? new RestaurantData();
        }

        /// <inheritdoc/>
        public void Save(RestaurantData data)
        {
            ArgumentNullException.ThrowIfNull(data);
            string json = JsonSerializer.Serialize(data, SerializerOptions);
            File.WriteAllText(_filePath, json);
        }
    }
}
