namespace TodoApi.Models
{
    /// <summary>
    /// DTO para actualizar el estado de una tarea
    /// </summary>
    public class UpdateTaskDto
    {
        /// <summary>
        /// Nuevo estado de la tarea
        /// </summary>
        public EstadoTarea Estado { get; set; }
    }
}
