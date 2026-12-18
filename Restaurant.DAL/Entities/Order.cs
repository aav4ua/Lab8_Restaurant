using Restaurant.DAL.Interfaces;

namespace Restaurant.DAL.Entities
{
    /// <summary>
    /// Замовлення страв за столиком ресторану.
    /// </summary>
    public class Order : IEntity
    {
        /// <summary>
        /// Унікальний ідентифікатор замовлення.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Номер столика, за яким зроблено замовлення.
        /// </summary>
        public int TableNumber { get; set; }

        /// <summary>
        /// Позиції замовлення.
        /// </summary>
        public List<OrderItem> Items { get; set; } = new List<OrderItem>();

        /// <summary>
        /// Загальна вартість замовлення, грн.
        /// </summary>
        public decimal TotalPrice { get; set; }

        /// <summary>
        /// Дата та час створення замовлення.
        /// </summary>
        public DateTime CreatedAt { get; set; }
    }
}
