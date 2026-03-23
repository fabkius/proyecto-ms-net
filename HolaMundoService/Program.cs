var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Endpoint GET
    app.MapGet("/api/{nombre}", (string nombre) =>
{
    return $"Hola {nombre}, bienvenido a tu microservicio 🚀";
});

app.Run();