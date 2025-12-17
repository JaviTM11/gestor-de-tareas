using GestorTareas.Api.Models; // Para usar TaskItem
using Microsoft.EntityFrameworkCore; // Para DbContext

namespace GestorTareas.Api.Data
{
    // DbContext representa la conexión a la base de datos
    public class AppDbContext : DbContext
    {
        // Constructor necesario para recibir opciones de configuración (DI)
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // DbSet representa la "tabla" de tareas
        // Cada TaskItem será un registro en esta colección
        public DbSet<TaskItem> Tasks => Set<TaskItem>();
    }
}
