using Restaurant.BLL.Models;
using Restaurant.DAL.Entities;
using Restaurant.DAL.Interfaces;

namespace Restaurant.BLL.Services
{
    /// <summary>Перетворення сутностей у моделі</summary>
    internal static class ModelMapper
    {
        public static IngredientModel ToModel(Ingredient ingredient)
        {
            return new IngredientModel
            {
                Id = ingredient.Id,
                Name = ingredient.Name,
                Unit = ingredient.Unit
            };
        }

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
