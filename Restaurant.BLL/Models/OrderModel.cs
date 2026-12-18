namespace Restaurant.BLL.Models
{
    /// <summary>Модель позиції замовлення</summary>
    public class OrderItemModel
    {
        public int DishId { get; init; }

        public string DishName { get; init; } = string.Empty;

        public decimal UnitPrice { get; init; }

        public int Quantity { get; init; }

        public decimal Cost => UnitPrice * Quantity;
    }

    /// <summary>Замовлення</summary>
    public class OrderModel
    {
        public int Id { get; init; }

        public int TableNumber { get; init; }

        public IReadOnlyList<OrderItemModel> Items { get; init; } = new List<OrderItemModel>();

        public decimal TotalPrice { get; init; }

        public DateTime CreatedAt { get; init; }

        public int DishCount => Items.Sum(item => item.Quantity);

        public override string ToString()
        {
            return $"[{Id}] Столик №{TableNumber}, порцій: {DishCount}, сума: {TotalPrice:0.00} грн";
        }
    }
}
