using Magazyn.Client.Models;
using Magazyn.Client.Services;

namespace Magazyn.Client.UI;

/// <summary>Podmenu obsługi zamówień dostaw.</summary>
public static class OrdersMenu
{
    public static async Task RunAsync(ApiClient api)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("--- ZAMÓWIENIA ---");
            Console.WriteLine("1. Lista zamówień (Odśwież)");
            Console.WriteLine("2. Nowe zamówienie");
            Console.WriteLine("3. Zrealizuj zamówienie (zwiększa stan)");
            Console.WriteLine("4. Anuluj zamówienie");
            Console.WriteLine("5. Usuń zamówienie");
            Console.WriteLine("0. Powrót");
            Console.Write("Wybór: ");

            switch (Console.ReadLine()?.Trim())
            {
                case "1":
                    await ListAsync(api);
                    break;
                case "2":
                    await CreateAsync(api);
                    break;
                case "3":
                    await ChangeStatusAsync(api, "Zrealizowane");
                    break;
                case "4":
                    await ChangeStatusAsync(api, "Anulowane");
                    break;
                case "5":
                    await DeleteAsync(api);
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Nieprawidłowa opcja.");
                    break;
            }
        }
    }

    private static async Task ListAsync(ApiClient api)
    {
        var result = await api.GetOrdersAsync();
        if (!result.IsSuccess)
        {
            Console.WriteLine(result.ErrorMessage);
            return;
        }
        ConsoleHelpers.PrintOrders(result.Data!);
    }

    private static async Task CreateAsync(ApiClient api)
    {
        if (!ConsoleHelpers.TryReadInt("Id materiału", out var materialId)) return;
        if (!ConsoleHelpers.TryReadInt("Zamawiana ilość", out var quantity)) return;

        var result = await api.CreateOrderAsync(new OrderRequest(materialId, quantity));
        Console.WriteLine(result.IsSuccess
            ? $"Utworzono zamówienie Id={result.Data!.Id} (status: {result.Data.Status})."
            : result.ErrorMessage);
    }

    private static async Task ChangeStatusAsync(ApiClient api, string targetStatus)
    {
        if (!ConsoleHelpers.TryReadInt("Podaj Id zamówienia", out var id)) return;
        var result = await api.UpdateOrderStatusAsync(id, targetStatus);
        Console.WriteLine(result.IsSuccess
            ? $"Zmieniono status zamówienia Id={result.Data!.Id} na {result.Data.Status}."
            : result.ErrorMessage);
    }

    private static async Task DeleteAsync(ApiClient api)
    {
        if (!ConsoleHelpers.TryReadInt("Podaj Id zamówienia do usunięcia", out var id)) return;
        var result = await api.DeleteOrderAsync(id);
        Console.WriteLine(result.IsSuccess ? $"Usunięto zamówienie Id={id}." : result.ErrorMessage);
    }
}
