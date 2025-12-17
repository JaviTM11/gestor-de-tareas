using GestorTareas.Api.Data;
using GestorTareas.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestorTareas.Api.Controllers
{
    // Controller de la API para manejar tareas
    [ApiController]
    [Route("api/[controller]")] // La ruta será /api/tasks
    public class TasksController : ControllerBase
    {
        private readonly AppDbContext _context;

        // Constructor con inyección de dependencia del DbContext
        public TasksController(AppDbContext context)
        {
            _context = context;
        }

        // GET /api/tasks → devuelve todas las tareas
        [HttpGet]
        public async Task<IActionResult> GetTasks()
            => Ok(await _context.Tasks.ToListAsync());

        // POST /api/tasks → agrega una nueva tarea
        [HttpPost]
        public async Task<IActionResult> CreateTask(TaskItem task)
        {
            _context.Tasks.Add(task); // Agrega la tarea al contexto
            await _context.SaveChangesAsync(); // Guarda cambios en memoria
            return Ok(task); // Devuelve la tarea creada
        }

        // PUT /api/tasks/{id} → alterna completada/no completada
        [HttpPut("{id}")]
        public async Task<IActionResult> ToggleTask(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null) return NotFound(); // Si no existe, 404

            task.IsCompleted = !task.IsCompleted; // Cambia el estado
            await _context.SaveChangesAsync(); // Guarda cambios
            return Ok(task); // Devuelve la tarea actualizada
        }

        // DELETE /api/tasks/{id} → elimina la tarea
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null) return NotFound(); // Si no existe, 404

            _context.Tasks.Remove(task); // Elimina del contexto
            await _context.SaveChangesAsync(); // Guarda cambios
            return NoContent(); // Devuelve 204 No Content
        }
    }
}
