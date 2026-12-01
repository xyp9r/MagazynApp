using Magazyn.Client.Models;
using Magazyn.Client.Services;

namespace Magazyn.Client.UI;

/// <summary>Podmenu obsługi materiałów magazynowych.</summary>
public static class MaterialsMenu
{
    public static async Task RunAsync(ApiClient api)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("--- MATERIAŁY ---");
            Console.WriteLine("1. Lista materiałów (Odśwież)");
            Console.WriteLine("2. Dodaj materiał");
            Console.WriteLine("3. Edytuj materiał");
            Console.WriteLine("4. Usuń materiał");
            Console.WriteLine("0. Powrót");
            Console.Write("Wybór: ");

            switch (Console.ReadLine()?.Trim())
            {
                case "1":
                    await ListAsync(api);
                    break;
                case "2":
                    await AddAsync(api);
                    break;
                case "3":
                    await EditAsync(api);
                    break;
                case "4":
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
        var result = await api.GetMaterialsAsync();
        if (!result.IsSuccess)
        {
            Console.WriteLine(result.ErrorMessage);
            return;
        }
        ConsoleHelpers.PrintMaterials(result.Data!);
    }

    private static async Task AddAsync(ApiClient api)
    {
        var name = ConsoleHelpers.ReadString("Nazwa");
        var unit = ConsoleHelpers.ReadString("Jednostka", "szt.");
        if (!ConsoleHelpers.TryReadInt("Ilość początkowa", out var qty)) return;
        if (!ConsoleHelpers.TryReadInt("Stan minimalny", out var minQty)) return;

        var result = await api.CreateMaterialAsync(new MaterialRequest(name, unit, qty, minQty));
        Console.WriteLine(result.IsSuccess
            ? $"Dodano materiał Id={result.Data!.Id}: {result.Data.Name} ({result.Data.Quantity} {result.Data.Unit})."
            : result.ErrorMessage);
    }

    private static async Task EditAsync(ApiClient api)
    {
        if (!ConsoleHelpers.TryReadInt("Podaj Id materiału do edycji", out var id)) return;
        var current = await api.GetMaterialAsync(id);
        if (!current.IsSuccess)
        {
            Console.WriteLine(current.ErrorMessage);
            return;
        }

        var m = current.Data!;
        var name = ConsoleHelpers.ReadString("Nazwa", m.Name);
        var unit = ConsoleHelpers.ReadString("Jednostka", m.Unit);
        if (!ConsoleHelpers.TryReadInt("Ilość", out var qty, m.Quantity)) return;
        if (!ConsoleHelpers.TryReadInt("Stan minimalny", out var minQty, m.MinQuantity)) return;

        var updated = await api.UpdateMaterialAsync(id, new MaterialRequest(name, unit, qty, minQty));
        Console.WriteLine(updated.IsSuccess
            ? $"Zaktualizowano materiał Id={updated.Data!.Id}."
            : updated.ErrorMessage);
    }

    private static async Task DeleteAsync(ApiClient api)
    {
        if (!ConsoleHelpers.TryReadInt("Podaj Id materiału do usunięcia", out var id)) return;
        var result = await api.DeleteMaterialAsync(id);
        Console.WriteLine(result.IsSuccess ? $"Usunięto materiał Id={id}." : result.ErrorMessage);
    }
}
