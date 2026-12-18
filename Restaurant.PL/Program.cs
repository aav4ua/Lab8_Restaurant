using System.Text;
using Restaurant.BLL.Services;
using Restaurant.PL;
using Restaurant.PL.Menus;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = OperatingSystem.IsWindows() ? Encoding.Unicode : Encoding.UTF8;

string dataFile = Path.Combine(AppContext.BaseDirectory, "restaurant.json");
bool isFirstRun = !File.Exists(dataFile);
RestaurantManager manager = RestaurantManager.CreateWithJsonFile(dataFile);

if (isFirstRun)
{
    DemoData.Seed(manager);
    Console.WriteLine("Створено файл даних з демонстраційними записами.");
}

Console.WriteLine($"Файл даних: {Path.GetFileName(dataFile)}");
new MainMenu(manager).Run();
Console.WriteLine("До побачення!");
