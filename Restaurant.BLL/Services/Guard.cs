using Restaurant.BLL.Exceptions;

namespace Restaurant.BLL.Services
{
    /// <summary>Допоміжні перевірки вхідних даних</summary>
    internal static class Guard
    {
        public static string NotEmpty(string? value, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ValidationException($"Поле «{fieldName}» не може бути порожнім.");
            }

            return value.Trim();
        }

        public static void Positive(decimal value, string fieldName)
        {
            if (value <= 0)
            {
                throw new ValidationException($"Поле «{fieldName}» має бути більшим за нуль.");
            }
        }

        public static void NotNegative(decimal value, string fieldName)
        {
            if (value < 0)
            {
                throw new ValidationException($"Поле «{fieldName}» не може бути від'ємним.");
            }
        }
    }
}
