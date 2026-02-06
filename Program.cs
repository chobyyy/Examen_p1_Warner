using System.Text.Json.Serialization;
using TodoApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Agregar servicios al contenedor
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Configurar para que los enums se serialicen como texto en lugar de números
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

// Registrar el servicio de tareas como Singleton (para mantener datos en memoria durante la vida de la app)
builder.Services.AddSingleton<ITaskService, TaskService>();

// Configurar Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Tarea de choby",
        Version = "v1",
        Description = "Pero no le di importancia",
        Contact = new Microsoft.OpenApi.Models.OpenApiContact
        {
            Name = "Choby"
        }
    });

    // Incluir comentarios XML para documentación
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        c.IncludeXmlComments(xmlPath);
    }
});

var app = builder.Build();

// Configurar el pipeline HTTP
// Habilitar Swagger en todos los entornos (desarrollo y producción/Docker)
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Tarea de choby v1");
    c.RoutePrefix = string.Empty; // Swagger en la raíz (http://localhost:port/)
});

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
