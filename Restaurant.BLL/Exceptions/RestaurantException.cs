namespace Restaurant.BLL.Exceptions
{
    /// <summary>Базовий виняток бізнес-логіки ресторану</summary>
    public class RestaurantException : Exception
    {
        public RestaurantException(string message) : base(message)
        {
        }
    }

    /// <summary>Виняток: шукану сутність не знайдено</summary>
    public class EntityNotFoundException : RestaurantException
    {
        public EntityNotFoundException(string entityName, int id)
            : base($"{entityName} з Id = {id} не знайдено.")
        {
        }
    }

    /// <summary>Виняток: вхідні дані не пройшли перевірку</summary>
    public class ValidationException : RestaurantException
    {
        public ValidationException(string message) : base(message)
        {
        }
    }

    /// <summary>Сутність використовується і не може бути видалена</summary>
    public class EntityInUseException : RestaurantException
    {
        public EntityInUseException(string message) : base(message)
        {
        }
    }
}
