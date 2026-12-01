using Magazyn.Server.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Baza danych SQLite. Ścieżkę można zmienić w konfiguracji (ConnectionStrings:Default),
// co wykorzystamy w testach integracyjnych.
var connectionString = builder.Configuration.GetConnectionString("Default")
                       ?? "Data Source=magazyn.db";
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));

var app = builder.Build();

// Przy starcie tworzymy bazę danych (jeśli jeszcze nie istnieje).
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

// Prosty endpoint sprawdzający, czy serwer działa.
app.MapGet("/", () => "Magazyn.Server działa");

app.Run();

// Potrzebne, aby testy integracyjne (WebApplicationFactory<Program>) widziały klasę Program.
public partial class Program { }
