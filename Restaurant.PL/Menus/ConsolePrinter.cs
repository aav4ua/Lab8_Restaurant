using Restaurant.BLL.Models;

namespace Restaurant.PL.Menus
{
    /// <summary>
    /// Виведення даних ресторану на консоль.
    /// </summary>
    public static class ConsolePrinter
    {
        /// <summary>
        /// Виводить заголовок розділу.
        /// </summary>
        /// <param name="title">Текст заголовка.</param>
        public static void Header(string title)
        {
            Console.WriteLine();
            Console.WriteLine($"===== {title} =====");
        }

        /// <summary>
        /// Виводить повідомлення про успішну дію.
        /// </summary>
        /// <param name="message">Текст повідомлення.</param>
        public static void Success(string message)
        {
            WriteColored($"✔ {message}", ConsoleColor.Green);
        }

        /// <summary>
        /// Виводить повідомлення про помилку.
        /// </summary>
        /// <param name="message">Текст помилки.</param>
        public static void Error(string message)
        {
            WriteColored($"✖ {message}", ConsoleColor.Red);
        }

        /// <summary>
        /// Виводить перелік інгредієнтів.
        /// </summary>
        /// <param name="ingredients">Інгредієнти для виведення.</param>
        public static void PrintIngredients(IReadOnlyList<IngredientModel> ingredients)
        {
            if (ingredients.Count == 0)
            {
                Console.WriteLine("(список порожній)");
                return;
            }

            Console.WriteLine($"{"Id",-4}{"Назва",-22}{"Од. виміру"}");
            foreach (IngredientModel ingredient in ingredients)
            {
                Console.WriteLine($"{ingredient.Id,-4}{ingredient.Name,-22}{ingredient.Unit}");
            }
        }

        /// <summary>
        /// Виводить меню (перелік страв).
        /// </summary>
        /// <param name="dishes">Страви для виведення.</param>
        public static void PrintDishes(IReadOnlyList<DishModel> dishes)
        {
            if (dishes.Count == 0)
            {
                Console.WriteLine("(меню порожнє)");
                return;
            }

            Console.WriteLine($"{"Id",-4}{"Назва",-24}{"Ціна, грн",10}{"Час, хв",9}");
            foreach (DishModel dish in dishes)
            {
                Console.WriteLine($"{dish.Id,-4}{dish.Name,-24}{dish.Price,10:0.00}{dish.CookingTimeMinutes,9}");
            }
        }

        /// <summary>
        /// Виводить детальну інформацію про страву.
        /// </summary>
        /// <param name="dish">Страва.</param>
        public static void PrintDishDetails(DishModel dish)
        {
            Console.WriteLine($"Страва #{dish.Id}: {dish.Name}");
            Console.WriteLine($"  Ціна: {dish.Price:0.00} грн");
            Console.WriteLine($"  Час приготування: {dish.CookingTimeMinutes} хв");
            string composition = dish.Ingredients.Count == 0
                ? "—"
                : string.Join(", ", dish.Ingredients.Select(ingredient => ingredient.Name));
            Console.WriteLine($"  Склад: {composition}");
        }

        /// <summary>
        /// Виводить перелік замовлень.
        /// </summary>
        /// <param name="orders">Замовлення для виведення.</param>
        public static void PrintOrders(IReadOnlyList<OrderModel> orders)
        {
            if (orders.Count == 0)
            {
                Console.WriteLine("(замовлень немає)");
                return;
            }

            Console.WriteLine($"{"Id",-4}{"Столик",-8}{"Порцій",-8}{"Сума, грн",10}  {"Створено"}");
            foreach (OrderModel order in orders)
            {
                Console.WriteLine(
                    $"{order.Id,-4}{order.TableNumber,-8}{order.DishCount,-8}{order.TotalPrice,10:0.00}  {order.CreatedAt:dd.MM.yyyy HH:mm}");
            }
        }

        /// <summary>
        /// Виводить детальну інформацію про замовлення.
        /// </summary>
        /// <param name="order">Замовлення.</param>
        public static void PrintOrderDetails(OrderModel order)
        {
            Console.WriteLine($"Замовлення #{order.Id}, столик №{order.TableNumber}, {order.CreatedAt:dd.MM.yyyy HH:mm}");
            foreach (OrderItemModel item in order.Items)
            {
                Console.WriteLine($"  [{item.DishId}] {item.DishName,-22} {item.Quantity} × {item.UnitPrice:0.00} = {item.Cost:0.00} грн");
            }

            Console.WriteLine($"  Разом порцій: {order.DishCount}");
            Console.WriteLine($"  Загальна вартість: {order.TotalPrice:0.00} грн");
        }

        /// <summary>
        /// Виводить рядок заданим кольором.
        /// </summary>
        /// <param name="text">Текст.</param>
        /// <param name="color">Колір тексту.</param>
        private static void WriteColored(string text, ConsoleColor color)
        {
            ConsoleColor previous = Console.ForegroundColor;
            Console.ForegroundColor = color;
            Console.WriteLine(text);
            Console.ForegroundColor = previous;
        }
    }
}
