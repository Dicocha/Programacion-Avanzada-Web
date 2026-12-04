# AGENT.md — Plan de trabajo: Sistema de Gestión de Proyectos y Tareas

> Documento de planificación e instrucciones para el agente. Deriva del `enunciado.md`
> original. Cada fase debe cerrarse con **un commit** en la rama remota `proyecto-2`.
> No se crea un repositorio git nuevo: se trabaja sobre
> `https://github.com/Dicocha/Programacion-Avanzada-Web/tree/proyecto-2`.

## 1. Objetivo

Diseñar e implementar una aplicación web de gestión de proyectos y tareas con:

- **MVC** como capa de presentación (cliente).
- **API REST** como capa de servicios.
- **SQL Server** como repositorio de datos.
- **Entity Framework Core** para el acceso a datos.
- **JWT** para autenticación/autorización y **sesión/cookie** en el cliente para custodiar el token.
- **Control de roles** (Usuario y Administrador).
- **CRUD completos** y **dashboard de indicadores**.

## 2. Contexto

Una empresa mediana de consultoría tecnológica necesita un prototipo para que los líderes de
proyecto creen y administren proyectos, asignen tareas, controlen estados y prioridades, y
consulten indicadores de avance. El Product Owner (área de Gestión de Proyectos y Operaciones)
exige una arquitectura profesional desacoplada y seguridad no negociable.

## 3. Decisiones técnicas (justificadas)

- **JWT sobre Session (para la API):** token autocontenido con claims de usuario y rol, sin estado
  en el servidor, apto para APIs REST y escalado horizontal. El cliente MVC guarda el token en
  sesión/cookie HttpOnly y lo envía como `Authorization: Bearer`.
- **EF Core sobre ADO.NET:** mapeo objeto-relacional, LINQ tipado, relaciones y migraciones;
  menos código repetitivo y menor riesgo de errores de SQL.
- **Minimal APIs:** menor ceremonia y arranque rápido, organizadas con `MapGroup` y servicios
  inyectados para evitar un archivo monolítico.
- **Cliente-servidor:** desacople de presentación, dominio y datos; permite evolucionar o
  reemplazar el cliente sin reescribir la lógica de negocio.
- **MVC en el cliente:** controladores, vistas Razor y validación del lado servidor; los
  controladores solo orquestan llamadas a la API (sin acceso directo a la base de datos).

## 4. Arquitectura y estructura de la solución

```
/workspace
├── agent.md
├── docs/
│   └── documento-tecnico.md
└── src/
    ├── Proyecto2.sln
    ├── Proyecto2.Api/          # ASP.NET Core Web API (Minimal APIs + EF Core + JWT)
    │   ├── Program.cs
    │   ├── appsettings.json
    │   ├── Data/               # AppDbContext, SeedData
    │   ├── Models/             # Entidades
    │   ├── Dtos/               # Contratos de entrada/salida
    │   ├── Services/           # TokenService
    │   └── Endpoints/          # Auth, Usuarios, Proyectos, Tareas, Dashboard
    └── Proyecto2.Mvc/          # ASP.NET Core MVC (cliente)
        ├── Program.cs
        ├── appsettings.json
        ├── Services/           # ApiClient
        ├── Models/             # DTOs y ViewModels
        ├── Controllers/        # Account, Dashboard, Proyectos, Tareas, Usuarios
        └── Views/              # Razor
```

Regla de oro: **el proyecto MVC no referencia `AppDbContext` ni conoce la base de datos**; solo
DTOs y `HttpClient`.

## 5. Modelo de datos

