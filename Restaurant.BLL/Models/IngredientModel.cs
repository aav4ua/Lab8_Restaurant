namespace Restaurant.BLL.Models
{
    /// <summary>Інгредієнт</summary>
    public class IngredientModel
    {
        public int Id { get; init; }

        public string Name { get; init; } = string.Empty;

        public string Unit { get; init; } = string.Empty;

        public override string ToString()
        {
            return $"[{Id}] {Name} ({Unit})";
        }
    }
}
