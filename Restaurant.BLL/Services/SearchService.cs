using Restaurant.BLL.Models;
using Restaurant.DAL.Interfaces;

namespace Restaurant.BLL.Services
{
    /// <summary>
    /// Сервіс пошуку за ключовим словом.
    /// </summary>
    public class SearchService
    {
        private readonly IUnitOfWork _unitOfWork;

        /// <summary>
        /// Створює сервіс пошуку.
        /// </summary>
        /// <param name="unitOfWork">Доступ до даних.</param>
        public SearchService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        }

        /// <summary>
        /// Шукає інгредієнти, назва або одиниця виміру яких містить ключове слово.
        /// </summary>
        /// <param name="keyword">Ключове слово (без урахування регістру).</param>
        /// <returns>Знайдені інгредієнти.</returns>
        public IReadOnlyList<IngredientModel> SearchIngredients(string keyword)
        {
            string text = Guard.NotEmpty(keyword, "Ключове слово");
            return _unitOfWork.Ingredients
                .Find(ingredient => Contains(ingredient.Name, text) || Contains(ingredient.Unit, text))
                .OrderBy(ingredient => ingredient.Name)
                .Select(ModelMapper.ToModel)
                .ToList();
        }

        /// <summary>
        /// Шукає замовлення за ключовим словом: номер замовлення, номер столика або назва страви.
        /// </summary>
        /// <param name="keyword">Ключове слово (без урахування регістру).</param>
        /// <returns>Знайдені замовлення.</returns>
        public IReadOnlyList<OrderModel> SearchOrders(string keyword)
        {
            string text = Guard.NotEmpty(keyword, "Ключове слово");
            return _unitOfWork.Orders.GetAll()
                .Select(order => ModelMapper.ToModel(order, _unitOfWork))
                .Where(order => order.Id.ToString() == text
                    || order.TableNumber.ToString() == text
                    || order.Items.Any(item => Contains(item.DishName, text)))
                .OrderBy(order => order.Id)
                .ToList();
        }

        /// <summary>
        /// Перевіряє входження підрядка без урахування регістру.
        /// </summary>
        /// <param name="source">Рядок, у якому шукаємо.</param>
        /// <param name="value">Шуканий підрядок.</param>
        /// <returns>true, якщо підрядок знайдено.</returns>
        private static bool Contains(string source, string value)
        {
            return source.Contains(value, StringComparison.CurrentCultureIgnoreCase);
        }
    }
}