| Tabla | Campos | Relaciones |
|-------|--------|------------|
| Roles | Id, Nombre, Descripción | 1:N Usuarios |
| Usuarios | Id, Nombre, Email (único), ContraseñaHash, IdRol, FechaRegistro, Activo | N:1 Rol; 1:N Proyectos (responsable); 1:N Tareas (asignado) |
| Estados | Id, Nombre, EntidadAplicacion | 1:N Proyectos y Tareas |
| Prioridades | Id, Nombre | 1:N Tareas |
| Proyectos | Id, Nombre, Descripción, FechaInicio, FechaFinEstimada, IdEstado, IdResponsable, FechaCreacion | N:1 Estado/Usuario; 1:N Tareas |
| Tareas | Id, IdProyecto, Título, Descripción, IdAsignado, IdEstado, IdPrioridad, FechaCreacion, FechaVencimiento | N:1 Proyecto/Usuario/Estado/Prioridad |

Reglas: `Email` único; borrado lógico de usuarios con `Activo`; `DeleteBehavior.Restrict` en
claves foráneas; datos semilla de Roles, Estados y Prioridades, más un administrador inicial.
Para el prototipo se usa `EnsureCreated` + seed (sustituible por migraciones EF Core).

## 6. Contrato de la API REST

| Método | Ruta | Rol | Descripción |
|--------|------|-----|-------------|
| POST | `/api/auth/login` | Público | Autentica y emite JWT |
| GET | `/api/auth/me` | Autenticado | Datos del usuario conectado |
| GET | `/api/usuarios` | Administrador | Lista usuarios |
| GET | `/api/usuarios/{id}` | Administrador | Usuario por id |
| POST | `/api/usuarios` | Administrador | Crea usuario |
| PUT | `/api/usuarios/{id}` | Administrador | Actualiza usuario |
| DELETE | `/api/usuarios/{id}` | Administrador | Desactiva usuario |
| GET | `/api/proyectos` | Autenticado | Lista proyectos (filtrada por rol) |
| GET | `/api/proyectos/{id}` | Autenticado | Detalle de proyecto |
| POST | `/api/proyectos` | Administrador | Crea proyecto |
| PUT | `/api/proyectos/{id}` | Administrador | Actualiza proyecto |
| DELETE | `/api/proyectos/{id}` | Administrador | Elimina proyecto |
| GET | `/api/tareas?proyectoId=` | Autenticado | Lista tareas (filtrada) |
| GET | `/api/tareas/{id}` | Autenticado | Detalle de tarea |
| POST | `/api/tareas` | Autenticado | Crea tarea |
| PUT | `/api/tareas/{id}` | Autenticado | Actualiza tarea |
| PATCH | `/api/tareas/{id}/estado` | Autenticado | Cambia estado |
| PATCH | `/api/tareas/{id}/prioridad` | Autenticado | Cambia prioridad |
| DELETE | `/api/tareas/{id}` | Administrador | Elimina tarea |
| GET | `/api/dashboard/indicadores` | Autenticado | Indicadores |

Reglas de autorización: Administrador gestiona todo; Usuario solo ve/gestiona las tareas que le
corresponden y los proyectos en los que participa (derivado de sus tareas asignadas).

## 7. Capa MVC (vistas y controladores)

- **Account:** Login y Logout (cookie de autenticación + token en sesión).
- **Dashboard:** indicadores desde la API.
- **Proyectos:** listado, detalle, crear y editar.
- **Tareas:** listado por proyecto, crear, editar, cambiar estado/prioridad.
- **Usuarios:** listado, crear, editar y desactivar (solo Administrador).
- Mostrar en el layout el nombre y rol del usuario conectado.

## 8. Seguridad y gestión de estado

- Hash de contraseñas con `PasswordHasher<T>` (PBKDF2); nunca texto plano.
- JWT firmado (HMAC-SHA256) con claims `sub`, `email`, `role`, `name` y expiración.
- Validación de firma, emisor, audiencia y expiración en cada request protegido.
- Políticas/roles en la API (`RequireAuthorization`, `RequireRole`) y en MVC (`[Authorize]`).
- El cliente MVC usa cookie de autenticación y guarda el JWT en sesión del servidor.
- HTTPS obligatorio; no exponer el token en `localStorage`.

## 9. Plan por fases (una fase = un commit)

