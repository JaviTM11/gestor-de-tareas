// Importamos los namespaces necesarios
using GestorTareas.Api.Data;  // Para usar AppDbContext
using Microsoft.EntityFrameworkCore;  // Para configurar EF Core

var builder = WebApplication.CreateBuilder(args);

// Agregamos servicios al contenedor (Dependency Injection)
builder.Services.AddControllers();  // Permite usar Controllers en la API
builder.Services.AddEndpointsApiExplorer(); // Para Swagger
builder.Services.AddSwaggerGen(); // Para generar la documentación Swagger

// Registramos AppDbContext usando una base de datos en memoria
// Esto permite guardar tareas sin configurar una base real
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("TasksDb"));

// Habilitar CORS para que React pueda hacer peticiones al backend
builder.Services.AddCors();

var app = builder.Build();

// Configuración del pipeline de la aplicación
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();      // Activar Swagger en desarrollo
    app.UseSwaggerUI();    // Interfaz de Swagger para probar endpoints
}

app.UseHttpsRedirection(); // Redirige HTTP a HTTPS

// Permitir peticiones desde cualquier origen, método y header
app.UseCors(policy => policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
app.UseAuthorization(); // Middleware de autorización (para futuros usos)
app.MapControllers(); // Mapea los controllers a rutas
app.Run(); // Ejecuta la aplicación
