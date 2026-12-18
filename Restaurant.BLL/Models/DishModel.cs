namespace Restaurant.BLL.Models
{
    /// <summary>Страва</summary>
    public class DishModel
    {
        public int Id { get; init; }

        public string Name { get; init; } = string.Empty;

        public decimal Price { get; init; }

        public int CookingTimeMinutes { get; init; }

        public IReadOnlyList<IngredientModel> Ingredients { get; init; } = new List<IngredientModel>();

        public override string ToString()
        {
            return $"[{Id}] {Name} — {Price:0.00} грн, {CookingTimeMinutes} хв";
        }
    }
}
