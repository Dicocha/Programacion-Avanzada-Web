# Documento Técnico — Sistema de Gestión de Proyectos y Tareas (Prototipo)

## 1. Descripción del problema organizacional

Una empresa mediana de consultoría tecnológica gestiona sus proyectos y la asignación de trabajo
de forma dispersa (hojas de cálculo, correos y seguimiento manual). Esto produce tres problemas
recurrentes:

- **Falta de visibilidad del avance:** los líderes no tienen una vista consolidada del estado de
  proyectos y tareas.
- **Asignación poco trazable:** no existe un registro único de quién es responsable de cada tarea
  ni de su prioridad y estado.
- **Acceso sin control:** la información sensible (catálogo de colaboradores, proyectos) se
  comparte sin roles ni autenticación, lo que impide auditar quién hizo qué.

El prototipo busca demostrar que una aplicación web con capas separadas puede resolver ese flujo
operativo con seguridad y trazabilidad mínimas.

## 2. Rol del Product Owner

El Product Owner (responsable del área de Gestión de Proyectos y Operaciones) define el valor del
producto, prioriza las historias de usuario (HU-01 a HU-07) y establece los criterios de
aceptación. Sus restricciones no negociables son: separación MVC/API, persistencia real en SQL
Server, autenticación con roles y un dashboard de indicadores. El PO no define la implementación
técnica; valida alcance y aceptación.

## 3. Alcance del prototipo

**Incluido:**

- Login/logout con JWT y control de acceso por roles (Usuario y Administrador).
- CRUD de usuarios (solo Administrador), proyectos y tareas vía API REST.
- Gestión de estados y prioridades de tareas.
- Dashboard con indicadores básicos obtenidos desde la API.
- Cliente ASP.NET Core MVC que consume la API (sin acceso directo a la base de datos).

**Excluido (fuera del alcance del prototipo):**

- Recuperación de contraseña, MFA, notificaciones, adjuntos, reportería avanzada, multiempresa y
  despliegue en producción.

## 4. Objetivos a validar

1. Que la separación **MVC (presentación) → API REST (servicios) → SQL Server (datos)** es viable
   y mantenible.
2. Que el modelo de datos relacional (Usuarios, Roles, Proyectos, Tareas, Estados, Prioridades)
   soporta el flujo de trabajo real.
3. Que JWT + autorización por rol protegen correctamente rutas y endpoints.
4. Que el dashboard entrega indicadores útiles con una sola consulta a la API.

## 5. Arquitectura de la solución

```
┌─────────────────────────┐        HTTP/JSON        ┌─────────────────────────┐
│  ASP.NET Core MVC       │  ───────────────────▶   │  ASP.NET Core Web API   │
│  (Cliente / Vistas)     │   HttpClient + JWT      │  (Minimal APIs)         │
│  Login, Dashboard,      │  ◀───────────────────   │  Auth, CRUD, Dashboard  │
│  Proyectos, Tareas,     │                         │                         │
│  Usuarios               │                         └───────────┬─────────────┘
└─────────────────────────┘                                     │ EF Core
                                                                 ▼
                                                     ┌─────────────────────────┐
                                                     │      SQL Server         │
                                                     └─────────────────────────┘
```

- **Dos proyectos en una solución:** `Proyecto2.Api` y `Proyecto2.Mvc`.
- El MVC nunca referencia el `DbContext`; solo conoce DTOs y `HttpClient`.
- La API concentra reglas de negocio, validación, autenticación y acceso a datos.

## 6. Decisiones y justificaciones técnicas

### 6.1 JWT en lugar de Session para la autenticación de la API

Se usa **JWT** porque la API es un servicio desacoplado que no debe depender de estado de sesión en
el servidor: el token es autocontenido (claims de usuario y rol), permite escalar horizontalmente
sin afinidad de sesión y es el mecanismo estándar para proteger APIs REST. El cliente MVC almacena
el token de forma segura del lado servidor (sesión de ASP.NET Core) y lo adjunta en la cabecera
`Authorization: Bearer` al llamar la API. Así se combina **JWT para autorizar la API** con
**sesión del cliente** solo como contenedor del token, sin exponerlo a JavaScript.

