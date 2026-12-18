using Restaurant.DAL.Interfaces;

namespace Restaurant.DAL.Entities
{
    /// <summary>Страва з меню ресторану</summary>
    public class Dish : IEntity
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public int CookingTimeMinutes { get; set; }

        public List<int> IngredientIds { get; set; } = new List<int>();
    }
}
