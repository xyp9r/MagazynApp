using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Magazyn.Server.Endpoints;
using Magazyn.Server.Models;

namespace Magazyn.Tests;

public class OrdersEndpointsTests
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    [Fact]
    public async Task CompletingOrder_IncreasesMaterialStockOnlyOnce()
    {
        using var factory = new MagazynApiFactory();
        using var client = factory.CreateClient();

        var matResp = await client.PostAsJsonAsync("/api/materials",
            new MaterialRequest("Profil ALU", "m", 10, 5));
        var material = await matResp.Content.ReadFromJsonAsync<Material>();

        var ordResp = await client.PostAsJsonAsync("/api/orders",
            new OrderRequest(material!.Id, 15));
        Assert.Equal(HttpStatusCode.Created, ordResp.StatusCode);
        var order = await ordResp.Content.ReadFromJsonAsync<OrderResponse>(JsonOptions);
        Assert.Equal(OrderStatus.Nowe, order!.Status);

        var complete = await client.PutAsJsonAsync($"/api/orders/{order.Id}/status",
            new OrderStatusRequest("Zrealizowane"));
        Assert.Equal(HttpStatusCode.OK, complete.StatusCode);

        var updatedMaterial = await client.GetFromJsonAsync<Material>($"/api/materials/{material.Id}");
        Assert.Equal(25, updatedMaterial!.Quantity);

        // Ponowna realizacja musi zwrócić 409 i nie może ponownie zwiększyć stanu.
        var secondComplete = await client.PutAsJsonAsync($"/api/orders/{order.Id}/status",
            new OrderStatusRequest("Zrealizowane"));
        Assert.Equal(HttpStatusCode.Conflict, secondComplete.StatusCode);

        var materialAfterRetry = await client.GetFromJsonAsync<Material>($"/api/materials/{material.Id}");
        Assert.Equal(25, materialAfterRetry!.Quantity);
    }

    [Fact]
    public async Task CancelledOrder_CannotBeCompleted()
    {
        using var factory = new MagazynApiFactory();
        using var client = factory.CreateClient();

        var matResp = await client.PostAsJsonAsync("/api/materials",
            new MaterialRequest("Przewód", "m", 20, 5));
        var material = await matResp.Content.ReadFromJsonAsync<Material>();

        var ordResp = await client.PostAsJsonAsync("/api/orders",
            new OrderRequest(material!.Id, 10));
        var order = await ordResp.Content.ReadFromJsonAsync<OrderResponse>(JsonOptions);

        var cancel = await client.PutAsJsonAsync($"/api/orders/{order!.Id}/status",
            new OrderStatusRequest("Anulowane"));
        Assert.Equal(HttpStatusCode.OK, cancel.StatusCode);

        var completeAfterCancel = await client.PutAsJsonAsync($"/api/orders/{order.Id}/status",
            new OrderStatusRequest("Zrealizowane"));
        Assert.Equal(HttpStatusCode.Conflict, completeAfterCancel.StatusCode);
    }

    [Fact]
    public async Task CreateOrder_WithInvalidQuantityOrMissingMaterial_ReturnsExpectedError()
    {
        using var factory = new MagazynApiFactory();
        using var client = factory.CreateClient();

        var badQty = await client.PostAsJsonAsync("/api/orders", new OrderRequest(1, 0));
        Assert.Equal(HttpStatusCode.BadRequest, badQty.StatusCode);

        var missingMat = await client.PostAsJsonAsync("/api/orders", new OrderRequest(999, 5));
        Assert.Equal(HttpStatusCode.NotFound, missingMat.StatusCode);
    }

    [Fact]
    public async Task DeleteMaterialWithOrders_ReturnsConflict()
    {
        using var factory = new MagazynApiFactory();
        using var client = factory.CreateClient();

        var matResp = await client.PostAsJsonAsync("/api/materials",
            new MaterialRequest("Nakrętka", "szt.", 10, 5));
        var material = await matResp.Content.ReadFromJsonAsync<Material>();

        await client.PostAsJsonAsync("/api/orders", new OrderRequest(material!.Id, 5));

        var deleteResp = await client.DeleteAsync($"/api/materials/{material.Id}");
        Assert.Equal(HttpStatusCode.Conflict, deleteResp.StatusCode);
    }
}
