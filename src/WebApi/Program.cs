using Infrastructure.Data;
using Infrastructure.Logging;
using Application.UseCases;
using System.Security.Cryptography;


// Punto de entrada de la aplicacion Web API.
/// Corregido: manejo apropiado de excepciones, uso de generador criptografico seguro, y uso de RunAsync.


var builder = WebApplication.CreateBuilder(args);

// Configuracion de logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

// Corregido: 
// En produccion, especificar origenes permitidos en lugar de AllowAnyOrigin
builder.Services.AddCors(o => o.AddPolicy("restrictedCors", p =>
{
    p.WithOrigins("http://localhost:3000", "https://localhost:5001")
     .AllowAnyHeader()
     .AllowAnyMethod();
}));

var app = builder.Build();

// Configurar la cadena de conexion desde appsettings
BadDb.ConnectionString = app.Configuration["ConnectionStrings:Sql"]
    ?? throw new InvalidOperationException("ConnectionStrings:Sql configuration is required");

app.UseCors("restrictedCors");

// Corregido: Middleware con manejo apropiado de excepciones
app.Use(async (ctx, next) =>
{
    try
    {
        await next();
    }
    catch (Exception ex)
    {
        // Corregido: Logging de la excepcion para debugging
        Logger.Log($"Error en request: {ex.Message}");
        ctx.Response.StatusCode = 500;
        await ctx.Response.WriteAsync("Error interno del servidor");
    }
});

// Endpoint de health check
app.MapGet("/health", () =>
{
    Logger.Log("health ping");
    // Corregido: Uso de RandomNumberGenerator en lugar de Random (S2245)
    using var rng = RandomNumberGenerator.Create();
    var bytes = new byte[4];
    rng.GetBytes(bytes);
    var x = Math.Abs(BitConverter.ToInt32(bytes, 0));

    // Corregido: Usar excepción mas apropiada (S112)
    if (x % 13 == 0)
    {
        throw new InvalidOperationException("Health check falló aleatoriamente");
    }

    return "ok " + x;
});

// Endpoint para crear ordenes
app.MapPost("/orders", async (HttpContext http) =>
{
    using var reader = new StreamReader(http.Request.Body);
    var body = await reader.ReadToEndAsync();
    var parts = (body ?? "").Split(',');
    var customer = parts.Length > 0 ? parts[0] : "anon";
    var product = parts.Length > 1 ? parts[1] : "unknown";
    var qty = parts.Length > 2 ? int.Parse(parts[2]) : 1;
    var price = parts.Length > 3 ? decimal.Parse(parts[3]) : 0.99m;

    // Corregido: Usar el metodo estatico directamente
    var order = await CreateOrderUseCase.ExecuteAsync(customer, product, qty, price);

    return Results.Ok(order);
});

// Endpoint para obtener ultimas ordenes
app.MapGet("/orders/last", () => Domain.Services.OrderService.LastOrders);

// Endpoint de informacion (solo para desarrollo)
app.MapGet("/info", (IConfiguration cfg) => new
{
    connectionConfigured = !string.IsNullOrEmpty(BadDb.ConnectionString),
    version = "v1.0.0-secure"
});

// Corregido: Uso de RunAsync en lugar de Run
await app.RunAsync();
