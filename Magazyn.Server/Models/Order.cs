namespace Magazyn.Server.Models;

/// <summary>Zamówienie dostawy materiału do magazynu.</summary>
public class Order
{
    public int Id { get; set; }

    /// <summary>Id zamawianego materiału.</summary>
    public int MaterialId { get; set; }

    public Material? Material { get; set; }

    /// <summary>Zamawiana ilość (musi być większa od zera).</summary>
    public int Quantity { get; set; }

    public OrderStatus Status { get; set; } = OrderStatus.Nowe;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
