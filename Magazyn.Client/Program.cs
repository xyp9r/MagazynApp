using Magazyn.Client.Services;

var baseUrl = args.Length > 0
    ? args[0]
    : Environment.GetEnvironmentVariable("MAGAZYN_API_URL") ?? "http://localhost:5085";

using var api = new ApiClient(baseUrl);

Console.WriteLine("=== MagazynApp – Klient konsolowy ===");
Console.WriteLine($"Łączenie z serwerem: {baseUrl}...");

var health = await api.CheckHealthAsync();
Console.WriteLine(health.IsSuccess ? $"OK: {health.Data}" : $"UWAGA: {health.ErrorMessage}");

while (true)
{
    Console.WriteLine();
    Console.WriteLine("--- MENU GŁÓWNE ---");
    Console.WriteLine("1. Sprawdź połączenie z serwerem");
    Console.WriteLine("2. Zarządzanie materiałami (wkrótce)");
    Console.WriteLine("3. Zarządzanie zamówieniami (wkrótce)");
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
            Console.WriteLine("Moduł materiałów zostanie dodany w gałęzi feature/client-materials.");
            break;
        case "3":
            Console.WriteLine("Moduł zamówień zostanie dodany w gałęzi feature/client-orders.");
            break;
        case "0":
            return;
        default:
            Console.WriteLine("Nieprawidłowa opcja.");
            break;
    }
}
