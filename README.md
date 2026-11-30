#  SmartNutriTracker :3

<div align="center">

<table>
  <tr>
    <td width="220" align="center" valign="middle">
      <img src="https://i.scdn.co/image/ab67616d0000b27332fdd9cfd9c3b89028ff58e6" width="180" alt="Pibble, un socio más">
    </td>
    <td align="left" valign="middle">
      <h1>SmartNutriTracker</h1>
      <h3>Tu aliado en una alimentación más saludable</h3>
      <p>Una plataforma web para la gestión y el seguimiento nutricional dentro del entorno educativo.</p>
      <strong>Gestiona · Aprende · Cuida tu nutrición</strong>
    </td>
  </tr>
</table>

<br>

<a href="https://dotnet.microsoft.com/">
  <img src="https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white">
</a>
<a href="https://dotnet.microsoft.com/apps/aspnet/web-apps/blazor">
  <img src="https://img.shields.io/badge/Blazor-Interactive_Server-7B2CBF?style=for-the-badge&logo=blazor&logoColor=white">
</a>
<a href="https://learn.microsoft.com/dotnet/csharp/">
  <img src="https://img.shields.io/badge/C%23-Language-239120?style=for-the-badge&logo=csharp&logoColor=white">
</a>
<a href="https://www.microsoft.com/sql-server">
  <img src="https://img.shields.io/badge/SQL_Server-Database-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white">
</a>
<a href="https://github.com/chrischidori27-debug/SmartNutriTracker">
  <img src="https://img.shields.io/badge/GitHub-Repository-181717?style=for-the-badge&logo=github&logoColor=white">
</a>

</div>

---

## 🌱 Acerca del proyecto

**SmartNutriTracker** es una plataforma web desarrollada para apoyar la gestión nutricional dentro del entorno educativo.

Su propósito es ofrecer herramientas que permitan organizar información relacionada con usuarios, alimentos y menús diarios, facilitando el seguimiento y la administración de información nutricional.

El sistema está orientado a la comunidad educativa y contempla diferentes perfiles de acceso, como estudiantes, docentes, nutricionistas y administradores.

## 🎯 Objetivos

- Promover hábitos de alimentación saludable.
- Facilitar la administración de información nutricional.
- Organizar alimentos y menús diarios.
- Gestionar usuarios mediante roles y permisos.
- Ofrecer una interfaz intuitiva, moderna y accesible.
- 
## 📖 Historias de usuario que aborda el proyecto

SmartNutriTracker se desarrolla a partir de un conjunto de historias de usuario que representan las necesidades principales de la comunidad educativa. Estas historias permiten organizar el desarrollo del sistema y establecer las funcionalidades que se buscan implementar.

El proyecto contempla dos áreas principales de trabajo: **Autenticación y Seguridad** y **Gestión de Alimentos**.

### Equipo 1: Autenticación y Seguridad

Esta área se enfoca en proteger el acceso a la plataforma, administrar los perfiles de usuario y mantener un control sobre las operaciones del sistema.

| Código | Historia de usuario | ¿Cómo la aborda SmartNutriTracker? |
|---|---|---|
| HU-01 | Registro de usuarios con roles | Mediante un formulario de registro que solicita nombre, correo, contraseña y rol. Los datos se validan y almacenan en SQL Server, protegiendo las contraseñas mediante hash. |
| HU-02 | Inicio de sesión | Mediante la validación del correo electrónico y la contraseña, verificando las credenciales almacenadas y el estado de la cuenta. |
| HU-03 | Autenticación mediante JWT | Se contempla la incorporación de tokens JWT para gestionar la autenticación y proteger el acceso a los recursos. |
| HU-04 | Gestión de roles y permisos | Mediante los roles Administrador, Docente, Estudiante y Nutricionista, que permiten diferenciar las responsabilidades de cada perfil. |
| HU-05 | Registro de auditoría | Mediante la tabla `LogsAuditoria`, diseñada para almacenar eventos y operaciones realizadas dentro del sistema. |

