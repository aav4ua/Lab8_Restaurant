using Restaurant.BLL.Models;
using Restaurant.DAL.Interfaces;

namespace Restaurant.BLL.Services
{
    /// <summary>Сервіс пошуку за ключовим словом</summary>
    public class SearchService
    {
        private readonly IUnitOfWork _unitOfWork;

        public SearchService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        }

        public IReadOnlyList<IngredientModel> SearchIngredients(string keyword)
        {
            string text = Guard.NotEmpty(keyword, "Ключове слово");
            return _unitOfWork.Ingredients
                .Find(ingredient => Contains(ingredient.Name, text) || Contains(ingredient.Unit, text))
                .OrderBy(ingredient => ingredient.Name)
                .Select(ModelMapper.ToModel)
                .ToList();
        }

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

        private static bool Contains(string source, string value)
        {
            return source.Contains(value, StringComparison.CurrentCultureIgnoreCase);
        }
    }
}
