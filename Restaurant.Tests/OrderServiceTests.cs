using Restaurant.BLL.Exceptions;
using Restaurant.BLL.Models;
using Restaurant.BLL.Services;

namespace Restaurant.Tests
{
    [TestClass]
    public class OrderServiceTests
    {
        private RestaurantManager _manager = null!;
        private int _borschId;
        private int _derunyId;

        [TestInitialize]
        public void Setup()
        {
            _manager = RestaurantManager.CreateInMemory();
            int beet = _manager.Ingredients.Add("Буряк", "г").Id;
            int potato = _manager.Ingredients.Add("Картопля", "г").Id;
            _borschId = _manager.Dishes.Add("Борщ", 120m, 25, new[] { beet, potato }).Id;
            _derunyId = _manager.Dishes.Add("Деруни", 85m, 15, new[] { potato }).Id;
        }

        [TestMethod]
        public void Add_CalculatesTotalPrice()
        {
            OrderModel order = _manager.Orders.Add(3, new Dictionary<int, int> { [_borschId] = 2, [_derunyId] = 1 });

            Assert.AreEqual(325m, order.TotalPrice);
            Assert.AreEqual(3, order.DishCount);
        }

        [TestMethod]
        public void Add_NoDishes_ThrowsValidationException()
        {
            Assert.ThrowsException<ValidationException>(() => _manager.Orders.Add(3, new Dictionary<int, int>()));
        }

        [TestMethod]
        public void ChangeDishQuantity_RecalculatesTotal()
        {
            int id = _manager.Orders.Add(3, new Dictionary<int, int> { [_borschId] = 2, [_derunyId] = 1 }).Id;

            OrderModel changed = _manager.Orders.ChangeDishQuantity(id, _derunyId, 3);
            Assert.AreEqual(495m, changed.TotalPrice);

            OrderModel removed = _manager.Orders.ChangeDishQuantity(id, _borschId, 0);
            Assert.AreEqual(1, removed.Items.Count);
            Assert.AreEqual(255m, removed.TotalPrice);
        }

        [TestMethod]
        public void ChangeTotalPriceAndTable_UpdatesOrder()
        {
            int id = _manager.Orders.Add(3, new Dictionary<int, int> { [_borschId] = 1 }).Id;

            _manager.Orders.ChangeTotalPrice(id, 100m);
            _manager.Orders.ChangeTableNumber(id, 7);

            OrderModel order = _manager.Orders.GetById(id);
            Assert.AreEqual(100m, order.TotalPrice);
            Assert.AreEqual(7, order.TableNumber);
        }

        [TestMethod]
        public void ChangeTableNumber_Zero_ThrowsValidationException()
        {
            int id = _manager.Orders.Add(3, new Dictionary<int, int> { [_borschId] = 1 }).Id;

            Assert.ThrowsException<ValidationException>(() => _manager.Orders.ChangeTableNumber(id, 0));
        }

        [TestMethod]
        public void Remove_ExistingOrder_Removes()
        {
            int id = _manager.Orders.Add(3, new Dictionary<int, int> { [_borschId] = 1 }).Id;

            _manager.Orders.Remove(id);

            Assert.ThrowsException<EntityNotFoundException>(() => _manager.Orders.GetById(id));
        }

        [TestMethod]
        public void SearchOrders_ByDishNameAndTable_FindsOrders()
        {
            _manager.Orders.Add(3, new Dictionary<int, int> { [_borschId] = 1 });
            _manager.Orders.Add(5, new Dictionary<int, int> { [_derunyId] = 2 });

            Assert.AreEqual(1, _manager.Search.SearchOrders("борщ").Count);
            Assert.AreEqual(5, _manager.Search.SearchOrders("5")[0].TableNumber);
        }

        [TestMethod]
        public void SearchIngredients_IgnoresCase()
        {
            IReadOnlyList<IngredientModel> found = _manager.Search.SearchIngredients("КАРТ");

            Assert.AreEqual(1, found.Count);
            Assert.AreEqual("Картопля", found[0].Name);
        }
    }
}
