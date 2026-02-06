# 📝 ToDo API - Gestión de Tareas

API REST desarrollada en **ASP.NET Core Web API** para la gestión de tareas (ToDo List). Soporta operaciones CRUD completas con almacenamiento en memoria y está completamente dockerizada.

## 📌 Descripción del Proyecto

Esta API permite gestionar tareas con las siguientes características:
- **Id**: Identificador único autogenerado
- **Título**: Nombre de la tarea (obligatorio)
- **Descripción**: Detalles adicionales de la tarea
- **Estado**: Pendiente o Completada

## 🚀 Tecnologías Utilizadas

- **.NET 8.0**
- **ASP.NET Core Web API**
- **Swagger/OpenAPI** (documentación interactiva)
- **Docker** (contenedorización)

## 📡 Endpoints Disponibles

### Gestión de Tareas

| Método | Endpoint | Descripción | Código HTTP |
|--------|----------|-------------|-------------|
| `GET` | `/tasks` | Obtiene todas las tareas | 200 OK |
| `GET` | `/tasks/{id}` | Obtiene una tarea por ID | 200 OK, 404 Not Found |
| `POST` | `/tasks` | Crea una nueva tarea | 201 Created, 400 Bad Request |
| `PUT` | `/tasks/{id}` | Actualiza el estado de una tarea | 200 OK, 404 Not Found |
| `DELETE` | `/tasks/{id}` | Elimina una tarea | 200 OK, 404 Not Found |

### Información de la API

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| `GET` | `/info` | Muestra el creador de la API (desde variable de entorno) |

## 📋 Ejemplos de Uso

### Crear una tarea
```bash
POST /tasks
Content-Type: application/json

{
  "titulo": "Completar documentación",
  "descripcion": "Escribir el archivo README.md completo"
}
```

**Respuesta (201 Created):**
```json
{
  "id": 1,
  "titulo": "Completar documentación",
  "descripcion": "Escribir el archivo README.md completo",
  "estado": "Pendiente"
}
```

### Actualizar estado de una tarea
```bash
PUT /tasks/1
Content-Type: application/json

{
  "estado": "Completada"
}
```
**Nota:** Los valores válidos para `estado` son: `"Pendiente"` o `"Completada"` (como texto)

### Obtener información de la API
```bash
GET /info
```

**Respuesta:**
```json
{
  "mensaje": "API creada por: Ricardo López Pech"
}
```

**Nota:** El campo `estado` en todas las respuestas se muestra como texto (`"Pendiente"` o `"Completada"`) en lugar de números.

## 💻 Ejecución Local

### Prerrequisitos
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

### Pasos para ejecutar

1. **Clonar o navegar al proyecto:**
```bash
cd c:\LOPEZ_PECH_RICARDO\TodoApi
```

2. **Restaurar dependencias:**
```bash
dotnet restore
```

3. **Ejecutar la aplicación:**
```bash
dotnet run
```

4. **Acceder a Swagger:**
Abre tu navegador en: `http://localhost:5000`

### Configurar Variable de Entorno (Opcional)

**Windows (PowerShell):**
```powershell
$env:NOMBRE_API="Tu Nombre Aquí"
dotnet run
```

**Windows (CMD):**
```cmd
set NOMBRE_API=Tu Nombre Aquí
dotnet run
```

**Linux/Mac:**
```bash
export NOMBRE_API="Tu Nombre Aquí"
dotnet run
```

## 🐳 Ejecución con Docker

