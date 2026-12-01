using Magazyn.Client.Models;

namespace Magazyn.Client.UI;

/// <summary>Pomocnicze funkcje odczytu danych z konsoli i formatowania tabel.</summary>
public static class ConsoleHelpers
{
    public static string ReadString(string prompt, string? defaultValue = null)
    {
        var suffix = defaultValue is null ? "" : $" [{defaultValue}]";
        Console.Write($"{prompt}{suffix}: ");
        var input = Console.ReadLine()?.Trim();
        return string.IsNullOrEmpty(input) && defaultValue is not null ? defaultValue : (input ?? string.Empty);
    }

    public static bool TryReadInt(string prompt, out int value, int? defaultValue = null)
    {
        var suffix = defaultValue is null ? "" : $" [{defaultValue}]";
        Console.Write($"{prompt}{suffix}: ");
        var raw = Console.ReadLine()?.Trim();
        if (string.IsNullOrEmpty(raw) && defaultValue is not null)
        {
            value = defaultValue.Value;
            return true;
        }
        if (int.TryParse(raw, out value))
        {
            return true;
        }
        Console.WriteLine("Błąd: podaj liczbę całkowitą.");
        return false;
    }

    public static void PrintMaterials(IReadOnlyCollection<MaterialDto> items)
    {
        if (items.Count == 0)
        {
            Console.WriteLine("(brak materiałów)");
            return;
        }

        Console.WriteLine($"{"Id",-4} | {"Nazwa",-24} | {"Jedn.",-6} | {"Ilość",8} | {"Min",8} | {"Stan",-8}");
        Console.WriteLine(new string('-', 70));
        foreach (var m in items)
        {
            var status = m.Quantity < m.MinQuantity ? "NISKI!" : "OK";
            Console.WriteLine($"{m.Id,-4} | {m.Name,-24} | {m.Unit,-6} | {m.Quantity,8} | {m.MinQuantity,8} | {status,-8}");
        }
    }

    public static void PrintOrders(IReadOnlyCollection<OrderDto> items)
    {
        if (items.Count == 0)
        {
            Console.WriteLine("(brak zamówień)");
            return;
        }

        Console.WriteLine($"{"Id",-4} | {"Mat.Id",-7} | {"Ilość",8} | {"Status",-14} | {"Utworzono",-19}");
        Console.WriteLine(new string('-', 62));
        foreach (var o in items)
        {
            Console.WriteLine($"{o.Id,-4} | {o.MaterialId,-7} | {o.Quantity,8} | {o.Status,-14} | {o.CreatedAt:yyyy-MM-dd HH:mm:ss}");
        }
    }
}
