namespace Restaurant.BLL.Models
{
    /// <summary>
    /// Модель позиції замовлення.
    /// </summary>
    public class OrderItemModel
    {
        /// <summary>
        /// Ідентифікатор страви.
        /// </summary>
        public int DishId { get; init; }

        /// <summary>
        /// Назва страви.
        /// </summary>
        public string DishName { get; init; } = string.Empty;

        /// <summary>
        /// Ціна однієї порції, грн.
        /// </summary>
        public decimal UnitPrice { get; init; }

        /// <summary>
        /// Кількість порцій.
        /// </summary>
        public int Quantity { get; init; }

        /// <summary>
        /// Вартість позиції (ціна × кількість).
        /// </summary>
        public decimal Cost => UnitPrice * Quantity;
    }

    /// <summary>
    /// Модель замовлення для рівня представлення.
    /// </summary>
    public class OrderModel
    {
        /// <summary>
        /// Ідентифікатор замовлення.
        /// </summary>
        public int Id { get; init; }

        /// <summary>
        /// Номер столика.
        /// </summary>
        public int TableNumber { get; init; }

        /// <summary>
        /// Позиції замовлення.
        /// </summary>
        public IReadOnlyList<OrderItemModel> Items { get; init; } = new List<OrderItemModel>();

        /// <summary>
        /// Загальна вартість замовлення, грн.
        /// </summary>
        public decimal TotalPrice { get; init; }

        /// <summary>
        /// Дата та час створення.
        /// </summary>
        public DateTime CreatedAt { get; init; }

        /// <summary>
        /// Загальна кількість порцій у замовленні.
        /// </summary>
        public int DishCount => Items.Sum(item => item.Quantity);

        /// <summary>
        /// Повертає короткий текстовий опис замовлення.
        /// </summary>
        /// <returns>Рядок з описом.</returns>
        public override string ToString()
        {
            return $"[{Id}] Столик №{TableNumber}, порцій: {DishCount}, сума: {TotalPrice:0.00} грн";
        }
    }
}
