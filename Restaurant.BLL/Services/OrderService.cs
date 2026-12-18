using Restaurant.BLL.Exceptions;
using Restaurant.BLL.Models;
using Restaurant.DAL.Entities;
using Restaurant.DAL.Interfaces;

namespace Restaurant.BLL.Services
{
    /// <summary>
    /// Сервіс керування замовленнями.
    /// </summary>
    public class OrderService
    {
        private readonly IUnitOfWork _unitOfWork;

        /// <summary>
        /// Створює сервіс замовлень.
        /// </summary>
        /// <param name="unitOfWork">Доступ до даних.</param>
        public OrderService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        }

        /// <summary>
        /// Створює нове замовлення. Загальна вартість обчислюється автоматично.
        /// </summary>
        /// <param name="tableNumber">Номер столика.</param>
        /// <param name="items">Пари «ідентифікатор страви — кількість порцій».</param>
        /// <returns>Модель створеного замовлення.</returns>
        public OrderModel Add(int tableNumber, IEnumerable<KeyValuePair<int, int>> items)
        {
            Guard.Positive(tableNumber, "Номер столика");
            var order = new Order { TableNumber = tableNumber, CreatedAt = DateTime.Now };

            foreach (KeyValuePair<int, int> pair in items ?? Enumerable.Empty<KeyValuePair<int, int>>())
            {
                SetQuantity(order, pair.Key, pair.Value);
            }

            if (order.Items.Count == 0)
            {
                throw new ValidationException("Замовлення має містити хоча б одну страву.");
            }

            order.TotalPrice = CalculateTotal(order);
            _unitOfWork.Orders.Add(order);
            _unitOfWork.Save();
            return ModelMapper.ToModel(order, _unitOfWork);
        }

        /// <summary>
        /// Видаляє замовлення.
        /// </summary>
        /// <param name="id">Ідентифікатор замовлення.</param>
        public void Remove(int id)
        {
            GetEntity(id);
            _unitOfWork.Orders.Remove(id);
            _unitOfWork.Save();
        }

        /// <summary>
        /// Змінює кількість порцій страви в замовленні (0 — прибрати страву, нова страва — додати).
        /// Загальна вартість перераховується.
        /// </summary>
        /// <param name="orderId">Ідентифікатор замовлення.</param>
        /// <param name="dishId">Ідентифікатор страви.</param>
        /// <param name="quantity">Нова кількість порцій.</param>
        /// <returns>Модель зміненого замовлення.</returns>
        public OrderModel ChangeDishQuantity(int orderId, int dishId, int quantity)
        {
            Order order = GetEntity(orderId);
            SetQuantity(order, dishId, quantity);
            if (order.Items.Count == 0)
            {
                throw new ValidationException("Замовлення не може залишитися порожнім. Видаліть замовлення повністю.");
            }

            order.TotalPrice = CalculateTotal(order);
            return SaveAndMap(order);
        }

        /// <summary>
        /// Встановлює загальну вартість замовлення вручну (наприклад, зі знижкою).
        /// </summary>
        /// <param name="orderId">Ідентифікатор замовлення.</param>
        /// <param name="totalPrice">Нова загальна вартість, грн.</param>
        /// <returns>Модель зміненого замовлення.</returns>
        public OrderModel ChangeTotalPrice(int orderId, decimal totalPrice)
        {
            Order order = GetEntity(orderId);
            Guard.NotNegative(totalPrice, "Загальна вартість");
            order.TotalPrice = totalPrice;
            return SaveAndMap(order);
        }

        /// <summary>
        /// Змінює номер столика замовлення.
        /// </summary>
        /// <param name="orderId">Ідентифікатор замовлення.</param>
        /// <param name="tableNumber">Новий номер столика.</param>
        /// <returns>Модель зміненого замовлення.</returns>
        public OrderModel ChangeTableNumber(int orderId, int tableNumber)
        {
            Order order = GetEntity(orderId);
            Guard.Positive(tableNumber, "Номер столика");
            order.TableNumber = tableNumber;
            return SaveAndMap(order);
        }

        /// <summary>
        /// Повертає інформацію про замовлення.
        /// </summary>
        /// <param name="id">Ідентифікатор замовлення.</param>
        /// <returns>Модель замовлення.</returns>
        public OrderModel GetById(int id)
        {
            return ModelMapper.ToModel(GetEntity(id), _unitOfWork);
        }

        /// <summary>
        /// Повертає всі замовлення, упорядковані за ідентифікатором.
        /// </summary>
        /// <returns>Колекція моделей замовлень.</returns>
        public IReadOnlyList<OrderModel> GetAll()
        {
            return _unitOfWork.Orders.GetAll()
                .OrderBy(order => order.Id)
                .Select(order => ModelMapper.ToModel(order, _unitOfWork))
                .ToList();
        }

        /// <summary>
        /// Встановлює кількість порцій страви у замовленні.
        /// </summary>
        /// <param name="order">Замовлення.</param>
        /// <param name="dishId">Ідентифікатор страви.</param>
        /// <param name="quantity">Кількість порцій.</param>
        private void SetQuantity(Order order, int dishId, int quantity)
        {
            if (quantity < 0)
            {
                throw new ValidationException("Кількість порцій не може бути від'ємною.");
            }

            if (_unitOfWork.Dishes.GetById(dishId) == null)
            {
                throw new EntityNotFoundException("Страву", dishId);
            }

            OrderItem? item = order.Items.FirstOrDefault(orderItem => orderItem.DishId == dishId);
            if (quantity == 0)
            {
                if (item == null)
                {
                    throw new ValidationException("Цієї страви немає в замовленні.");
                }

                order.Items.Remove(item);
            }
            else if (item == null)
            {
                order.Items.Add(new OrderItem { DishId = dishId, Quantity = quantity });
            }
            else
            {
                item.Quantity = quantity;
            }
        }

        /// <summary>
        /// Обчислює вартість замовлення за поточними цінами страв.
        /// </summary>
        /// <param name="order">Замовлення.</param>
        /// <returns>Загальна вартість, грн.</returns>
        private decimal CalculateTotal(Order order)
        {
            return order.Items.Sum(item => (_unitOfWork.Dishes.GetById(item.DishId)?.Price ?? 0m) * item.Quantity);
        }

        /// <summary>
        /// Зберігає зміни замовлення та повертає його модель.
        /// </summary>
        /// <param name="order">Змінене замовлення.</param>
        /// <returns>Модель замовлення.</returns>
        private OrderModel SaveAndMap(Order order)
        {
            _unitOfWork.Orders.Update(order);
            _unitOfWork.Save();
            return ModelMapper.ToModel(order, _unitOfWork);
        }

        /// <summary>
        /// Знаходить сутність замовлення або кидає виняток.
        /// </summary>
        /// <param name="id">Ідентифікатор замовлення.</param>
        /// <returns>Сутність замовлення.</returns>
        private Order GetEntity(int id)
        {
            return _unitOfWork.Orders.GetById(id) ?? throw new EntityNotFoundException("Замовлення", id);
        }
    }
}