### Equipo 3: Gestión de Alimentos

Esta área busca facilitar la administración de información nutricional y la organización de menús diarios para la comunidad educativa.

| Código | Historia de usuario | ¿Cómo la aborda SmartNutriTracker? |
|---|---|---|
| HU-14 | Registrar alimentos | Mediante un módulo destinado al registro de alimentos y sus respectivos valores nutricionales, como calorías, proteínas, carbohidratos, grasas y fibra. |
| HU-15 | Editar y eliminar alimentos | Mediante operaciones de actualización y eliminación de registros de alimentos almacenados en la base de datos. |
| HU-16 | Crear menús diarios | Mediante la organización de alimentos en menús asociados a una fecha y a un usuario responsable. |
| HU-17 | Consultar resumen nutricional | Mediante el cálculo y la presentación de los valores nutricionales de los alimentos incluidos en cada menú. |

### Equipo 5: Recomendaciones Inteligentes

Esta área se encarga de generar menús saludables personalizados a partir del perfil nutricional, el IMC y el objetivo elegido por el estudiante.

| Código | Historia de usuario | ¿Cómo la aborda SmartNutriTracker? |
|---|---|---|
| HU-23 | Recomendación inteligente | Mediante un motor que selecciona alimentos activos de SQL Server y arma un menú sugerido por comidas (desayuno, almuerzo, merienda escolar y cena) con porciones ajustadas al perfil. |
| HU-24 | Modelo nutricional según IMC | Mediante el cálculo del IMC y su clasificación según la OMS, utilizada para ajustar calorías, macronutrientes, agua y recomendaciones del menú. |
| HU-25 | Ajustes de recomendación según objetivos | Mediante la elección de "Bajar de peso", "Mantener peso" o "Ganar peso", que modifica el déficit o superávit calórico y la distribución de macros. Si no se elige un objetivo, se infiere automáticamente del IMC. |
| HU-26 | Servicio de cálculo nutricional automático | Mediante el cálculo de la tasa metabólica basal y el gasto energético (Mifflin-St Jeor), además del resumen automático de calorías, proteínas, carbohidratos, grasas y fibra por alimento, menú y día. |

> En HU-26, los valores nutricionales de un alimento se toman por porción y `MenuAlimento.Cantidad` se interpreta como número de porciones.

### Equipo 6: Notificaciones, alertas y documentación

Esta área se encarga de avisar a los docentes sobre hábitos no saludables, mantener la bandeja de notificaciones internas, registrar la actividad global y documentar la API.

| Código | Historia de usuario | ¿Cómo la aborda SmartNutriTracker? |
|---|---|---|
| HU-27 | Alertas de hábitos no saludables | Mediante la evaluación de los menús diarios frente a límites configurables de calorías y grasas; las alertas se envían a los docentes al registrar alimentos, al iniciar la app o desde la API. |
| HU-28 | Notificaciones internas y recordatorios | Mediante una bandeja por usuario con filtros y estado de lectura, un contador de no leídas en el menú lateral y recordatorios diarios para quienes aún no registraron su menú. |
| HU-29 | Logs globales de errores y acciones | Mediante un logger a archivo, un middleware que registra solicitudes y errores no controlados, la auditoría en `LogsAuditoria` y la consulta de logs por API. |
| HU-32 | Documentación de la API | Mediante Swagger UI en `/swagger` y el documento OpenAPI en `/openapi/v1.json`, con todos los grupos de endpoints documentados. |

### Estado de implementación

Las historias de usuario se encuentran en distintas etapas de desarrollo. La siguiente clasificación permite diferenciar las funcionalidades disponibles de aquellas que todavía requieren implementación.

