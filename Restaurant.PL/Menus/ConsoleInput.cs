using System.Globalization;

namespace Restaurant.PL.Menus
{
    /// <summary>Введення з консолі</summary>
    public static class ConsoleInput
    {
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

        public static string ReadOptionalString(string prompt)
        {
            Console.Write(prompt);
            return ReadLineOrExit().Trim();
        }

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