### 6.2 Entity Framework Core en lugar de ADO.NET

Se elige **EF Core** por: mapeo objeto-relacional productivo, consultas tipadas con LINQ,
migraciones versionadas del esquema y manejo de relaciones y claves foráneas. Reduce el código
repetitivo de ADO.NET (conexiones, comandos y mapeo manual) y disminuye el riesgo de errores de
SQL, manteniendo la posibilidad de usar SQL parametrizado cuando se requiera rendimiento.

### 6.3 Minimal APIs en la capa de servicios

Se usan **Minimal APIs** por su menor ceremonia, mejor rendimiento de arranque y expresividad para
un prototipo con endpoints claros y bien delimitados. La organización se mantiene con grupos de
endpoints (`MapGroup`), DTOs y servicios inyectados, evitando que la simplicidad derive en un
archivo monolítico.

### 6.4 Arquitectura cliente-servidor

La separación cliente-servidor desacopla la interfaz del dominio y de los datos, permite
evolucionar o reemplazar el cliente sin reescribir la lógica de negocio, facilita pruebas
independientes por capa y prepara el sistema para consumo por otros clientes (móvil,
integraciones) en el futuro.

### 6.5 MVC en el cliente

Se usa **ASP.NET Core MVC** porque ofrece un modelo maduro de controladores, vistas Razor y
validación del lado servidor, adecuado para un prototipo administrativo con formularios y tablas.
MVC actúa solo como capa de presentación: sus controladores orquestan llamadas a la API y
transforman DTOs en view models, sin lógica de persistencia.

## 7. Modelo de datos

| Tabla | Campos principales | Relaciones |
|-------|--------------------|------------|
| Roles | Id, Nombre, Descripción | 1:N con Usuarios |
| Usuarios | Id, Nombre, Email (único), ContraseñaHash, IdRol, FechaRegistro, Activo | N:1 Roles; 1:N Proyectos (responsable); 1:N Tareas (asignado) |
| Estados | Id, Nombre, EntidadAplicacion | 1:N Proyectos y Tareas |
| Prioridades | Id, Nombre | 1:N Tareas |
| Proyectos | Id, Nombre, Descripción, FechaInicio, FechaFinEstimada, IdEstado, IdResponsable, FechaCreacion | N:1 Estado, N:1 Usuario; 1:N Tareas |
| Tareas | Id, IdProyecto, Título, Descripción, IdAsignado, IdEstado, IdPrioridad, FechaCreacion, FechaVencimiento | N:1 Proyecto, Estado, Prioridad y Usuario asignado |

Reglas: `Email` único; borrado lógico de usuarios con `Activo`; `DeleteBehavior.Restrict` en claves
foráneas para preservar integridad; datos semilla de Roles (Administrador, Usuario), Estados
(Pendiente, En progreso, Completada, Cancelada, Activo, Cerrado) y Prioridades (Alta, Media, Baja).

> Decisión abierta: el enunciado no incluye una tabla de participantes por proyecto. Para
> "proyectos en los que participa" se deriva de las tareas asignadas. Si se requiere pertenencia
> explícita, se añade `ProyectoMiembro(IdProyecto, IdUsuario)`.

## 8. Seguridad

- **Hash de contraseñas** con `PasswordHasher<T>` (PBKDF2) de ASP.NET Core; nunca se almacena texto
  plano.
- **Emisión de JWT** firmado (HMAC-SHA256) con claims: `sub`, `email`, `role`, `name` y expiración
  corta.
- **Validación** de firma, emisor, audiencia y expiración en cada request protegido.
- **Autorización por rol:** políticas `Administrador` y `Usuario`; endpoints de escritura de
  usuarios solo para Administrador.
