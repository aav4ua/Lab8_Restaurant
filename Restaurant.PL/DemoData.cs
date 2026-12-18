using Restaurant.BLL.Services;

namespace Restaurant.PL
{
    /// <summary>
    /// Початкове наповнення даних для демонстрації роботи програми.
    /// </summary>
    public static class DemoData
    {
        /// <summary>
        /// Додає демонстраційні інгредієнти, страви та замовлення.
        /// </summary>
        /// <param name="manager">Менеджер сервісів ресторану.</param>
        public static void Seed(RestaurantManager manager)
        {
            int beet = manager.Ingredients.Add("Буряк", "г").Id;
            int cabbage = manager.Ingredients.Add("Капуста", "г").Id;
            int potato = manager.Ingredients.Add("Картопля", "г").Id;
            int pork = manager.Ingredients.Add("Свинина", "г").Id;
            int flour = manager.Ingredients.Add("Борошно", "г").Id;
            int cherry = manager.Ingredients.Add("Вишня", "г").Id;
            int cream = manager.Ingredients.Add("Сметана", "мл").Id;
            manager.Ingredients.Add("Цукор", "г");

            int borsch = manager.Dishes.Add("Борщ український", 120m, 25, new[] { beet, cabbage, potato, pork, cream }).Id;
            int varenyky = manager.Dishes.Add("Вареники з вишнею", 95m, 20, new[] { flour, cherry, cream }).Id;
            int deruny = manager.Dishes.Add("Деруни", 85m, 15, new[] { potato, flour, cream }).Id;

            manager.Orders.Add(3, new Dictionary<int, int> { [borsch] = 2, [deruny] = 1 });
            manager.Orders.Add(5, new Dictionary<int, int> { [varenyky] = 3 });
        }
    }
}
