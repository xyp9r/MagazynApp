var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Prosty endpoint sprawdzający, czy serwer działa.
app.MapGet("/", () => "Magazyn.Server działa");

app.Run();

// Potrzebne, aby testy integracyjne (WebApplicationFactory<Program>) widziały klasę Program.
public partial class Program { }
