using Restaurant.BLL.Exceptions;
using Restaurant.BLL.Models;
using Restaurant.BLL.Services;

namespace Restaurant.Tests
{
    [TestClass]
    public class IngredientServiceTests
    {
        private RestaurantManager _manager = null!;

        [TestInitialize]
        public void Setup()
        {
            _manager = RestaurantManager.CreateInMemory();
        }

        [TestMethod]
        public void Add_ValidData_AssignsId()
        {
            IngredientModel first = _manager.Ingredients.Add("Картопля", "г");
            IngredientModel second = _manager.Ingredients.Add("Сметана", "мл");

            Assert.AreEqual(1, first.Id);
            Assert.AreEqual(2, second.Id);
            Assert.AreEqual(2, _manager.Ingredients.GetAll().Count);
        }

        [TestMethod]
        public void Add_DuplicateName_ThrowsValidationException()
        {
            _manager.Ingredients.Add("Картопля", "г");

            Assert.ThrowsException<ValidationException>(() => _manager.Ingredients.Add("картопля", "кг"));
        }

        [TestMethod]
        public void Add_EmptyName_ThrowsValidationException()
        {
            Assert.ThrowsException<ValidationException>(() => _manager.Ingredients.Add("  ", "г"));
        }

        [TestMethod]
        public void Update_ValidData_ChangesIngredient()
        {
            int id = _manager.Ingredients.Add("Цукор", "г").Id;

            _manager.Ingredients.Update(id, "Цукор тростинний", "кг");

            IngredientModel ingredient = _manager.Ingredients.GetById(id);
            Assert.AreEqual("Цукор тростинний", ingredient.Name);
            Assert.AreEqual("кг", ingredient.Unit);
        }

        [TestMethod]
        public void Remove_UnusedIngredient_Removes()
        {
            int id = _manager.Ingredients.Add("Цукор", "г").Id;

            _manager.Ingredients.Remove(id);

            Assert.AreEqual(0, _manager.Ingredients.GetAll().Count);
        }

        [TestMethod]
        public void Remove_IngredientUsedInDish_ThrowsEntityInUseException()
        {
            int id = _manager.Ingredients.Add("Картопля", "г").Id;
            _manager.Dishes.Add("Деруни", 85m, 15, new[] { id });

            Assert.ThrowsException<EntityInUseException>(() => _manager.Ingredients.Remove(id));
        }

        [TestMethod]
        public void GetById_UnknownId_ThrowsEntityNotFoundException()
        {
            Assert.ThrowsException<EntityNotFoundException>(() => _manager.Ingredients.GetById(42));
        }
    }
}
