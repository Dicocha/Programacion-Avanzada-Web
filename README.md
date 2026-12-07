# Proyecto 2 - Sistema de Gestión de Proyectos y Tareas

Prototipo web para la gestión de proyectos y tareas de una empresa de consultoría, con autenticación por roles, API REST y cliente MVC. La solución separa presentación, servicios y datos en una arquitectura cliente-servidor.

## Tecnologías

- .NET 8 / C#
- ASP.NET Core Web API (Minimal APIs)
- ASP.NET Core MVC (Razor Views)
- Entity Framework Core + SQL Server (LocalDB)
- Autenticación JWT (API) + Cookie Authentication (MVC)
- Swagger / OpenAPI

## Estructura del repositorio

```text
.
├── Proyecto2.sln
├── Proyecto2.Api/      # API REST: endpoints, modelos, EF Core, JWT, seed
└── Proyecto2.Mvc/      # Cliente web MVC: vistas, controladores, consumo de API
```

## Requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server LocalDB (incluido con Visual Studio) o una instancia de SQL Server
- Visual Studio 2022 / VS Code (opcional)

## Configuración

### 1) Base de datos (API)

La cadena de conexión está en `Proyecto2.Api/appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=Proyecto2;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

Si usás otra instancia de LocalDB, cambiá el nombre del servidor. Ejemplo:

```text
Server=(localdb)\Proyecto2LocalDb;Database=Proyecto2;Trusted_Connection=True;TrustServerCertificate=True;
```

Para verificar/levantar LocalDB:

```powershell
sqllocaldb info
sqllocaldb start MSSQLLocalDB
```

> La base de datos `Proyecto2` y los datos de prueba se crean automáticamente al iniciar la API (`EnsureCreated` + seed). No se requieren migraciones.

### 2) URL de la API (MVC)

El cliente MVC consume la API según `Proyecto2.Mvc/appsettings.json`:

```json
"Api": {
  "BaseUrl": "http://localhost:5080/"
}
```

Ajustá la URL si la API se ejecuta en otro puerto.

## Ejecución

Restaurar y compilar:

```bash
dotnet restore Proyecto2.sln
dotnet build Proyecto2.sln
```

Iniciar la API (terminal 1):

```bash
dotnet run --project Proyecto2.Api --launch-profile Proyecto2.Api
```

- API: `http://localhost:5080`
- Swagger: `http://localhost:5080/swagger`

Iniciar el cliente MVC (terminal 2):

```bash
dotnet run --project Proyecto2.Mvc --launch-profile Proyecto2.Mvc
```

- MVC: `http://localhost:5081` (o `https://localhost:7081`)

> Iniciá primero la API para que el MVC pueda autenticarse y consumir los endpoints.

## Credenciales de prueba

| Rol           | Correo             | Contraseña   |
|---------------|--------------------|--------------|
| Administrador | `admin@demo.com`   | `Admin123*`  |
| Usuario       | `usuario@demo.com` | `Usuario123*`|

## Funcionalidades

- **Autenticación:** login/logout con JWT, control de acceso por rol (Administrador / Usuario).
- **Usuarios (Administrador):** CRUD de usuarios, asignación de rol y estado activo/inactivo.
- **Proyectos:** listado, detalle, creación, edición y eliminación (según permisos).
- **Tareas:** creación, asignación, edición, cambio de estado/prioridad y eliminación.
- **Dashboard:** indicadores de proyectos activos, tareas por estado, tareas asignadas y vencidas.
- **API REST:** endpoints protegidos para auth, usuarios, proyectos, tareas, catálogos e indicadores.

## Autor

Diego Coto - Programación Avanzada en Web (UNED)
