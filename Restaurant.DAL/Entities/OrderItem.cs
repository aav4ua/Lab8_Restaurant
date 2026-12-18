namespace Restaurant.DAL.Entities
{
    /// <summary>
    /// Позиція замовлення: страва та її кількість.
    /// </summary>
    public class OrderItem
    {
        /// <summary>
        /// Ідентифікатор замовленої страви.
        /// </summary>
        public int DishId { get; set; }

        /// <summary>
        /// Кількість порцій страви.
        /// </summary>
        public int Quantity { get; set; }
    }
}
