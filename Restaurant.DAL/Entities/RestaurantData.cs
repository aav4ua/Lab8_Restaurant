namespace Restaurant.DAL.Entities
{
    /// <summary>
    /// Контейнер усіх даних ресторану, що зберігається як одне ціле.
    /// </summary>
    public class RestaurantData
    {
        /// <summary>
        /// Перелік інгредієнтів.
        /// </summary>
        public List<Ingredient> Ingredients { get; set; } = new List<Ingredient>();

        /// <summary>
        /// Перелік страв.
        /// </summary>
        public List<Dish> Dishes { get; set; } = new List<Dish>();

        /// <summary>
        /// Перелік замовлень.
        /// </summary>
        public List<Order> Orders { get; set; } = new List<Order>();
    }
}
