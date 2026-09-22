var builder = WebApplication.CreateBuilder(args);

// Registra controladores y documentación OpenAPI para el entorno de desarrollo.
builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapControllers();

app.Run();
