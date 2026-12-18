namespace Restaurant.BLL.Exceptions
{
    /// <summary>
    /// Базовий виняток бізнес-логіки ресторану.
    /// </summary>
    public class RestaurantException : Exception
    {
        /// <summary>
        /// Створює виняток із заданим повідомленням.
        /// </summary>
        /// <param name="message">Текст повідомлення.</param>
        public RestaurantException(string message) : base(message)
        {
        }
    }

    /// <summary>
    /// Виняток: шукану сутність не знайдено.
    /// </summary>
    public class EntityNotFoundException : RestaurantException
    {
        /// <summary>
        /// Створює виняток для сутності заданого типу та ідентифікатора.
        /// </summary>
        /// <param name="entityName">Назва типу сутності.</param>
        /// <param name="id">Ідентифікатор, за яким виконувався пошук.</param>
        public EntityNotFoundException(string entityName, int id)
            : base($"{entityName} з Id = {id} не знайдено.")
        {
        }
    }

    /// <summary>
    /// Виняток: вхідні дані не пройшли перевірку.
    /// </summary>
    public class ValidationException : RestaurantException
    {
        /// <summary>
        /// Створює виняток із заданим повідомленням.
        /// </summary>
        /// <param name="message">Опис порушення.</param>
        public ValidationException(string message) : base(message)
        {
        }
    }

    /// <summary>
    /// Виняток: сутність не можна видалити, бо вона використовується іншими сутностями.
    /// </summary>
    public class EntityInUseException : RestaurantException
    {
        /// <summary>
        /// Створює виняток із заданим повідомленням.
        /// </summary>
        /// <param name="message">Опис залежності.</param>
        public EntityInUseException(string message) : base(message)
        {
        }
    }
}
