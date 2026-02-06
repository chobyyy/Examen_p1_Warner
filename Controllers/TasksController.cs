using Microsoft.AspNetCore.Mvc;
using TodoApi.Models;
using TodoApi.Services;

namespace TodoApi.Controllers
{
    /// <summary>
    /// Controlador para la gestión de tareas
    /// </summary>
    [ApiController]
    [Route("tasks")]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TasksController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        /// <summary>
        /// Obtiene todas las tareas
        /// </summary>
        /// <returns>Lista de todas las tareas</returns>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<TodoTask>), StatusCodes.Status200OK)]
        public ActionResult<IEnumerable<TodoTask>> GetAllTasks()
        {
            var tasks = _taskService.GetAllTasks();
            return Ok(tasks);
        }

        /// <summary>
        /// Obtiene una tarea específica por su ID
        /// </summary>
        /// <param name="id">ID de la tarea</param>
        /// <returns>La tarea solicitada</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(TodoTask), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<TodoTask> GetTaskById(int id)
        {
            var task = _taskService.GetTaskById(id);
            
            if (task == null)
            {
                return NotFound(new { message = $"Tarea con ID {id} no encontrada" });
            }

            return Ok(task);
        }

        /// <summary>
        /// Crea una nueva tarea
        /// </summary>
        /// <param name="taskDto">Datos de la tarea a crear</param>
        /// <returns>La tarea creada</returns>
        [HttpPost]
        [ProducesResponseType(typeof(TodoTask), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<TodoTask> CreateTask([FromBody] CreateTaskDto taskDto)
        {
            // Validación del modelo
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Validación adicional de título vacío
            if (string.IsNullOrWhiteSpace(taskDto.Titulo))
            {
                return BadRequest(new { message = "El título no puede estar vacío" });
            }

            var task = _taskService.CreateTask(taskDto);
            
            // Retorna 201 Created con la ubicación del recurso
            return CreatedAtAction(
                nameof(GetTaskById), 
                new { id = task.Id }, 
                task
            );
        }

        /// <summary>
        /// Actualiza el estado de una tarea
        /// </summary>
        /// <param name="id">ID de la tarea a actualizar</param>
        /// <param name="updateDto">Nuevo estado de la tarea</param>
        /// <returns>Resultado de la operación</returns>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult UpdateTaskStatus(int id, [FromBody] UpdateTaskDto updateDto)
        {
            var success = _taskService.UpdateTaskStatus(id, updateDto.Estado);
            
            if (!success)
            {
                return NotFound(new { message = $"Tarea con ID {id} no encontrada" });
            }

            return Ok(new { message = "Estado actualizado correctamente" });
        }

        /// <summary>
        /// Elimina una tarea
        /// </summary>
        /// <param name="id">ID de la tarea a eliminar</param>
        /// <returns>Resultado de la operación</returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult DeleteTask(int id)
        {
            var success = _taskService.DeleteTask(id);
            
            if (!success)
            {
                return NotFound(new { message = $"Tarea con ID {id} no encontrada" });
            }

            return Ok(new { message = "Tarea eliminada correctamente" });
        }
    }
}