| Historia | Estado |
|---|---|
| HU-01 | Implementada: registro y validación de usuarios. |
| HU-02 | Parcial: validación de credenciales disponible en el servicio; falta completar la sesión de autenticación. |
| HU-03 | Pendiente: integración de JWT. |
| HU-04 | Parcial: roles almacenados y validados en el registro; falta completar la autorización por permisos. |
| HU-05 | Pendiente: tabla preparada, falta implementar el registro de eventos. |
| HU-14 | Pendiente: módulo de registro de alimentos. |
| HU-15 | Pendiente: edición y eliminación de alimentos. |
| HU-16 | Pendiente: creación y administración de menús. |
| HU-17 | Pendiente: cálculo y presentación del resumen nutricional. |

Estas historias constituyen la base funcional del proyecto y orientan su evolución hacia una plataforma integral de gestión nutricional educativa.

## ✨ Funcionalidades del sistema

| Funcionalidad | Descripción |
|---|---|
| Registro de usuarios | Permite registrar nuevos usuarios. |
| Gestión de contraseñas | Almacenamiento de contraseñas protegidas mediante hash. |
| Roles de usuario | Diferenciación de perfiles y responsabilidades. |
| Gestión de alimentos | Módulo destinado a administrar alimentos e información nutricional. |
| Menús diarios | Módulo destinado a organizar menús nutricionales. |
| Auditoría | Base de datos preparada para almacenar registros de eventos. |
| Notificaciones | Bandeja interna con alertas, recordatorios y resúmenes de recomendaciones. |
| Alertas nutricionales | Evaluación de los límites diarios de los menús con aviso a los docentes. |

> El proyecto se encuentra en desarrollo. Algunas funcionalidades están implementadas y otras forman parte de las siguientes etapas de construcción.

## 🧰 Tecnologías utilizadas

| Tecnología | Utilización |
|---|---|
| C# | Lenguaje principal de programación. |
| .NET 10 | Plataforma de desarrollo. |
| Blazor Web App | Construcción de la interfaz web. |
| Interactive Server | Interactividad de los componentes Blazor. |
| Entity Framework Core 10 | Acceso y comunicación con la base de datos. |
| SQL Server LocalDB | Almacenamiento de información. |
| Git y GitHub | Control de versiones y colaboración. |
| Visual Studio | Entorno de desarrollo. |

## 🗄️ Base de datos

El proyecto utiliza **SQL Server LocalDB** como motor de base de datos.

**Nombre de la base de datos:** `SmartNutriTracker`

### Principales tablas

| Tabla | Descripción |
|---|---|
| Roles | Almacena los roles disponibles. |
| Usuarios | Contiene la información de los usuarios. |
| Alimentos | Almacena alimentos y sus datos nutricionales. |
| MenusDiarios | Registra los menús diarios. |
| MenuAlimentos | Relaciona los alimentos con los menús. |
| LogsAuditoria | Almacena registros de auditoría. |
| Notificaciones | Alertas, recordatorios, resúmenes de recomendaciones y estado de lectura. |

### Roles del sistema

| Rol | Responsabilidad |
|---|---|
| Administrador | Control general del sistema. |
| Docente | Seguimiento de estudiantes. |
| Estudiante | Consulta y registro de información. |
| Nutricionista | Gestión nutricional y alimentos. |

### Conexión desde SQL Server Management Studio (SSMS)

1. Abre SSMS y selecciona **Connect → Database Engine**.
2. Usa estos datos:

| Campo | Valor |
|---|---|
| Server type | Database Engine |
| Server name | `(localdb)\MSSQLLocalDB` |
| Authentication | Windows Authentication |
| Connect to database | `SmartNutriTracker` (o deja `<default>` y selecciónala después en Databases) |

3. Si aparece un aviso de certificado, abre **Options → Additional connection parameters** y agrega `TrustServerCertificate=True`.

> LocalDB trabaja por usuario de Windows: abre SSMS con el mismo usuario con el que se ejecuta la aplicación (`ALUMNO` en este equipo).

