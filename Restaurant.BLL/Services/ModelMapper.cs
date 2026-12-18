using Restaurant.BLL.Models;
using Restaurant.DAL.Entities;
using Restaurant.DAL.Interfaces;

namespace Restaurant.BLL.Services
{
    /// <summary>
    /// Перетворює сутності рівня доступу до даних у моделі бізнес-логіки.
    /// </summary>
    internal static class ModelMapper
    {
        /// <summary>
        /// Перетворює інгредієнт у модель.
        /// </summary>
        /// <param name="ingredient">Сутність інгредієнта.</param>
        /// <returns>Модель інгредієнта.</returns>
        public static IngredientModel ToModel(Ingredient ingredient)
        {
            return new IngredientModel
            {
                Id = ingredient.Id,
                Name = ingredient.Name,
                Unit = ingredient.Unit
            };
        }

        /// <summary>
        /// Перетворює страву у модель разом зі складом.
        /// </summary>
        /// <param name="dish">Сутність страви.</param>
        /// <param name="unitOfWork">Доступ до даних для отримання інгредієнтів.</param>
        /// <returns>Модель страви.</returns>
        public static DishModel ToModel(Dish dish, IUnitOfWork unitOfWork)
        {
            List<IngredientModel> ingredients = dish.IngredientIds
                .Select(unitOfWork.Ingredients.GetById)
                .Where(ingredient => ingredient != null)
                .Select(ingredient => ToModel(ingredient!))
                .ToList();

            return new DishModel
            {
                Id = dish.Id,
                Name = dish.Name,
                Price = dish.Price,
                CookingTimeMinutes = dish.CookingTimeMinutes,
                Ingredients = ingredients
            };
        }

        /// <summary>
        /// Перетворює замовлення у модель з назвами та цінами страв.
        /// </summary>
        /// <param name="order">Сутність замовлення.</param>
        /// <param name="unitOfWork">Доступ до даних для отримання страв.</param>
        /// <returns>Модель замовлення.</returns>
        public static OrderModel ToModel(Order order, IUnitOfWork unitOfWork)
        {
            List<OrderItemModel> items = order.Items
                .Select(item =>
                {
                    Dish? dish = unitOfWork.Dishes.GetById(item.DishId);
                    return new OrderItemModel
                    {
                        DishId = item.DishId,
                        DishName = dish?.Name ?? "(страву видалено)",
                        UnitPrice = dish?.Price ?? 0m,
                        Quantity = item.Quantity
                    };
                })
                .ToList();

            return new OrderModel
            {
                Id = order.Id,
                TableNumber = order.TableNumber,
                Items = items,
                TotalPrice = order.TotalPrice,
                CreatedAt = order.CreatedAt
            };
        }
    }
}