### Prerrequisitos
- [Docker Desktop](https://www.docker.com/products/docker-desktop/)

### Construir la imagen

```bash
cd c:\LOPEZ_PECH_RICARDO\TodoApi
docker build -t todoapi:latest .
```

### Ejecutar el contenedor

**Opción 1: Sin variable de entorno personalizada**
```bash
docker run -d -p 8080:8080 --name todoapi-container todoapi:latest
```

**Opción 2: Con variable de entorno personalizada**
```bash
docker run -d -p 8080:8080 --name todoapi-container -e NOMBRE_API="Tu Nombre Aquí" todoapi:latest
```

### Acceder a la API

- **Swagger UI:** `http://localhost:8080`
- **Endpoint de info:** `http://localhost:8080/info`
- **Tareas:** `http://localhost:8080/tasks`

### Comandos útiles de Docker

```bash
# Ver logs del contenedor
docker logs todoapi-container

# Detener el contenedor
docker stop todoapi-container

# Iniciar el contenedor
docker start todoapi-container

# Eliminar el contenedor
docker rm -f todoapi-container

# Ver imágenes
docker images

# Eliminar la imagen
docker rmi todoapi:latest
```

## 🌍 Variable de Entorno `NOMBRE_API`

La API utiliza la variable de entorno `NOMBRE_API` para personalizar el mensaje del endpoint `/info`.

### Configuración por entorno:

1. **Desarrollo local:** Modificar `appsettings.json`
2. **Variables de entorno del sistema:** Usar `export`, `set`, o `$env:` según el SO
3. **Docker:** Pasar con el flag `-e` al ejecutar el contenedor

**Valor por defecto en appsettings.json:**
```json
{
  "NOMBRE_API": "Ricardo López Pech"
}
```

## 📁 Estructura del Proyecto

```
TodoApi/
├── Controllers/
│   ├── InfoController.cs      # Endpoint /info
│   └── TasksController.cs     # Endpoints CRUD de tareas
├── Models/
│   ├── CreateTaskDto.cs       # DTO para crear tareas
│   ├── TodoTask.cs            # Modelo de tarea
│   └── UpdateTaskDto.cs       # DTO para actualizar estado
├── Properties/
│   └── launchSettings.json    # Configuración de ejecución
├── Services/
│   ├── ITaskService.cs        # Interfaz del servicio
│   └── TaskService.cs         # Implementación con almacenamiento en memoria
├── appsettings.json           # Configuración de la aplicación
├── appsettings.Development.json
├── Dockerfile                 # Configuración de contenedor
├── .dockerignore
├── Program.cs                 # Punto de entrada de la aplicación
├── TodoApi.csproj             # Archivo de proyecto
└── README.md                  # Este archivo
```

## ✅ Validaciones Implementadas

- **Título obligatorio:** No se permite crear tareas sin título
- **Título no vacío:** Se valida que el título contenga al menos un carácter
- **IDs válidos:** Se valida la existencia de tareas antes de actualizar o eliminar
- **Códigos HTTP apropiados:** 200, 201, 400, 404 según corresponda

## 🔍 Swagger / Documentación Interactiva

La API incluye **Swagger UI** habilitado tanto en desarrollo como en Docker, accesible en la raíz de la aplicación:

- **Local:** `http://localhost:5000`
- **Docker:** `http://localhost:8080`

Desde Swagger puedes:
- Ver todos los endpoints disponibles
- Probar las operaciones directamente desde el navegador
- Ver los modelos de datos y respuestas

## 🛠️ Características Técnicas

- **Almacenamiento en memoria:** Los datos se mantienen mientras la aplicación está en ejecución
- **Thread-safe:** Operaciones sincronizadas para acceso concurrente seguro
- **Inyección de dependencias:** Arquitectura limpia y mantenible
- **Documentación XML:** Comentarios integrados en Swagger
- **Multi-stage build:** Dockerfile optimizado para menor tamaño de imagen

## 📝 Notas Importantes

1. **Persistencia de datos:** Como usa almacenamiento en memoria, los datos se pierden al reiniciar la aplicación o contenedor
2. **Puerto en Docker:** Por defecto usa el puerto 8080 (configurable)
3. **HTTPS:** La aplicación soporta HTTPS localmente, pero en Docker usa HTTP por simplicidad

## 👨‍💻 Autor

**Ricardo López Pech**

---

*Proyecto creado como demostración de ASP.NET Core Web API con Docker* 🚀
