using Restaurant.DAL.Interfaces;

namespace Restaurant.DAL.Entities
{
    /// <summary>
    /// Інгредієнт, з якого готуються страви.
    /// </summary>
    public class Ingredient : IEntity
    {
        /// <summary>
        /// Унікальний ідентифікатор інгредієнта.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Назва інгредієнта.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Одиниця виміру (г, мл, шт тощо).
        /// </summary>
        public string Unit { get; set; } = string.Empty;
    }
}