| Fase | Entregable | Commit |
|------|-----------|--------|
| 0 | Solución y estructura API + MVC | `chore: crea estructura de solución API y MVC` |
| 1 | Entidades, `DbContext`, `EnsureCreated` y seed | `feat(db): modelo de datos, DbContext y seed inicial` |
| 2 | Login JWT, hash de contraseña y `/api/auth/me` | `feat(auth): autenticación JWT y validación de identidad` |
| 3 | CRUD usuarios/proyectos/tareas + autorización por rol | `feat(api): CRUD y autorización por roles` |
| 4 | Endpoint de indicadores del dashboard | `feat(api): endpoint de indicadores` |
| 5 | Cliente MVC consumiendo la API | `feat(mvc): vistas y controladores consumiendo la API` |
| 6 | Documento técnico, pruebas y cierre | `docs: documento técnico y validación final` |

Flujo por fase: implementar → validar (`dotnet build` / pruebas manuales) → `git add` → `git commit`
con el mensaje indicado → `git push origin proyecto-2`. No mezclar cambios de fases distintas en un
mismo commit.

## 10. Criterios de aceptación (trazabilidad)

- **HU-01 Login:** credenciales válidas → JWT + redirección al dashboard; inválidas → error claro;
  identidad persistente en páginas protegidas.
- **HU-02 Logout:** invalida sesión/token y redirige; URL protegida redirige al login.
- **HU-03 Usuarios:** CRUD por API; escritura solo Administrador; validación de email único,
  contraseña mínima y rol válido.
- **HU-04 Proyectos:** listar/ver/crear/editar desde MVC vía API; campos completos; sin acceso
  directo a la base de datos.
- **HU-05 Tareas:** crear/asignar/actualizar estado y prioridad; lista actualizada tras cada
  operación.
- **HU-06 Dashboard:** proyectos activos, tareas por estado y tareas del usuario; datos desde la
  API; refresco al cargar.
- **HU-07 Roles:** administración solo Administrador; Usuario limitado a sus tareas/proyectos; la
  API valida token y rol.

## 11. Convenciones y comandos

- Nombres en español para entidades, DTOs y vistas; C# `PascalCase`, JSON `camelCase`.
- DTOs para entrada/salida (no exponer entidades directamente).
- Manejo de errores con códigos HTTP coherentes (400, 401, 403, 404, 409).
- Comandos:
  ```bash
  dotnet restore src/Proyecto2.sln
  dotnet build src/Proyecto2.sln
  dotnet run --project src/Proyecto2.Api
  dotnet run --project src/Proyecto2.Mvc
  ```
- Cadena de conexión en `appsettings.json` (`ConnectionStrings:DefaultConnection`) y clave JWT en
  `Jwt:Key` (placeholder configurable; no commitear secretos reales).
- Requisitos previos: .NET 8 SDK, SQL Server/LocalDB, git.

## 12. Documento técnico

Descripción clara del problema organizacional, el rol del Product Owner, el alcance del prototipo
y los objetivos que se pretenden validar con la solución.

### 12.1 Problema organizacional

La empresa gestiona proyectos y asignación de trabajo de forma dispersa (hojas de cálculo,
correos y seguimiento manual), lo que produce falta de visibilidad del avance, asignación poco
trazable y acceso sin control a información sensible. El prototipo demuestra que una aplicación
web con capas separadas puede resolver ese flujo con seguridad y trazabilidad mínimas.

### 12.2 Rol del Product Owner

El Product Owner (responsable de Gestión de Proyectos y Operaciones) define el valor, prioriza las
historias de usuario (HU-01 a HU-07) y establece los criterios de aceptación. Sus restricciones no
negociables son: separación MVC/API, persistencia real en SQL Server, autenticación con roles y
dashboard de indicadores. No define la implementación técnica; valida alcance y aceptación.

### 12.3 Alcance del prototipo

**Incluido:** login/logout con JWT y roles; CRUD de usuarios (solo Administrador), proyectos y
tareas vía API; gestión de estados y prioridades; dashboard de indicadores; cliente MVC que
consume la API.

