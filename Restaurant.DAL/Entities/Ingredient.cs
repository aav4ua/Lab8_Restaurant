using Restaurant.DAL.Interfaces;

namespace Restaurant.DAL.Entities
{
    /// <summary>Інгредієнт, з якого готуються страви</summary>
    public class Ingredient : IEntity
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Unit { get; set; } = string.Empty;
    }
}
