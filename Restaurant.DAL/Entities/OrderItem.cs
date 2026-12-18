namespace Restaurant.DAL.Entities
{
    /// <summary>Позиція замовлення: страва та її кількість</summary>
    public class OrderItem
    {
        public int DishId { get; set; }

        public int Quantity { get; set; }
    }
}
