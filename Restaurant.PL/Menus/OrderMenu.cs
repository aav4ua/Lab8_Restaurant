using Restaurant.BLL.Models;
using Restaurant.BLL.Services;

namespace Restaurant.PL.Menus
{
    /// <summary>
    /// Меню керування замовленнями.
    /// </summary>
    public class OrderMenu : MenuBase
    {
        /// <summary>
        /// Створює меню замовлень.
        /// </summary>
        /// <param name="manager">Менеджер сервісів ресторану.</param>
        public OrderMenu(RestaurantManager manager) : base(manager, "Замовлення")
        {
            AddItem("Переглянути всі замовлення", ShowAll);
            AddItem("Інформація про замовлення", ShowDetails);
            AddItem("Додати замовлення", Add);
            AddItem("Змінити замовлення", Edit);
            AddItem("Видалити замовлення", Remove);
        }

        /// <summary>
        /// Виводить усі замовлення.
        /// </summary>
        private void ShowAll()
        {
            ConsolePrinter.PrintOrders(Manager.Orders.GetAll());
        }

        /// <summary>
        /// Виводить інформацію про конкретне замовлення.
        /// </summary>
        private void ShowDetails()
        {
            int id = ConsoleInput.ReadInt("Id замовлення: ");
            ConsolePrinter.PrintOrderDetails(Manager.Orders.GetById(id));
        }

        /// <summary>
        /// Створює замовлення: номер столика та страви з кількістю.
        /// </summary>
        private void Add()
        {
            int tableNumber = ConsoleInput.ReadInt("Номер столика: ");
            ConsolePrinter.PrintDishes(Manager.Dishes.GetAll());
            Console.WriteLine("Вводьте страви. Порожній Id — завершити.");
            var items = new List<KeyValuePair<int, int>>();
            while (true)
            {
                List<int> dishInput = ConsoleInput.ReadIntList("Id страви: ");
                if (dishInput.Count == 0)
                {
                    break;
                }

                int quantity = ConsoleInput.ReadInt("Кількість порцій: ");
                items.Add(new KeyValuePair<int, int>(dishInput[0], quantity));
            }

            OrderModel order = Manager.Orders.Add(tableNumber, items);
            ConsolePrinter.Success("Замовлення створено:");
            ConsolePrinter.PrintOrderDetails(order);
        }

        /// <summary>
        /// Відкриває підменю зміни замовлення.
        /// </summary>
        private void Edit()
        {
            int id = ConsoleInput.ReadInt("Id замовлення: ");
            ConsolePrinter.PrintOrderDetails(Manager.Orders.GetById(id));
            new OrderEditMenu(Manager, id).Run();
        }

        /// <summary>
        /// Видаляє замовлення.
        /// </summary>
        private void Remove()
        {
            int id = ConsoleInput.ReadInt("Id замовлення: ");
            Manager.Orders.Remove(id);
            ConsolePrinter.Success("Замовлення видалено.");
        }
    }

    /// <summary>
    /// Підменю зміни конкретного замовлення.
    /// </summary>
    public class OrderEditMenu : MenuBase
    {
        private readonly int _orderId;

        /// <summary>
        /// Створює підменю для заданого замовлення.
        /// </summary>
        /// <param name="manager">Менеджер сервісів ресторану.</param>
        /// <param name="orderId">Ідентифікатор замовлення.</param>
        public OrderEditMenu(RestaurantManager manager, int orderId) : base(manager, $"Зміна замовлення #{orderId}")
        {
            _orderId = orderId;
            AddItem("Змінити кількість страв", ChangeQuantity);
            AddItem("Змінити загальну вартість", ChangeTotalPrice);
            AddItem("Змінити номер столика", ChangeTableNumber);
        }

        /// <summary>
        /// Змінює кількість порцій страви (0 — прибрати страву).
        /// </summary>
        private void ChangeQuantity()
        {
            int dishId = ConsoleInput.ReadInt("Id страви: ");
            int quantity = ConsoleInput.ReadInt("Нова кількість (0 — прибрати): ");
            Done(Manager.Orders.ChangeDishQuantity(_orderId, dishId, quantity));
        }

        /// <summary>
        /// Встановлює загальну вартість вручну.
        /// </summary>
        private void ChangeTotalPrice()
        {
            Done(Manager.Orders.ChangeTotalPrice(_orderId, ConsoleInput.ReadDecimal("Нова загальна вартість, грн: ")));
        }

        /// <summary>
        /// Змінює номер столика.
        /// </summary>
        private void ChangeTableNumber()
        {
            Done(Manager.Orders.ChangeTableNumber(_orderId, ConsoleInput.ReadInt("Новий номер столика: ")));
        }

        /// <summary>
        /// Повідомляє про успішну зміну та показує актуальні дані.
        /// </summary>
        /// <param name="order">Змінене замовлення.</param>
        private static void Done(OrderModel order)
        {
            ConsolePrinter.Success("Зміни збережено.");
            ConsolePrinter.PrintOrderDetails(order);
        }
    }
}
