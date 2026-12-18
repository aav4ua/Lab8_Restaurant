using Restaurant.BLL.Exceptions;
using Restaurant.BLL.Models;
using Restaurant.BLL.Services;

namespace Restaurant.Tests
{
    /// <summary>
    /// Тести сервісу страв.
    /// </summary>
    [TestClass]
    public class DishServiceTests
    {
        private RestaurantManager _manager = null!;
        private int _potatoId;
        private int _flourId;

        /// <summary>
        /// Готує сховище з двома інгредієнтами.
        /// </summary>
        [TestInitialize]
        public void Setup()
        {
            _manager = RestaurantManager.CreateInMemory();
            _potatoId = _manager.Ingredients.Add("Картопля", "г").Id;
            _flourId = _manager.Ingredients.Add("Борошно", "г").Id;
        }

        /// <summary>
        /// Додана страва містить вказаний склад.
        /// </summary>
        [TestMethod]
        public void Add_ValidData_ContainsIngredients()
        {
            DishModel dish = _manager.Dishes.Add("Деруни", 85m, 15, new[] { _potatoId, _flourId });

            Assert.AreEqual(2, dish.Ingredients.Count);
            Assert.AreEqual(85m, dish.Price);
        }

        /// <summary>
        /// Страва з неіснуючим інгредієнтом не додається.
        /// </summary>
        [TestMethod]
        public void Add_UnknownIngredient_ThrowsEntityNotFoundException()
        {
            Assert.ThrowsException<EntityNotFoundException>(
                () => _manager.Dishes.Add("Деруни", 85m, 15, new[] { 99 }));
        }

        /// <summary>
        /// Ціна страви має бути додатною.
        /// </summary>
        [TestMethod]
        public void ChangePrice_NegativePrice_ThrowsValidationException()
        {
            int id = _manager.Dishes.Add("Деруни", 85m, 15, new[] { _potatoId }).Id;

            Assert.ThrowsException<ValidationException>(() => _manager.Dishes.ChangePrice(id, -5m));
        }

        /// <summary>
        /// Додавання та видалення інгредієнта змінює склад страви.
        /// </summary>
        [TestMethod]
        public void AddAndRemoveIngredient_ChangesComposition()
        {
            int id = _manager.Dishes.Add("Деруни", 85m, 15, new[] { _potatoId }).Id;

            Assert.AreEqual(2, _manager.Dishes.AddIngredient(id, _flourId).Ingredients.Count);
            Assert.AreEqual(1, _manager.Dishes.RemoveIngredient(id, _potatoId).Ingredients.Count);
        }

        /// <summary>
        /// Назва, ціна та час приготування змінюються.
        /// </summary>
        [TestMethod]
        public void RenameChangePriceAndTime_UpdatesDish()
        {
            int id = _manager.Dishes.Add("Деруни", 85m, 15, new[] { _potatoId }).Id;

            _manager.Dishes.Rename(id, "Деруни зі сметаною");
            _manager.Dishes.ChangePrice(id, 99.5m);
            _manager.Dishes.ChangeCookingTime(id, 18);

            DishModel dish = _manager.Dishes.GetById(id);
            Assert.AreEqual("Деруни зі сметаною", dish.Name);
            Assert.AreEqual(99.5m, dish.Price);
            Assert.AreEqual(18, dish.CookingTimeMinutes);
        }

        /// <summary>
        /// Страву, що є в замовленні, видалити не можна.
        /// </summary>
        [TestMethod]
        public void Remove_DishInOrder_ThrowsEntityInUseException()
        {
            int id = _manager.Dishes.Add("Деруни", 85m, 15, new[] { _potatoId }).Id;
            _manager.Orders.Add(1, new Dictionary<int, int> { [id] = 1 });

            Assert.ThrowsException<EntityInUseException>(() => _manager.Dishes.Remove(id));
        }
    }
}
