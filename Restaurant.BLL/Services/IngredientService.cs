using Restaurant.BLL.Exceptions;
using Restaurant.BLL.Models;
using Restaurant.DAL.Entities;
using Restaurant.DAL.Interfaces;

namespace Restaurant.BLL.Services
{
    /// <summary>
    /// Сервіс керування інгредієнтами.
    /// </summary>
    public class IngredientService
    {
        private readonly IUnitOfWork _unitOfWork;

        /// <summary>
        /// Створює сервіс інгредієнтів.
        /// </summary>
        /// <param name="unitOfWork">Доступ до даних.</param>
        public IngredientService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        }

        /// <summary>
        /// Додає новий інгредієнт.
        /// </summary>
        /// <param name="name">Назва інгредієнта.</param>
        /// <param name="unit">Одиниця виміру.</param>
        /// <returns>Модель доданого інгредієнта.</returns>
        public IngredientModel Add(string name, string unit)
        {
            string checkedName = Guard.NotEmpty(name, "Назва");
            string checkedUnit = Guard.NotEmpty(unit, "Одиниця виміру");
            EnsureNameIsUnique(checkedName, 0);

            var ingredient = new Ingredient { Name = checkedName, Unit = checkedUnit };
            _unitOfWork.Ingredients.Add(ingredient);
            _unitOfWork.Save();
            return ModelMapper.ToModel(ingredient);
        }

        /// <summary>
        /// Видаляє інгредієнт, якщо він не входить до складу жодної страви.
        /// </summary>
        /// <param name="id">Ідентифікатор інгредієнта.</param>
        public void Remove(int id)
        {
            GetEntity(id);
            List<string> usedIn = _unitOfWork.Dishes
                .Find(dish => dish.IngredientIds.Contains(id))
                .Select(dish => dish.Name)
                .ToList();

            if (usedIn.Count > 0)
            {
                throw new EntityInUseException(
                    $"Інгредієнт не можна видалити: він входить до складу страв ({string.Join(", ", usedIn)}).");
            }

            _unitOfWork.Ingredients.Remove(id);
            _unitOfWork.Save();
        }

        /// <summary>
        /// Змінює дані інгредієнта.
        /// </summary>
        /// <param name="id">Ідентифікатор інгредієнта.</param>
        /// <param name="name">Нова назва.</param>
        /// <param name="unit">Нова одиниця виміру.</param>
        /// <returns>Модель зміненого інгредієнта.</returns>
        public IngredientModel Update(int id, string name, string unit)
        {
            Ingredient ingredient = GetEntity(id);
            string checkedName = Guard.NotEmpty(name, "Назва");
            string checkedUnit = Guard.NotEmpty(unit, "Одиниця виміру");
            EnsureNameIsUnique(checkedName, id);

            ingredient.Name = checkedName;
            ingredient.Unit = checkedUnit;
            _unitOfWork.Ingredients.Update(ingredient);
            _unitOfWork.Save();
            return ModelMapper.ToModel(ingredient);
        }

        /// <summary>
        /// Повертає перелік усіх інгредієнтів, упорядкований за назвою.
        /// </summary>
        /// <returns>Колекція моделей інгредієнтів.</returns>
        public IReadOnlyList<IngredientModel> GetAll()
        {
            return _unitOfWork.Ingredients.GetAll()
                .OrderBy(ingredient => ingredient.Name)
                .Select(ModelMapper.ToModel)
                .ToList();
        }

        /// <summary>
        /// Повертає інгредієнт за ідентифікатором.
        /// </summary>
        /// <param name="id">Ідентифікатор інгредієнта.</param>
        /// <returns>Модель інгредієнта.</returns>
        public IngredientModel GetById(int id)
        {
            return ModelMapper.ToModel(GetEntity(id));
        }

        /// <summary>
        /// Знаходить сутність інгредієнта або кидає виняток.
        /// </summary>
        /// <param name="id">Ідентифікатор інгредієнта.</param>
        /// <returns>Сутність інгредієнта.</returns>
        private Ingredient GetEntity(int id)
        {
            return _unitOfWork.Ingredients.GetById(id) ?? throw new EntityNotFoundException("Інгредієнт", id);
        }

        /// <summary>
        /// Перевіряє, що інгредієнта з такою назвою ще немає.
        /// </summary>
        /// <param name="name">Назва для перевірки.</param>
        /// <param name="currentId">Ідентифікатор інгредієнта, який змінюється (0 для нового).</param>
        private void EnsureNameIsUnique(string name, int currentId)
        {
            bool exists = _unitOfWork.Ingredients
                .Find(ingredient => ingredient.Id != currentId
                    && string.Equals(ingredient.Name, name, StringComparison.CurrentCultureIgnoreCase))
                .Any();

            if (exists)
            {
                throw new ValidationException($"Інгредієнт «{name}» вже існує.");
            }
        }
    }
}
