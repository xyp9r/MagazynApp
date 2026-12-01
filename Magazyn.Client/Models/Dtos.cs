namespace Magazyn.Client.Models;

/// <summary>Reprezentacja materiału odbierana z API.</summary>
public record MaterialDto(int Id, string Name, string Unit, int Quantity, int MinQuantity);

/// <summary>Dane do utworzenia lub edycji materiału.</summary>
public record MaterialRequest(string Name, string Unit, int Quantity, int MinQuantity);

/// <summary>Reprezentacja zamówienia odbierana z API.</summary>
public record OrderDto(int Id, int MaterialId, int Quantity, string Status, DateTime CreatedAt);

/// <summary>Dane do utworzenia nowego zamówienia.</summary>
public record OrderRequest(int MaterialId, int Quantity);

/// <summary>Dane do zmiany statusu zamówienia.</summary>
public record OrderStatusRequest(string Status);

/// <summary>Wynik wywołania API (wartość albo komunikat błędu).</summary>
public record ApiResult<T>(bool IsSuccess, T? Data, string? ErrorMessage)
{
    public static ApiResult<T> Ok(T data) => new(true, data, null);
    public static ApiResult<T> Fail(string error) => new(false, default, error);
}
