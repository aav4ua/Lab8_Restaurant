using Restaurant.DAL.Interfaces;

namespace Restaurant.DAL.Entities
{
    /// <summary>
    /// Страва з меню ресторану.
    /// </summary>
    public class Dish : IEntity
    {
        /// <summary>
        /// Унікальний ідентифікатор страви.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Назва страви.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Ціна страви, грн.
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// Час приготування страви, хв.
        /// </summary>
        public int CookingTimeMinutes { get; set; }

        /// <summary>
        /// Ідентифікатори інгредієнтів, що входять до складу страви.
        /// </summary>
        public List<int> IngredientIds { get; set; } = new List<int>();
    }
}
