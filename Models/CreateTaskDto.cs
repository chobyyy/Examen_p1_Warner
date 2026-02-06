using System.ComponentModel.DataAnnotations;

namespace TodoApi.Models
{
    /// <summary>
    /// DTO para crear una nueva tarea
    /// </summary>
    public class CreateTaskDto
    {
        /// <summary>
        /// Título de la tarea (requerido, no puede estar vacío)
        /// </summary>
        [Required(ErrorMessage = "El título es obligatorio")]
        [MinLength(1, ErrorMessage = "El título no puede estar vacío")]
        public string Titulo { get; set; } = string.Empty;

        /// <summary>
        /// Descripción de la tarea
        /// </summary>
        public string Descripcion { get; set; } = string.Empty;
    }
}
