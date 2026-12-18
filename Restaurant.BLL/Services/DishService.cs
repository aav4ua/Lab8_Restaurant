using Restaurant.BLL.Exceptions;
using Restaurant.BLL.Models;
using Restaurant.DAL.Entities;
using Restaurant.DAL.Interfaces;

namespace Restaurant.BLL.Services
{
    /// <summary>Сервіс керування стравами (меню ресторану)</summary>
    public class DishService
    {
        private readonly IUnitOfWork _unitOfWork;

        public DishService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        }

        public DishModel Add(string name, decimal price, int cookingTimeMinutes, IEnumerable<int> ingredientIds)
        {
            string checkedName = Guard.NotEmpty(name, "Назва");
            Guard.Positive(price, "Ціна");
            Guard.Positive(cookingTimeMinutes, "Час приготування");
            EnsureNameIsUnique(checkedName, 0);

            List<int> ids = (ingredientIds ?? Enumerable.Empty<int>()).Distinct().ToList();
            foreach (int ingredientId in ids)
            {
                EnsureIngredientExists(ingredientId);
            }

            var dish = new Dish
            {
                Name = checkedName,
                Price = price,
                CookingTimeMinutes = cookingTimeMinutes,
                IngredientIds = ids
            };
            _unitOfWork.Dishes.Add(dish);
            _unitOfWork.Save();
            return ModelMapper.ToModel(dish, _unitOfWork);
        }

        public void Remove(int id)
        {
            GetEntity(id);
            List<int> orderIds = _unitOfWork.Orders
                .Find(order => order.Items.Any(item => item.DishId == id))
                .Select(order => order.Id)
                .ToList();

            if (orderIds.Count > 0)
            {
                throw new EntityInUseException(
                    $"Страву не можна видалити: вона є в замовленнях з Id: {string.Join(", ", orderIds)}.");
            }

            _unitOfWork.Dishes.Remove(id);
            _unitOfWork.Save();
        }

        public DishModel AddIngredient(int dishId, int ingredientId)
        {
            Dish dish = GetEntity(dishId);
            EnsureIngredientExists(ingredientId);
            if (dish.IngredientIds.Contains(ingredientId))
            {
                throw new ValidationException("Цей інгредієнт вже входить до складу страви.");
            }

            dish.IngredientIds.Add(ingredientId);
            return SaveAndMap(dish);
        }

        public DishModel RemoveIngredient(int dishId, int ingredientId)
        {
            Dish dish = GetEntity(dishId);
            if (!dish.IngredientIds.Remove(ingredientId))
            {
                throw new ValidationException("Цей інгредієнт не входить до складу страви.");
            }

            return SaveAndMap(dish);
        }

        public DishModel Rename(int dishId, string name)
        {
            Dish dish = GetEntity(dishId);
            string checkedName = Guard.NotEmpty(name, "Назва");
            EnsureNameIsUnique(checkedName, dishId);
            dish.Name = checkedName;
            return SaveAndMap(dish);
        }

        public DishModel ChangePrice(int dishId, decimal price)
        {
            Dish dish = GetEntity(dishId);
            Guard.Positive(price, "Ціна");
            dish.Price = price;
            return SaveAndMap(dish);
        }

        public DishModel ChangeCookingTime(int dishId, int cookingTimeMinutes)
        {
            Dish dish = GetEntity(dishId);
            Guard.Positive(cookingTimeMinutes, "Час приготування");
            dish.CookingTimeMinutes = cookingTimeMinutes;
            return SaveAndMap(dish);
        }

        public DishModel GetById(int id)
        {
            return ModelMapper.ToModel(GetEntity(id), _unitOfWork);
        }

        public IReadOnlyList<DishModel> GetAll()
        {
            return _unitOfWork.Dishes.GetAll()
                .OrderBy(dish => dish.Name)
                .Select(dish => ModelMapper.ToModel(dish, _unitOfWork))
                .ToList();
        }

        private DishModel SaveAndMap(Dish dish)
        {
            _unitOfWork.Dishes.Update(dish);
            _unitOfWork.Save();
            return ModelMapper.ToModel(dish, _unitOfWork);
        }

        private Dish GetEntity(int id)
        {
            return _unitOfWork.Dishes.GetById(id) ?? throw new EntityNotFoundException("Страву", id);
        }

        private void EnsureIngredientExists(int ingredientId)
        {
            if (_unitOfWork.Ingredients.GetById(ingredientId) == null)
            {
                throw new EntityNotFoundException("Інгредієнт", ingredientId);
            }
        }

        private void EnsureNameIsUnique(string name, int currentId)
        {
            bool exists = _unitOfWork.Dishes
                .Find(dish => dish.Id != currentId
                    && string.Equals(dish.Name, name, StringComparison.CurrentCultureIgnoreCase))
                .Any();

            if (exists)
            {
                throw new ValidationException($"Страва «{name}» вже є в меню.");
            }
        }
    }
}
