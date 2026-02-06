using TodoApi.Models;

namespace TodoApi.Services
{
    /// <summary>
    /// Interfaz para el servicio de gestión de tareas
    /// </summary>
    public interface ITaskService
    {
        /// <summary>
        /// Obtiene todas las tareas
        /// </summary>
        IEnumerable<TodoTask> GetAllTasks();

        /// <summary>
        /// Obtiene una tarea por su ID
        /// </summary>
        TodoTask? GetTaskById(int id);

        /// <summary>
        /// Crea una nueva tarea
        /// </summary>
        TodoTask CreateTask(CreateTaskDto taskDto);

        /// <summary>
        /// Actualiza el estado de una tarea
        /// </summary>
        bool UpdateTaskStatus(int id, EstadoTarea newStatus);

        /// <summary>
        /// Elimina una tarea
        /// </summary>
        bool DeleteTask(int id);
    }
}