- **Protección de rutas MVC** con `[Authorize]` y autorización por rol en vistas/controladores.
- **Transporte:** HTTPS obligatorio; token no expuesto en `localStorage`.

## 9. API REST (resumen de endpoints)

| Método | Ruta | Rol | Descripción |
|--------|------|-----|-------------|
| POST | `/api/auth/login` | Público | Autentica y emite JWT |
| GET | `/api/auth/me` | Autenticado | Datos del usuario conectado |
| GET/POST/PUT/DELETE | `/api/usuarios` | Administrador | CRUD de usuarios |
| GET/POST/PUT/DELETE | `/api/proyectos` | Administrador / Usuario (lectura) | CRUD de proyectos |
| GET/POST/PUT/DELETE | `/api/tareas` | Autenticado (según reglas) | CRUD de tareas |
| PATCH | `/api/tareas/{id}/estado` | Autenticado | Cambia estado |
| PATCH | `/api/tareas/{id}/prioridad` | Autenticado | Cambia prioridad |
| GET | `/api/dashboard/indicadores` | Autenticado | Indicadores del dashboard |
| GET | `/api/catalogos` | Autenticado | Catálogos para formularios |

## 10. Indicadores del dashboard

- Total de proyectos activos.
- Total de tareas por estado (Pendiente, En progreso, Completada, Cancelada).
- Cantidad de tareas asignadas al usuario conectado.
- Tareas vencidas y totales de proyectos/tareas.

Todos se calculan en la API y se devuelven en un único DTO de indicadores.

## 11. Criterios de aceptación (trazabilidad)

- **HU-01 Login:** credenciales válidas → JWT + redirección; inválidas → error; identidad
  persistente.
- **HU-02 Logout:** invalida token/sesión y redirige; rutas protegidas inaccesibles.
- **HU-03 Usuarios:** CRUD por API; escritura solo Administrador; validaciones (email único,
  contraseña mínima, rol válido).
- **HU-04 Proyectos:** listar/ver/crear/editar desde MVC vía API; campos completos; sin acceso
  directo a BD.
- **HU-05 Tareas:** crear/asignar/actualizar estado y prioridad; lista actualizada tras cada
  operación.
- **HU-06 Dashboard:** proyectos activos, tareas por estado y tareas del usuario; datos desde API;
  refresco correcto.
- **HU-07 Roles:** administración solo Admin; Usuario limitado a sus tareas/proyectos; API valida
  token y rol.

## 12. Puesta en marcha

Requisitos: .NET 8 SDK, SQL Server o LocalDB, git.

```bash
# 1. Restaurar y compilar
dotnet restore src/Proyecto2.sln
dotnet build src/Proyecto2.sln

# 2. Ejecutar la API (crea la base y el seed si no existe)
dotnet run --project src/Proyecto2.Api

# 3. Ejecutar el cliente MVC
dotnet run --project src/Proyecto2.Mvc
```

Credenciales semilla:

- Administrador: `admin@demo.com` / `Admin123*`
- Usuario: `usuario@demo.com` / `Usuario123*`

La cadena de conexión se configura en `src/Proyecto2.Api/appsettings.json`
(`ConnectionStrings:DefaultConnection`) y el cliente apunta a la API en
`src/Proyecto2.Mvc/appsettings.json` (`Api:BaseUrl`). Para el prototipo, la API usa
`EnsureCreated` + seed; en producción se recomienda sustituirlo por migraciones EF Core.

## 13. Riesgos y supuestos

- SQL Server disponible (LocalDB o instancia) para crear la base y el seed.
- Participación en proyectos derivada de tareas; si se requiere pertenencia explícita, se añade
  `ProyectoMiembro`.
- La clave JWT del `appsettings.json` es un placeholder; debe reemplazarse y no commitear secretos
  reales.

## 14. Referencias (≥ enero 2022)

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
