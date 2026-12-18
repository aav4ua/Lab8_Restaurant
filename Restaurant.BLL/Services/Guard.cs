using Restaurant.BLL.Exceptions;

namespace Restaurant.BLL.Services
{
    /// <summary>
    /// Допоміжні перевірки вхідних даних.
    /// </summary>
    internal static class Guard
    {
        /// <summary>
        /// Перевіряє, що рядок не порожній, та повертає його без зайвих пробілів.
        /// </summary>
        /// <param name="value">Рядок для перевірки.</param>
        /// <param name="fieldName">Назва поля для повідомлення.</param>
        /// <returns>Обрізаний рядок.</returns>
        public static string NotEmpty(string? value, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ValidationException($"Поле «{fieldName}» не може бути порожнім.");
            }

            return value.Trim();
        }

        /// <summary>
        /// Перевіряє, що число додатне.
        /// </summary>
        /// <param name="value">Число для перевірки.</param>
        /// <param name="fieldName">Назва поля для повідомлення.</param>
        public static void Positive(decimal value, string fieldName)
        {
            if (value <= 0)
            {
                throw new ValidationException($"Поле «{fieldName}» має бути більшим за нуль.");
            }
        }

        /// <summary>
        /// Перевіряє, що число невід'ємне.
        /// </summary>
        /// <param name="value">Число для перевірки.</param>
        /// <param name="fieldName">Назва поля для повідомлення.</param>
        public static void NotNegative(decimal value, string fieldName)
        {
            if (value < 0)
            {
                throw new ValidationException($"Поле «{fieldName}» не може бути від'ємним.");
            }
        }
    }
}
