using Microsoft.AspNetCore.Mvc;

namespace TodoApi.Controllers
{
    /// <summary>
    /// Controlador para información de la API
    /// </summary>
    [ApiController]
    [Route("info")]
    public class InfoController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public InfoController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        /// <summary>
        /// Obtiene información sobre el creador de la API
        /// </summary>
        /// <returns>Mensaje con el nombre del creador</returns>
        [HttpGet]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        public ActionResult GetInfo()
        {
            // Lee la variable de entorno NOMBRE_API
            var nombreApi = _configuration["NOMBRE_API"] ?? "No especificado";
            
            return Ok(new 
            { 
                mensaje = $"API creada por: {nombreApi}"
            });
        }
    }
}
