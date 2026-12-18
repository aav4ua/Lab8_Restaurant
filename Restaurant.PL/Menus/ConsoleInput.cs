using System.Globalization;

namespace Restaurant.PL.Menus
{
    /// <summary>
    /// Зчитування та перевірка введення користувача з консолі.
    /// </summary>
    public static class ConsoleInput
    {
        /// <summary>
        /// Зчитує непорожній рядок.
        /// </summary>
        /// <param name="prompt">Підказка для користувача.</param>
        /// <returns>Введений рядок.</returns>
        public static string ReadString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = ReadLineOrExit().Trim();
                if (text.Length > 0)
                {
                    return text;
                }

                ConsolePrinter.Error("Значення не може бути порожнім.");
            }
        }

        /// <summary>
        /// Зчитує рядок, який може бути порожнім.
        /// </summary>
        /// <param name="prompt">Підказка для користувача.</param>
        /// <returns>Введений рядок (можливо порожній).</returns>
        public static string ReadOptionalString(string prompt)
        {
            Console.Write(prompt);
            return ReadLineOrExit().Trim();
        }

        /// <summary>
        /// Зчитує ціле число.
        /// </summary>
        /// <param name="prompt">Підказка для користувача.</param>
        /// <returns>Введене число.</returns>
        public static int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(ReadLineOrExit().Trim(), out int value))
                {
                    return value;
                }

                ConsolePrinter.Error("Введіть ціле число.");
            }
        }

        /// <summary>
        /// Зчитує десяткове число (допускається як крапка, так і кома).
        /// </summary>
        /// <param name="prompt">Підказка для користувача.</param>
        /// <returns>Введене число.</returns>
        public static decimal ReadDecimal(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = ReadLineOrExit().Trim().Replace(',', '.');
                if (decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal value))
                {
                    return value;
                }

                ConsolePrinter.Error("Введіть число (наприклад, 125.50).");
            }
        }

        /// <summary>
        /// Зчитує список цілих чисел, розділених пробілами або комами.
        /// </summary>
        /// <param name="prompt">Підказка для користувача.</param>
        /// <returns>Введені числа.</returns>
        public static List<int> ReadIntList(string prompt)
        {
            while (true)
            {
                string text = ReadOptionalString(prompt);
                string[] parts = text.Split(new[] { ' ', ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
                var result = new List<int>();
                bool isValid = true;
                foreach (string part in parts)
                {
                    if (int.TryParse(part, out int value))
                    {
                        result.Add(value);
                    }
                    else
                    {
                        isValid = false;
                        break;
                    }
                }

                if (isValid)
                {
                    return result;
                }

                ConsolePrinter.Error("Введіть цілі числа через пробіл.");
            }
        }

        /// <summary>
        /// Зчитує рядок; якщо введення закінчилось, завершує програму.
        /// </summary>
        /// <returns>Зчитаний рядок.</returns>
        private static string ReadLineOrExit()
        {
            string? line = Console.ReadLine();
            if (line == null)
            {
                Console.WriteLine();
                Console.WriteLine("Введення завершено. До побачення!");
                Environment.Exit(0);
            }

            return line;
        }
    }
}
