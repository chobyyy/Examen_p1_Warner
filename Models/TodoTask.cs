namespace TodoApi.Models
{
    /// <summary>
    /// Representa una tarea en el sistema
    /// </summary>
    public class TodoTask
    {
        /// <summary>
        /// Identificador único de la tarea
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Título de la tarea (requerido)
        /// </summary>
        public string Titulo { get; set; } = string.Empty;

        /// <summary>
        /// Descripción detallada de la tarea
        /// </summary>
        public string Descripcion { get; set; } = string.Empty;

        /// <summary>
        /// Estado de la tarea: Pendiente o Completada
        /// </summary>
        public EstadoTarea Estado { get; set; } = EstadoTarea.Pendiente;
    }

    /// <summary>
    /// Estados posibles de una tarea
    /// </summary>
    public enum EstadoTarea
    {
        Pendiente,
        Completada
    }
}
