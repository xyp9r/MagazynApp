using Magazyn.Server.Data;
using Magazyn.Server.Models;
using Microsoft.EntityFrameworkCore;

namespace Magazyn.Server.Endpoints;

/// <summary>Dane wejściowe do utworzenia nowego zamówienia.</summary>
public record OrderRequest(int MaterialId, int Quantity);

/// <summary>Dane wejściowe do zmiany statusu zamówienia.</summary>
public record OrderStatusRequest(string Status);

/// <summary>Odpowiedź API reprezentująca zamówienie (bez cyklicznych referencji).</summary>
public record OrderResponse(int Id, int MaterialId, int Quantity, OrderStatus Status, DateTime CreatedAt);

/// <summary>Endpointy REST API do obsługi zamówień dostaw.</summary>
public static class OrdersEndpoints
{
    public static RouteGroupBuilder MapOrdersEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/orders").WithTags("Orders");

        group.MapGet("/", GetAllAsync);
        group.MapGet("/{id:int}", GetByIdAsync);
        group.MapPost("/", CreateAsync);
        group.MapPut("/{id:int}/status", UpdateStatusAsync);
        group.MapDelete("/{id:int}", DeleteAsync);

        return group;
    }

    private static async Task<IResult> GetAllAsync(AppDbContext db)
    {
        var orders = await db.Orders
            .OrderBy(o => o.Id)
            .Select(o => new OrderResponse(o.Id, o.MaterialId, o.Quantity, o.Status, o.CreatedAt))
            .ToListAsync();
        return Results.Ok(orders);
    }

    private static async Task<IResult> GetByIdAsync(int id, AppDbContext db)
    {
        var order = await db.Orders.FindAsync(id);
        return order is null ? Results.NotFound() : Results.Ok(ToResponse(order));
    }

    private static async Task<IResult> CreateAsync(OrderRequest request, AppDbContext db)
    {
        if (request.Quantity <= 0)
        {
            return Results.BadRequest(new { error = "Ilość w zamówieniu musi być większa od zera." });
        }

        var materialExists = await db.Materials.AnyAsync(m => m.Id == request.MaterialId);
        if (!materialExists)
        {
            return Results.NotFound(new { error = $"Nie znaleziono materiału o Id={request.MaterialId}." });
        }

        var order = new Order
        {
            MaterialId = request.MaterialId,
            Quantity = request.Quantity,
            Status = OrderStatus.Nowe,
            CreatedAt = DateTime.UtcNow
        };

        db.Orders.Add(order);
        await db.SaveChangesAsync();

        return Results.Created($"/api/orders/{order.Id}", ToResponse(order));
    }

    private static async Task<IResult> UpdateStatusAsync(int id, OrderStatusRequest request, AppDbContext db)
    {
        if (!TryParseStatus(request.Status, out var newStatus))
        {
            return Results.BadRequest(new
            {
                error = "Nieprawidłowy status. Dozwolone wartości: Nowe, Zrealizowane, Anulowane."
            });
        }

        var order = await db.Orders.FindAsync(id);
        if (order is null)
        {
            return Results.NotFound();
        }

        if (order.Status == OrderStatus.Zrealizowane)
        {
            return Results.Conflict(new { error = "Zamówienie zostało już zrealizowane i nie można zmienić jego statusu." });
        }

        if (order.Status == OrderStatus.Anulowane)
        {
            return Results.Conflict(new { error = "Anulowanego zamówienia nie można ponownie aktywować ani zrealizować." });
        }

        if (newStatus == OrderStatus.Zrealizowane)
        {
            var material = await db.Materials.FindAsync(order.MaterialId);
            if (material is null)
            {
                return Results.NotFound(new { error = "Powiązany materiał nie istnieje." });
            }
            material.Quantity += order.Quantity;
        }

        order.Status = newStatus;
        await db.SaveChangesAsync();

        return Results.Ok(ToResponse(order));
    }

    private static async Task<IResult> DeleteAsync(int id, AppDbContext db)
    {
        var order = await db.Orders.FindAsync(id);
        if (order is null)
        {
            return Results.NotFound();
        }

        db.Orders.Remove(order);
        await db.SaveChangesAsync();
        return Results.NoContent();
    }

    private static bool TryParseStatus(string? raw, out OrderStatus status)
    {
        status = default;
        if (string.IsNullOrWhiteSpace(raw) || int.TryParse(raw.Trim(), out _))
        {
            return false;
        }
        return Enum.TryParse(raw.Trim(), ignoreCase: true, out status) && Enum.IsDefined(status);
    }

    private static OrderResponse ToResponse(Order o) =>
        new(o.Id, o.MaterialId, o.Quantity, o.Status, o.CreatedAt);
}
