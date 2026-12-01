using Magazyn.Client.Services;
using Magazyn.Client.UI;

var baseUrl = args.Length > 0
    ? args[0]
    : Environment.GetEnvironmentVariable("MAGAZYN_API_URL") ?? "http://localhost:5085";

using var api = new ApiClient(baseUrl);

Console.WriteLine("=== MagazynApp v1.0 – System Zarządzania Zasobami (klient konsolowy) ===");
Console.WriteLine($"Łączenie z serwerem: {baseUrl}...");

var health = await api.CheckHealthAsync();
Console.WriteLine(health.IsSuccess ? $"OK: {health.Data}" : $"UWAGA: {health.ErrorMessage}");

while (true)
{
    Console.WriteLine();
    Console.WriteLine("--- MENU GŁÓWNE ---");
    Console.WriteLine("1. Sprawdź połączenie z serwerem");
    Console.WriteLine("2. Zarządzanie materiałami");
    Console.WriteLine("3. Zarządzanie zamówieniami");
    Console.WriteLine("4. Raport niskich stanów");
    Console.WriteLine("0. Wyjście");
    Console.Write("Wybór: ");

    var choice = Console.ReadLine()?.Trim();
    switch (choice)
    {
        case "1":
            var check = await api.CheckHealthAsync();
            Console.WriteLine(check.IsSuccess ? $"Serwer odpowiada: {check.Data}" : check.ErrorMessage);
            break;
        case "2":
            await MaterialsMenu.RunAsync(api);
            break;
        case "3":
            await OrdersMenu.RunAsync(api);
            break;
        case "4":
            var low = await api.GetLowMaterialsAsync();
            if (!low.IsSuccess)
            {
                Console.WriteLine(low.ErrorMessage);
            }
            else if (low.Data!.Count == 0)
            {
                Console.WriteLine("Wszystkie materiały mają wystarczający stan.");
            }
            else
            {
                Console.WriteLine("--- RAPORT NISKICH STANÓW ---");
                ConsoleHelpers.PrintMaterials(low.Data);
            }
            break;
        case "0":
            return;
        default:
            Console.WriteLine("Nieprawidłowa opcja.");
            break;
    }
}
