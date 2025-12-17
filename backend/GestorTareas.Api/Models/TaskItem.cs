namespace GestorTareas.Api.Models
{
    // Clase que representa cada tarea
    public class TaskItem
    {
        public int Id { get; set; }          // Identificador único de la tarea
        public string? Title { get; set; }   // Título o descripción de la tarea
        public bool IsCompleted { get; set; } = false; // Estado de completada (false por defecto)
    }
}
