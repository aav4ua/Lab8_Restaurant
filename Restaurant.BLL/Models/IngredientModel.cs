namespace Restaurant.BLL.Models
{
    /// <summary>
    /// Модель інгредієнта для рівня представлення.
    /// </summary>
    public class IngredientModel
    {
        /// <summary>
        /// Ідентифікатор інгредієнта.
        /// </summary>
        public int Id { get; init; }

        /// <summary>
        /// Назва інгредієнта.
        /// </summary>
        public string Name { get; init; } = string.Empty;

        /// <summary>
        /// Одиниця виміру.
        /// </summary>
        public string Unit { get; init; } = string.Empty;

        /// <summary>
        /// Повертає короткий текстовий опис інгредієнта.
        /// </summary>
        /// <returns>Рядок з описом.</returns>
        public override string ToString()
        {
            return $"[{Id}] {Name} ({Unit})";
        }
    }
}
