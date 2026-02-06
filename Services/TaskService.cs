using TodoApi.Models;

namespace TodoApi.Services
{
    /// <summary>
    /// Servicio de gestión de tareas con almacenamiento en memoria
    /// </summary>
    public class TaskService : ITaskService
    {
        // Almacenamiento en memoria de las tareas
        private readonly List<TodoTask> _tasks = new();
        private int _nextId = 1;
        private readonly object _lock = new();

        public IEnumerable<TodoTask> GetAllTasks()
        {
            lock (_lock)
            {
                return _tasks.ToList();
            }
        }

        public TodoTask? GetTaskById(int id)
        {
            lock (_lock)
            {
                return _tasks.FirstOrDefault(t => t.Id == id);
            }
        }

        public TodoTask CreateTask(CreateTaskDto taskDto)
        {
            lock (_lock)
            {
                var task = new TodoTask
                {
                    Id = _nextId++,
                    Titulo = taskDto.Titulo,
                    Descripcion = taskDto.Descripcion,
                    Estado = EstadoTarea.Pendiente
                };

                _tasks.Add(task);
                return task;
            }
        }

        public bool UpdateTaskStatus(int id, EstadoTarea newStatus)
        {
            lock (_lock)
            {
                var task = _tasks.FirstOrDefault(t => t.Id == id);
                if (task == null)
                {
                    return false;
                }

                task.Estado = newStatus;
                return true;
            }
        }

        public bool DeleteTask(int id)
        {
            lock (_lock)
            {
                var task = _tasks.FirstOrDefault(t => t.Id == id);
                if (task == null)
                {
                    return false;
                }

                _tasks.Remove(task);
                return true;
            }
        }
    }
}
