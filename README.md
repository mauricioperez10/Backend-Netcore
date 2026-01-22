TaskManager API - .NET 10
Este es el backend del sistema de gestión de tareas, desarrollado con las últimas tecnologías de Microsoft para ofrecer alto rendimiento y seguridad.

🚀 Requisitos Previos
Para ejecutar este proyecto localmente, asegúrate de tener instalado:

.NET 10 SDK: Puedes descargarlo desde dot.net.

SQL Server: Puede ser una instancia local o un contenedor en Docker.

Herramientas de EF Core: Instala las herramientas globales para manejar migraciones:

Bash

dotnet tool install --global dotnet-ef
🛠️ Tecnologías Utilizadas
Framework: ASP.NET Core 10 (Web API).

Base de Datos: Entity Framework Core con SQL Server.

Seguridad: Autenticación y Autorización basada en JWT (JSON Web Tokens).

Documentación: Swagger / OpenAPI (Siempre activo).

CORS: Configurado para permitir cualquier origen (ideal para entornos de prueba).

⚙️ Configuración Paso a Paso
1. Clonar el repositorio
Bash

git clone https://github.com/tu-usuario/taskmanager-backend.git
cd taskmanager-backend
2. Configurar la Cadena de Conexión
Abre el archivo appsettings.json y ajusta la propiedad DefaultConnection para que apunte a tu SQL Server local:

JSON

"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=TaskManager;Trusted_Connection=True;TrustServerCertificate=True;"
}
3. Aplicar Migraciones
Ejecuta el siguiente comando para crear las tablas automáticamente en tu base de datos:

Bash

dotnet ef database update
4. Ejecutar la Aplicación
Inicia el servidor de desarrollo:

Bash

dotnet run --project TaskManager.Api
📖 Documentación de la API
Una vez que la aplicación esté corriendo, puedes acceder a la interfaz de Swagger para probar los endpoints:

URL Local: http://localhost:5000/swagger (o el puerto que te indique la terminal).

Endpoints Principales:
Autenticación: POST /api/Auth/login

Tareas: GET, POST, PUT, DELETE en /api/Tareas

Usuarios: GET, POST en /api/Usuarios

🔒 Notas de Seguridad
El proyecto utiliza CORS abierto para facilitar la integración con el frontend.

Swagger está configurado para mostrarse tanto en Desarrollo como en Producción.

Las contraseñas deben ser manejadas con hashing (se recomienda BCrypt o Identity).