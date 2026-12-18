using Restaurant.BLL.Exceptions;
using Restaurant.BLL.Models;
using Restaurant.DAL.Entities;
using Restaurant.DAL.Interfaces;

namespace Restaurant.BLL.Services
{
    /// <summary>Сервіс керування інгредієнтами</summary>
    public class IngredientService
    {
        private readonly IUnitOfWork _unitOfWork;

        public IngredientService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        }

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

        public IReadOnlyList<IngredientModel> GetAll()
        {
            return _unitOfWork.Ingredients.GetAll()
                .OrderBy(ingredient => ingredient.Name)
                .Select(ModelMapper.ToModel)
                .ToList();
        }

        public IngredientModel GetById(int id)
        {
            return ModelMapper.ToModel(GetEntity(id));
        }

        private Ingredient GetEntity(int id)
        {
            return _unitOfWork.Ingredients.GetById(id) ?? throw new EntityNotFoundException("Інгредієнт", id);
        }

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