**Excluido:** recuperación de contraseña, MFA, notificaciones, adjuntos, reportería avanzada,
multiempresa y despliegue productivo.

### 12.4 Objetivos a validar

1. Viabilidad y mantenibilidad de la separación MVC → API REST → SQL Server.
2. Suficiencia del modelo relacional (Usuarios, Roles, Proyectos, Tareas, Estados, Prioridades).
3. Protección efectiva de rutas y endpoints con JWT + autorización por rol.
4. Utilidad del dashboard con una consulta única a la API.

### 12.5 Justificaciones técnicas

- **JWT sobre Session:** token autocontenido con claims de usuario y rol, sin estado en el
  servidor, apto para APIs REST y escalado horizontal. El cliente MVC custodia el token en
  sesión/cookie HttpOnly, combinando JWT para autorizar la API con sesión del cliente como
  contenedor.
- **EF Core sobre ADO.NET:** mapeo objeto-relacional, consultas tipadas con LINQ, relaciones y
  migraciones; reduce código repetitivo y errores de SQL.
- **Minimal APIs:** menor ceremonia y arranque rápido, organizadas con `MapGroup`, DTOs y servicios
  inyectados.
- **Cliente-servidor:** desacople de presentación, dominio y datos; permite evolucionar o
  reemplazar el cliente sin reescribir la lógica de negocio.
- **MVC en el cliente:** modelo maduro de controladores, vistas Razor y validación del lado
  servidor; los controladores solo orquestan llamadas a la API.

### 12.6 Riesgos y supuestos

- SQL Server disponible (LocalDB o instancia) para crear la base y el seed.
- Participación en proyectos derivada de tareas; si se requiere pertenencia explícita, añadir
  `ProyectoMiembro(IdProyecto, IdUsuario)`.
- Entorno de ejecución puede no tener `git`/`dotnet`: en ese caso se dejan los archivos y los
  commits/comandos listos para ejecutarse donde estén disponibles.

### 12.7 Referencias (≥ enero 2022)

1. Microsoft. *ASP.NET Core documentation*. Microsoft Learn, 2024–2026. https://learn.microsoft.com/aspnet/core
2. Microsoft. *Entity Framework Core documentation*. Microsoft Learn, 2024–2026. https://learn.microsoft.com/ef/core
3. Microsoft. *JWT bearer authentication in ASP.NET Core*. Microsoft Learn, 2024–2026. https://learn.microsoft.com/aspnet/core/security/authentication/configure-jwt-bearer-authentication
4. Microsoft. *Minimal APIs overview*. Microsoft Learn, 2024–2026. https://learn.microsoft.com/aspnet/core/fundamentals/minimal-apis
5. Microsoft. *ASP.NET Core MVC overview*. Microsoft Learn, 2024–2026. https://learn.microsoft.com/aspnet/core/mvc/overview
6. OWASP Foundation. *OWASP Top 10:2021*. 2021 (vigente; consultado 2026). https://owasp.org/Top10/
7. OWASP Foundation. *JSON Web Token (JWT) Cheat Sheet*. Actualizado; consultado 2026. https://cheatsheetseries.owasp.org/cheatsheets/JSON_Web_Token_for_Java_Cheat_Sheet.html
8. OWASP Foundation. *Password Storage Cheat Sheet*. Actualizado; consultado 2026. https://cheatsheetseries.owasp.org/cheatsheets/Password_Storage_Cheat_Sheet.html
9. Andrew Lock. *ASP.NET Core in Action, Third Edition*. Manning, 2023. ISBN 978-1633438620.
10. Adam Freeman. *Pro ASP.NET Core 6, Ninth Edition*. Apress, 2022. ISBN 978-1484279564.
11. Mark J. Price. *C# 12 and .NET 8 – Modern Cross-Platform Development, 8th Edition*. Packt, 2023. ISBN 978-1837635870.
12. IETF. *RFC 7519 — JSON Web Token (JWT)*. 2015 (estándar de referencia). https://www.rfc-editor.org/rfc/rfc7519
