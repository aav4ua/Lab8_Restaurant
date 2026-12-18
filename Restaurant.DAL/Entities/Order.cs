using Restaurant.DAL.Interfaces;

namespace Restaurant.DAL.Entities
{
    /// <summary>Замовлення страв за столиком ресторану</summary>
    public class Order : IEntity
    {
        public int Id { get; set; }

        public int TableNumber { get; set; }

        public List<OrderItem> Items { get; set; } = new List<OrderItem>();

        public decimal TotalPrice { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
