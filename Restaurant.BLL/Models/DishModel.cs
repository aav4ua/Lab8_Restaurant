namespace Restaurant.BLL.Models
{
    /// <summary>
    /// Модель страви для рівня представлення.
    /// </summary>
    public class DishModel
    {
        /// <summary>
        /// Ідентифікатор страви.
        /// </summary>
        public int Id { get; init; }

        /// <summary>
        /// Назва страви.
        /// </summary>
        public string Name { get; init; } = string.Empty;

        /// <summary>
        /// Ціна страви, грн.
        /// </summary>
        public decimal Price { get; init; }

        /// <summary>
        /// Час приготування, хв.
        /// </summary>
        public int CookingTimeMinutes { get; init; }

        /// <summary>
        /// Склад страви.
        /// </summary>
        public IReadOnlyList<IngredientModel> Ingredients { get; init; } = new List<IngredientModel>();

        /// <summary>
        /// Повертає короткий текстовий опис страви.
        /// </summary>
        /// <returns>Рядок з описом.</returns>
        public override string ToString()
        {
            return $"[{Id}] {Name} — {Price:0.00} грн, {CookingTimeMinutes} хв";
        }
    }
}
