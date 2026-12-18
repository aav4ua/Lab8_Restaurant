using Restaurant.BLL.Services;

namespace Restaurant.Tests
{
    /// <summary>
    /// Тести збереження даних у JSON-файл.
    /// </summary>
    [TestClass]
    public class JsonDataProviderTests
    {
        /// <summary>
        /// Дані, збережені у файл, відновлюються новим екземпляром менеджера.
        /// </summary>
        [TestMethod]
        public void SaveAndLoad_RestoresData()
        {
            string filePath = Path.Combine(Path.GetTempPath(), $"restaurant_test_{Guid.NewGuid()}.json");
            try
            {
                RestaurantManager writer = RestaurantManager.CreateWithJsonFile(filePath);
                int potato = writer.Ingredients.Add("Картопля", "г").Id;
                int dish = writer.Dishes.Add("Деруни", 85m, 15, new[] { potato }).Id;
                writer.Orders.Add(4, new Dictionary<int, int> { [dish] = 2 });

                RestaurantManager reader = RestaurantManager.CreateWithJsonFile(filePath);

                Assert.AreEqual("Картопля", reader.Ingredients.GetById(potato).Name);
                Assert.AreEqual(1, reader.Dishes.GetById(dish).Ingredients.Count);
                Assert.AreEqual(170m, reader.Orders.GetAll()[0].TotalPrice);
            }
            finally
            {
                File.Delete(filePath);
            }
        }
    }
}
