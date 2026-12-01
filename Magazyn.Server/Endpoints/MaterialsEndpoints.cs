using Magazyn.Server.Data;
using Magazyn.Server.Models;
using Microsoft.EntityFrameworkCore;

namespace Magazyn.Server.Endpoints;

/// <summary>Dane wejściowe przy tworzeniu i aktualizacji materiału.</summary>
public record MaterialRequest(string Name, string? Unit, int Quantity, int MinQuantity);

/// <summary>Endpointy REST API do zarządzania materiałami w magazynie.</summary>
public static class MaterialsEndpoints
{
    public static RouteGroupBuilder MapMaterialsEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/materials").WithTags("Materials");

        group.MapGet("/", GetAllAsync);
        group.MapGet("/low", GetLowStockAsync);
        group.MapGet("/{id:int}", GetByIdAsync);
        group.MapPost("/", CreateAsync);
        group.MapPut("/{id:int}", UpdateAsync);
        group.MapDelete("/{id:int}", DeleteAsync);

        return group;
    }

    private static async Task<IResult> GetAllAsync(AppDbContext db)
    {
        var materials = await db.Materials.OrderBy(m => m.Id).ToListAsync();
        return Results.Ok(materials);
    }

    private static async Task<IResult> GetLowStockAsync(AppDbContext db)
    {
        var low = await db.Materials
            .Where(m => m.Quantity < m.MinQuantity)
            .OrderBy(m => m.Id)
            .ToListAsync();
        return Results.Ok(low);
    }

    private static async Task<IResult> GetByIdAsync(int id, AppDbContext db)
    {
        var material = await db.Materials.FindAsync(id);
        return material is null ? Results.NotFound() : Results.Ok(material);
    }

    private static async Task<IResult> CreateAsync(MaterialRequest request, AppDbContext db)
    {
        var error = Validate(request);
        if (error is not null)
        {
            return Results.BadRequest(new { error });
        }

        var material = new Material
        {
            Name = request.Name.Trim(),
            Unit = NormalizeUnit(request.Unit),
            Quantity = request.Quantity,
            MinQuantity = request.MinQuantity
        };

        db.Materials.Add(material);
        await db.SaveChangesAsync();

        return Results.Created($"/api/materials/{material.Id}", material);
    }

    private static async Task<IResult> UpdateAsync(int id, MaterialRequest request, AppDbContext db)
    {
        var error = Validate(request);
        if (error is not null)
        {
            return Results.BadRequest(new { error });
        }

        var material = await db.Materials.FindAsync(id);
        if (material is null)
        {
            return Results.NotFound();
        }

        material.Name = request.Name.Trim();
        material.Unit = NormalizeUnit(request.Unit);
        material.Quantity = request.Quantity;
        material.MinQuantity = request.MinQuantity;

        await db.SaveChangesAsync();
        return Results.Ok(material);
    }

    private static async Task<IResult> DeleteAsync(int id, AppDbContext db)
    {
        var material = await db.Materials.FindAsync(id);
        if (material is null)
        {
            return Results.NotFound();
        }

        var hasOrders = await db.Orders.AnyAsync(o => o.MaterialId == id);
        if (hasOrders)
        {
            return Results.Conflict(new { error = "Nie można usunąć materiału, który ma powiązane zamówienia." });
        }

        db.Materials.Remove(material);
        await db.SaveChangesAsync();
        return Results.NoContent();
    }

    private static string? Validate(MaterialRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return "Nazwa materiału jest wymagana.";
        }
        if (request.Name.Trim().Length > 100)
        {
            return "Nazwa materiału może mieć maksymalnie 100 znaków.";
        }
        if (NormalizeUnit(request.Unit).Length > 20)
        {
            return "Jednostka miary może mieć maksymalnie 20 znaków.";
        }
        if (request.Quantity < 0)
        {
            return "Ilość materiału nie może być ujemna.";
        }
        if (request.MinQuantity < 0)
        {
            return "Minimalna ilość nie może być ujemna.";
        }
        return null;
    }

    private static string NormalizeUnit(string? unit) =>
        string.IsNullOrWhiteSpace(unit) ? "szt." : unit.Trim();
}
