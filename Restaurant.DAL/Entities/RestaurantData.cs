namespace Restaurant.DAL.Entities
{
    /// <summary>Усі дані ресторану</summary>
    public class RestaurantData
    {
        public List<Ingredient> Ingredients { get; set; } = new List<Ingredient>();

        public List<Dish> Dishes { get; set; } = new List<Dish>();

        public List<Order> Orders { get; set; } = new List<Order>();
    }
}
