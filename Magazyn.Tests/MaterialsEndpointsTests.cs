using System.Net;
using System.Net.Http.Json;
using Magazyn.Server.Endpoints;
using Magazyn.Server.Models;

namespace Magazyn.Tests;

public class MaterialsEndpointsTests
{
    [Fact]
    public async Task CreateAndGetMaterial_ReturnsCreatedAndPersistedItem()
    {
        using var factory = new MagazynApiFactory();
        using var client = factory.CreateClient();

        var create = await client.PostAsJsonAsync("/api/materials",
            new MaterialRequest("Śruba M6", "szt.", 15, 10));

        Assert.Equal(HttpStatusCode.Created, create.StatusCode);
        var created = await create.Content.ReadFromJsonAsync<Material>();
        Assert.NotNull(created);
        Assert.Equal("Śruba M6", created.Name);

        var list = await client.GetFromJsonAsync<List<Material>>("/api/materials");
        Assert.NotNull(list);
        Assert.Single(list);
        Assert.Equal(15, list[0].Quantity);
    }

    [Theory]
    [InlineData("", 10, 5)]
    [InlineData("   ", 10, 5)]
    [InlineData("Kabel", -1, 5)]
    [InlineData("Kabel", 10, -2)]
    public async Task CreateMaterial_WithInvalidData_ReturnsBadRequest(string name, int qty, int minQty)
    {
        using var factory = new MagazynApiFactory();
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/materials",
            new MaterialRequest(name, "szt.", qty, minQty));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetLowStock_ReturnsOnlyMaterialsBelowMinimum()
    {
        using var factory = new MagazynApiFactory();
        using var client = factory.CreateClient();

        await client.PostAsJsonAsync("/api/materials", new MaterialRequest("Niski", "szt.", 3, 10));
        await client.PostAsJsonAsync("/api/materials", new MaterialRequest("Równy", "szt.", 10, 10));
        await client.PostAsJsonAsync("/api/materials", new MaterialRequest("Wysoki", "szt.", 25, 10));

        var low = await client.GetFromJsonAsync<List<Material>>("/api/materials/low");

        Assert.NotNull(low);
        var item = Assert.Single(low);
        Assert.Equal("Niski", item.Name);
    }

    [Fact]
    public async Task UpdateAndDeleteMaterial_WorksAndReturnsNotFoundAfterDelete()
    {
        using var factory = new MagazynApiFactory();
        using var client = factory.CreateClient();

        var create = await client.PostAsJsonAsync("/api/materials",
            new MaterialRequest("Blacha", "kg", 10, 5));
        var created = await create.Content.ReadFromJsonAsync<Material>();

        var update = await client.PutAsJsonAsync($"/api/materials/{created!.Id}",
            new MaterialRequest("Blacha stalowa", "kg", 30, 5));
        Assert.Equal(HttpStatusCode.OK, update.StatusCode);

        var updated = await update.Content.ReadFromJsonAsync<Material>();
        Assert.Equal("Blacha stalowa", updated!.Name);
        Assert.Equal(30, updated.Quantity);

        var delete = await client.DeleteAsync($"/api/materials/{created.Id}");
        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);

        var getAfter = await client.GetAsync($"/api/materials/{created.Id}");
        Assert.Equal(HttpStatusCode.NotFound, getAfter.StatusCode);
    }
}