Archivos físicos de la base de datos:
- `C:\Users\ALUMNO\SmartNutriTracker.mdf`
- `C:\Users\ALUMNO\SmartNutriTracker_log.ldf`

Consulta rápida para verificar la conexión:

```sql
USE SmartNutriTracker;
SELECT * FROM dbo.Notificaciones;
SELECT * FROM dbo.Usuarios;
```

## 🚀 Instalación y ejecución

### Requisitos previos

- Visual Studio 2022 o una versión compatible.
- SDK de .NET 10.
- SQL Server LocalDB.
- SQL Server Management Studio (opcional).
- Git.

### 1. Clonar el repositorio

```bash
git clone https://github.com/chrischidori27-debug/SmartNutriTracker.git
```

### 2. Abrir el proyecto

Ingresa a la carpeta del proyecto y abre `SmartNutriTracker.csproj` con Visual Studio.

### 3. Configurar la conexión a SQL Server

Abre `appsettings.json` y verifica que la cadena de conexión corresponda a tu instancia de SQL Server LocalDB:

```json
{
  "ConnectionStrings": {
    "ConexionSQL": "Server=(localdb)\\MSSQLLocalDB;Database=SmartNutriTracker;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

No hace falta crear la base de datos manualmente: al iniciar, la aplicación ejecuta `EnsureCreatedAsync()` y un `CREATE TABLE` condicional para agregar `Notificaciones` sin borrar datos existentes.

### 4. Restaurar dependencias

```bash
dotnet restore
```

### 5. Compilar el proyecto

```bash
dotnet build
```

### 6. Ejecutar la aplicación

```bash
dotnet run
```

También puedes iniciar el proyecto directamente desde Visual Studio.

## 📁 Estructura del proyecto

```text
SmartNutriTracker/
│
├── Api/
│   ├── ApiEndpoints.cs                 # Swagger UI y endpoints de alimentos/nutrición
│   ├── NotificacionesEndpoints.cs      # Notificaciones, alertas y logs
│   └── RecomendacionesEndpoints.cs     # Generación de recomendaciones
│
├── Components/
│   ├── Layout/
│   │   ├── MainLayout.razor
│   │   ├── NavMenu.razor               # Incluye el contador de no leídas
│   │   └── ReconnectModal.razor
│   │
│   ├── Pages/
│   │   ├── Home.razor
│   │   ├── Login.razor
│   │   ├── Registro.razor
│   │   ├── Alimentos.razor
│   │   ├── Menus.razor
│   │   ├── Imc.razor
│   │   ├── Recomendaciones.razor
│   │   ├── Notificaciones.razor        # Bandeja con estilo de Recomendaciones
│   │   └── Usuarios.razor / Seguridad.razor
│   │
│   ├── App.razor
│   └── Routes.razor
│
├── Logging/
│   └── ArchivoLoggerProvider.cs        # Log global a logs/
│
├── Middleware/
│   └── RegistroSolicitudesMiddleware.cs # Solicitudes y errores globales
│
├── Modelos/
│   ├── Usuario.cs / Role.cs
│   ├── Alimento.cs / MenusDiario.cs / MenuAlimento.cs
│   ├── LogsAuditorium.cs
│   ├── Notificacion.cs
│   └── SmartNutriTrackerContext.cs
│
├── Servicios/
│   ├── UsuarioServicio.cs / ImcServicio.cs / NutricionServicio.cs
│   ├── RecomendacionServicio.cs / AuditoriaServicio.cs / SesionServicio.cs
│   ├── NotificacionServicio.cs / AlertaServicio.cs
│   └── ContadorNotificacionesServicio.cs
│
├── wwwroot/
│   ├── app.css
│   └── favicon.png
│
├── appsettings.json
├── Program.cs
└── SmartNutriTracker.csproj
```

## 🔐 Seguridad

SmartNutriTracker contempla medidas de protección de información:

- Contraseñas almacenadas mediante hash.
- Validación de datos durante el registro.
- Comprobación de correos electrónicos duplicados.
- Validación de los roles permitidos en el registro público.
- Separación de responsabilidades mediante servicios y modelos.

## 👥 Equipo de desarrollo

Proyecto académico desarrollado como parte de la asignatura de **Programación Web III**.

| Información | Detalle |
|---|---|
| Institución | Universidad del Valle (UNIVALLE) |
| Proyecto | SmartNutriTracker |
| Asignatura | Programación Web III |
| Repositorio | [GitHub - SmartNutriTracker](https://github.com/chrischidori27-debug/SmartNutriTracker) |

## 📌 Estado del proyecto

<div align="center">

<img src="https://img.shields.io/badge/Version-1.0-22C55E?style=for-the-badge">
<img src="https://img.shields.io/badge/Estado-En%20desarrollo-2563EB?style=for-the-badge">

<br><br>


</div>

## 🔔 Notificaciones, alertas y logs (Equipo 6)

- **HU-27 – Alertas:** al agregar o quitar alimentos de un menú se evalúa el total del día por estudiante. Si supera `CaloriasMaximas`, baja de `CaloriasMinimas` o supera `PorcentajeGrasaMaximo`, se crea una alerta para todos los docentes. También se pueden evaluar todas con `POST /api/alertas/evaluar` o con el botón "Evaluar alertas de hoy".
- **HU-28 – Recordatorios y bandeja:** al iniciar la aplicación (y desde el botón "Generar recordatorios" o `POST /api/notificaciones/recordatorios`) se crea un recordatorio para cada usuario activo que aún no registró menú en la fecha actual. La página `/notificaciones` usa el mismo estilo visual que Recomendaciones y el menú lateral muestra una insignia verde con el número de notificaciones sin leer, leída desde la base de datos y actualizada automáticamente al marcar como leídas.
- **Notificación por recomendación:** al generar una recomendación desde la interfaz o desde la API se guarda automáticamente un resumen en la bandeja. Si hay sesión iniciada, se dirige a ese usuario; si no, queda como notificación general.
- **HU-29 – Logs:** logger global a archivo (`logs/smartnutri-AAAAMMDD.log`), filtros configurables en `appsettings.json`, middleware de solicitudes/errores y auditoría en `LogsAuditoria`. Las últimas líneas se consultan en `GET /api/logs`.
- **HU-32 – Swagger:** UI en `/swagger`, documento OpenAPI en `/openapi/v1.json`. Incluye todos los grupos: Alimentos, Nutrición, Recomendaciones, Notificaciones, Alertas y Logs.

### Endpoints nuevos

| Método | Ruta | Descripción |
|---|---|---|
| GET | `/api/notificaciones?usuarioId=&todas=&tipo=` | Lista notificaciones (filtro por tipo: `alerta`, `recordatorio`, `recomendacion`) |
| GET | `/api/notificaciones/conteo` | Cantidad de notificaciones sin leer |
| POST | `/api/notificaciones/{id}/leida` | Marca una notificación como leída |
| POST | `/api/notificaciones/marcar-todas` | Marca como leídas las notificaciones del usuario y las generales |
| POST | `/api/notificaciones/recordatorios` | Genera los recordatorios diarios (HU-28) |
| GET | `/api/alertas?fecha=` | Lista las alertas enviadas |
| POST | `/api/alertas/evaluar` | Evalúa límites de hoy, o un estudiante con `{ "usuarioId": 1, "fecha": "2026-11-30" }` |
| GET | `/api/logs?lineas=50` | Últimas líneas del log global (HU-29) |

### Configuración de límites

En `appsettings.json`:

```json
"LimitesAlertas": {
  "CaloriasMaximas": 2500,
  "CaloriasMinimas": 1200,
  "PorcentajeGrasaMaximo": 40
}
```

La tabla `Notificaciones` se crea automáticamente al iniciar. Si la base de datos ya existía de una versión anterior, se agrega sin borrar los datos existentes.
