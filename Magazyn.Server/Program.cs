using System.Text.Json.Serialization;
using Magazyn.Server.Data;
using Magazyn.Server.Endpoints;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Enumy (np. OrderStatus) serializujemy jako napisy ("Nowe", "Zrealizowane", "Anulowane"),
// a nie liczby — zgodnie z kontraktem API.
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

// Swagger (OpenAPI) do wygodnego testowania endpointów w przeglądarce (/swagger).
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Baza danych SQLite. Ścieżkę można zmienić w konfiguracji (ConnectionStrings:Default),
// co wykorzystamy w testach integracyjnych.
var connectionString = builder.Configuration.GetConnectionString("Default")
                       ?? "Data Source=magazyn.db";
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Przy starcie tworzymy bazę danych (jeśli jeszcze nie istnieje).
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

// Prosty endpoint sprawdzający, czy serwer działa.
app.MapGet("/", () => "Magazyn.Server działa");

app.MapMaterialsEndpoints();
app.MapOrdersEndpoints();

app.Run();

// Potrzebne, aby testy integracyjne (WebApplicationFactory<Program>) widziały klasę Program.
public partial class Program { }
