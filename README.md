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
<a href="https://github.com/chrischidori27-debug/SmartNutriTracker-jefes">
  <img src="https://img.shields.io/badge/GitHub-Repository-181717?style=for-the-badge&logo=github&logoColor=white">
</a>

</div>

---

## 🌱 Acerca del proyecto

**SmartNutriTracker** es una plataforma web desarrollada para apoyar la gestión nutricional dentro del entorno educativo.

Su propósito es ofrecer herramientas que permitan organizar información relacionada con usuarios, alimentos y menús diarios, facilitando el seguimiento y la administración de información nutricional.

El sistema está orientado a la comunidad educativa y contempla diferentes perfiles de acceso, como estudiantes, docentes, nutricionistas y administradores.

## Contexto para continuar el proyecto en otra computadora

Este README resume el estado funcional y las decisiones de integración para que otra persona o una nueva conversación de Copilot pueda continuar el trabajo sin depender del contexto de esta computadora.

- **Repositorio:** [chrischidori27-debug/SmartNutriTracker-jefes](https://github.com/chrischidori27-debug/SmartNutriTracker-jefes).
- **Rama de entrega:** `main`.
- **Solución:** `SmartNutriTracker.slnx`; el proyecto web está en `SmartNutriTracker/SmartNutriTracker.csproj`.
- **Arquitectura actual:** aplicación web Blazor Web App con renderizado interactivo en servidor, .NET 10, Entity Framework Core y SQL Server.
- **Integración de grupos:** las funciones de los seis equipos están adaptadas en esta misma aplicación Blazor; no se agregó como segundo sistema la solución API/WASM independiente de la rama final del Equipo 2.
- **Datos:** la base LocalDB y sus registros de prueba viven en la computadora donde se creó la base; GitHub contiene el código, no copia esa base ni sincroniza los datos locales.
- **Autenticación:** la interfaz Blazor usa su sesión interactiva. La API REST usa JWT Bearer y requiere un secreto local configurado antes de iniciar la aplicación.
- **Pruebas:** `SmartNutriTracker.Tests` contiene pruebas unitarias para JWT e IMC; el workflow de GitHub Actions restaura, compila y ejecuta las pruebas.

### Módulos integrados y ubicación del código

Las rutas de esta tabla son relativas a la carpeta `SmartNutriTracker/`.

| Área | Funciones integradas | Código principal |
|---|---|---|
| Equipo 1: cuentas y seguridad | Registro e inicio de sesión, contraseñas con hash, roles, administración de usuarios y auditoría. El menú y las páginas filtran por rol. | `Servicios/UsuarioServicio.cs`, `Servicios/SesionServicio.cs`, `Components/Pages/Login.razor`, `Components/Pages/Registro.razor`, `Components/Pages/Usuarios.razor`, `Components/Pages/Seguridad.razor` |
| Equipo 2: perfiles y seguimiento | Alta de perfil, controles físicos, objetivo, reporte semanal, gráfica de peso/IMC, impresión, panel para personal y página de perfil propio para estudiantes. La actualización propia se resuelve por el ID de usuario de la sesión, no por un ID de perfil enviado desde la página. | `Servicios/PerfilEstudianteServicio.cs`, `Api/PerfilDtos.cs`, `Components/Pages/Estudiantes.razor`, `Components/Pages/MiPerfil.razor`, `Components/Pages/PanelEstudiantes.razor`, `Components/Shared/StudentTrendChart.razor` |
| Equipo 3: alimentos y menús | Administración de alimentos e información nutricional; creación y consulta de menús diarios con sus alimentos y resumen nutricional. | `Components/Pages/Alimentos.razor`, `Components/Pages/Menus.razor`, `Servicios/NutricionServicio.cs` |
| Equipo 4: consumos y hábitos | Registro diario de consumos y hábitos, validación de registros, historial propio o de estudiantes seleccionados por personal, detalle de alimentos e impresión. | `Components/Pages/ConsumoAlimentos.razor`, `Components/Pages/HabitosDiarios.razor`, `Components/Pages/HistorialHabitos.razor`, `Servicios/ConsumoServicio.cs`, `Servicios/HabitoServicio.cs` |
| Equipo 5: recomendaciones | Recomendaciones de menús según perfil, objetivo y cálculos nutricionales, con resumen de comidas y nutrientes. | `Components/Pages/Recomendaciones.razor`, `Servicios/RecomendacionServicio.cs`, `Servicios/CalculosNutricionales.cs` |
| Equipo 6: alertas y notificaciones | Bandeja por usuario, recordatorios, alertas, contador de no leídas, auditoría, logs globales y documentación OpenAPI/Swagger. | `Components/Pages/Notificaciones.razor`, `Servicios/NotificacionServicio.cs`, `Servicios/AlertaServicio.cs`, `Logging/`, `Middleware/`, `Api/NotificacionesEndpoints.cs` |
| Citas nutricionales (alcance del PDF) | Solicitud de cita por estudiantes; confirmación, rechazo y cancelación por las personas autorizadas; disponibilidad por nutricionista. | `Components/Pages/Citas.razor`, `Servicios/CitaNutricionalServicio.cs`, `Modelos/CitaNutricional.cs` |

### Decisiones y límites que deben conservarse

- Los cambios de grupos se adaptan a las entidades, servicios, navegación y estilos de la aplicación Blazor existente; no se deben copiar soluciones paralelas completas ni reemplazar la aplicación.
- No borrar ni recrear la base de datos para integrar cambios. La aplicación crea la estructura inicial y aplica las adiciones previstas; los datos de LocalDB son locales y deben conservarse al desarrollar.
- La sesión se mantiene en el circuito interactivo de Blazor. Actualmente no es una autenticación persistente: al recargar la página o reiniciar la aplicación puede ser necesario iniciar sesión otra vez.
- JWT protege los endpoints de API; la sesión interactiva de Blazor es independiente y no persiste al recargar la página o reiniciar la aplicación.
- El panel presenta rangos generales de IMC únicamente como referencia visual. Para menores de edad, la interpretación clínica requiere percentiles por edad y sexo; no presentar el valor del panel como diagnóstico.
- No guardar contraseñas, tokens, cadenas de conexión con credenciales, bases de datos locales ni ejecutables publicados en Git. Configurar credenciales y cadenas privadas en la computadora de desarrollo.

### Preparar otra computadora

1. Instalar el SDK de .NET 10 y, si se usará la configuración local predeterminada, SQL Server LocalDB.
2. Clonar la rama principal:

   ```bash
   git clone --branch main https://github.com/chrischidori27-debug/SmartNutriTracker-jefes.git
   cd SmartNutriTracker-jefes
   ```

3. Revisar `SmartNutriTracker/appsettings.json`. La cadena predeterminada usa `(localdb)\MSSQLLocalDB`; LocalDB es específica de Windows. En otro sistema operativo, configurar una instancia SQL Server compatible y accesible desde esa computadora. No copiar la base física de otra persona ni añadir credenciales privadas al repositorio.
4. Configurar el secreto JWT en User Secrets (no lo guardes en `appsettings.json` ni en Git). Desde PowerShell:

   ```powershell
   $bytes = New-Object byte[] 48
   [System.Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($bytes)
   dotnet user-secrets set "Jwt:SigningKey" ([Convert]::ToBase64String($bytes)) --project SmartNutriTracker/SmartNutriTracker.csproj
   ```

5. Restaurar, compilar, probar y ejecutar desde la raíz:

   ```bash
   dotnet restore SmartNutriTracker.slnx
   dotnet test SmartNutriTracker.slnx
   dotnet run --project SmartNutriTracker/SmartNutriTracker.csproj
   ```

6. Abrir la dirección local que indique `dotnet run`. Para crear los datos de demostración en una base de desarrollo, habilita el seeder solo localmente:

   ```powershell
   dotnet user-secrets set "DemoData:Enabled" "true" --project SmartNutriTracker/SmartNutriTracker.csproj
   dotnet user-secrets set "DemoData:Password" "<contraseña local de demostración>" --project SmartNutriTracker/SmartNutriTracker.csproj
   ```

   El seeder solo corre en `Development`, es idempotente y crea los usuarios, perfiles y registros sintéticos descritos más abajo. Desactiva `DemoData:Enabled` o elimina esos secretos cuando ya no necesites los datos; no uses cuentas de demostración en producción. Las cuentas y datos de LocalDB de otra computadora no se descargan con el repositorio.

## 🎯 Objetivos

- Promover hábitos de alimentación saludable.
- Facilitar la administración de información nutricional.
- Organizar alimentos y menús diarios.
- Gestionar usuarios mediante roles y permisos.
- Ofrecer una interfaz intuitiva, moderna y accesible.

## 📖 Historias de usuario que aborda el proyecto

SmartNutriTracker se desarrolla a partir de un conjunto de historias de usuario que representan las necesidades principales de la comunidad educativa. Estas historias permiten organizar el desarrollo del sistema y establecer las funcionalidades que se buscan implementar.

El proyecto reúne seis áreas de trabajo: autenticación y seguridad, perfiles estudiantiles, alimentos y menús, hábitos diarios, recomendaciones nutricionales y notificaciones/documentación.

### Equipo 1: Autenticación y Seguridad

Esta área se enfoca en proteger el acceso a la plataforma, administrar los perfiles de usuario y mantener un control sobre las operaciones del sistema.

| Código | Historia de usuario | ¿Cómo la aborda SmartNutriTracker? |
|---|---|---|
| HU-01 | Registro de usuarios con roles | El registro público crea estudiantes. Las cuentas de personal se crean desde la administración de usuarios; las contraseñas se almacenan mediante hash. |
| HU-02 | Inicio de sesión | Mediante la validación del correo electrónico y la contraseña, verificando las credenciales almacenadas y el estado de la cuenta. |
| HU-03 | Autenticación mediante JWT | `POST /api/auth/login` emite tokens Bearer y la API valida firma, emisor, audiencia y expiración. |
| HU-04 | Gestión de roles y permisos | Los roles Administrador, Docente, Estudiante y Nutricionista controlan el acceso a páginas y endpoints; los estudiantes solo consultan sus propios menús y notificaciones. |
| HU-05 | Registro de auditoría | Mediante la tabla `LogsAuditoria`, diseñada para almacenar eventos y operaciones realizadas dentro del sistema. |

### Equipo 2: Perfiles y seguimiento estudiantil

| Código | Historia de usuario | ¿Cómo la aborda SmartNutriTracker? |
|---|---|---|
| HU-08 | Registrar perfil de estudiante | Crea el usuario estudiante junto con su perfil, objetivo nutricional y control físico inicial. |
| HU-09 | Consultar perfil | Presenta los datos y el historial de controles del estudiante. |
| HU-10 | Actualizar seguimiento físico | Registra controles de peso y objetivo desde el personal autorizado o desde el perfil propio del estudiante; solicita confirmación ante cambios grandes. |
| HU-11 | Reporte nutricional semanal | Resume controles, peso promedio, peso final, IMC y variación por semana; incluye gráfica de tendencia y permite imprimir o guardar como PDF desde el navegador. |
| Panel de seguimiento | Resumen operativo | El personal autorizado consulta objetivos, controles recientes y una distribución informativa del IMC registrado. |

> La distribución de IMC del panel usa rangos generales solo como referencia visual. En menores de edad, la interpretación requiere percentiles por edad y sexo y no debe tomarse como diagnóstico.

### Equipo 3: Gestión de Alimentos

Esta área busca facilitar la administración de información nutricional y la organización de menús diarios para la comunidad educativa.

| Código | Historia de usuario | ¿Cómo la aborda SmartNutriTracker? |
|---|---|---|
| HU-14 | Registrar alimentos | Mediante un módulo destinado al registro de alimentos y sus respectivos valores nutricionales, como calorías, proteínas, carbohidratos, grasas y fibra. |
| HU-15 | Editar y eliminar alimentos | Mediante operaciones de actualización y eliminación de registros de alimentos almacenados en la base de datos. |
| HU-16 | Crear menús diarios | Mediante la organización de alimentos en menús asociados a una fecha y a un usuario responsable. |
| HU-17 | Consultar resumen nutricional | Mediante el cálculo y la presentación de los valores nutricionales de los alimentos incluidos en cada menú. |

### Equipo 4: Hábitos diarios

| Código | Historia de usuario | ¿Cómo la aborda SmartNutriTracker? |
|---|---|---|
| HU-19 | Registrar consumo de alimentos | Permite anotar porciones por comida y fecha, con sus valores nutricionales calculados. |
| HU-20 | Registrar hábitos diarios | Guarda horas de sueño, agua y actividad física por estudiante y día. |
| HU-21 | Consultar historial de hábitos | Muestra resúmenes comparativos, detalle de alimentos por comida y permite imprimir el historial; el personal autorizado puede consultar el historial del estudiante desde su perfil. |
| HU-22 | Validar registros diarios | Evita fechas futuras, valores fuera de rango y más de un registro de hábitos por día. |

> La base SQL local de pruebas puede contener perfiles y registros sintéticos para estudiantes de demostración. Son datos de prueba, no información de estudiantes reales; solo existen en la base local donde fueron creados y no se transfieren por Git.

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
| HU-02 | Parcial: valida credenciales y mantiene la sesión en el circuito interactivo de Blazor; la persistencia tras recargar o reiniciar la aplicación sigue pendiente. |
| HU-03 | Implementada para la API: login JWT y autorización Bearer en endpoints protegidos. La sesión interactiva de Blazor es independiente y no persiste tras recargar. |
| HU-04 | Implementada: permisos por rol en páginas y API; el registro público solo permite crear estudiantes. |
| HU-05 | Parcial: hay auditoría persistida y consulta de eventos, pero no todas las acciones registran de forma consistente al usuario que las ejecutó. |
| HU-08–HU-11 | Implementadas: perfiles, consulta propia de estudiante, actualización con validación, panel del personal, gráficas de tendencia y reporte semanal imprimible. |
| HU-14 | Implementada: registro y consulta de alimentos con información nutricional. |
| HU-15 | Implementada: edición, activación y eliminación segura de alimentos. |
| HU-16 | Implementada: creación de menús diarios y administración de sus alimentos. |
| HU-17 | Implementada: resumen nutricional de menús y alimentos. |
| HU-19–HU-22 | Implementadas: consumo de alimentos, hábitos diarios e historial comparativo con detalle de alimentos, impresión y validación de registros. |
| HU-23–HU-26 | Implementadas: recomendaciones personalizadas, cálculo de IMC, objetivos, menús sugeridos y resumen nutricional. |
| HU-27–HU-29 | Implementadas: alertas, notificaciones, recordatorios, logs y auditoría. |
| HU-32 | Implementada: documento OpenAPI y Swagger UI. |
| Citas nutricionales | Implementadas: el estudiante solicita una fecha/hora y nutricionista; nutricionista confirma o rechaza; estudiante o nutricionista pueden cancelar. No se permite más de una cita activa con el mismo nutricionista a la misma hora. |

Estas historias constituyen la base funcional del proyecto y orientan su evolución hacia una plataforma integral de gestión nutricional educativa.

### Acceso por rol en la interfaz

- **Estudiante:** perfil y seguimiento propio, consumo, hábitos, historial, recomendaciones y notificaciones.
- **Docente:** panel y seguimiento de estudiantes, historial de hábitos/alimentación de estudiantes seleccionados y notificaciones.
- **Nutricionista:** alimentos, menús, panel y seguimiento de estudiantes, recomendaciones y notificaciones.
- **Administrador:** gestión de usuarios y seguridad, además de las funciones de panel, seguimiento, historial y nutrición.

El menú oculta las opciones de otros perfiles y las páginas protegidas comprueban el rol. La sesión de la interfaz vive en el circuito interactivo; cerrar sesión la termina y recargar o reiniciar la aplicación requiere iniciar sesión otra vez. Los clientes de la API deben autenticarse por separado con JWT.

Los menús diarios creados por nutricionistas quedan asociados al usuario responsable, pero actualmente la interfaz de estudiantes no incluye una pantalla para consultar esos menús. El endpoint de nutrición permite consultar únicamente el resumen de un menú propio cuando se conoce su ID; las recomendaciones generadas son una función distinta.

### Rutas principales

| Ruta | Acceso en la interfaz | Función |
|---|---|---|
| `/mi-perfil` | Estudiante | Consulta y actualización del propio perfil y sus controles. |
| `/consumo`, `/habitos`, `/historial` | Estudiante; el historial también permite consulta del personal autorizado | Registro de consumos y hábitos e historial diario. |
| `/panel-estudiantes`, `/estudiantes` | Administrador, Docente y Nutricionista | Resumen, perfiles, controles y reportes del alumnado. |
| `/alimentos`, `/menus` | Administrador y Nutricionista | Gestión nutricional y menús diarios. |
| `/recomendaciones` | Administrador, Nutricionista y Estudiante | Recomendaciones nutricionales. |
| `/citas` | Administrador, Nutricionista y Estudiante | Solicitud y gestión de citas nutricionales. |
| `/notificaciones` | Usuario con sesión iniciada | Bandeja de alertas, recordatorios y notificaciones. |
| `/usuarios`, `/seguridad`, `/swagger` | Administrador | Administración, seguridad y documentación de API. |

## ✨ Funcionalidades del sistema

| Funcionalidad | Descripción |
|---|---|
| Registro de usuarios | Permite registrar nuevos usuarios. |
| Gestión de contraseñas | Almacenamiento de contraseñas protegidas mediante hash. |
| Roles de usuario | Diferenciación de perfiles y responsabilidades. |
| Gestión de alimentos | Módulo destinado a administrar alimentos e información nutricional. |
| Menús diarios | Módulo destinado a organizar menús nutricionales. |
| Perfiles y seguimiento | Registro de estudiantes, controles físicos e informes semanales. |
| Panel estudiantil | Resumen de objetivos y controles; gráficas de evolución de peso e IMC. |
| Hábitos diarios | Registro de consumo, sueño, hidratación y actividad física; historial comparativo propio o de estudiantes seleccionados por personal autorizado, con opción de impresión. |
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
| CitasNutricionales | Solicitudes de cita, profesional, fecha/hora, motivo y estado; una cita activa por nutricionista y horario. |
| PerfilesEstudiante / HistorialFisico | Perfil estudiantil, objetivo y controles físicos de peso, altura e IMC. |
| ConsumosAlimentos / HabitosDiarios | Consumos de alimentos y registros diarios de hábitos. |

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

> LocalDB trabaja por usuario de Windows. Abre SSMS con el mismo usuario de Windows que ejecuta la aplicación. La instancia y los archivos de base de datos de una computadora no aparecen automáticamente en otra.

Para ver la ubicación real de los archivos de la instancia local, ejecuta:

```sql
USE SmartNutriTracker;
SELECT name, physical_name FROM sys.database_files;
```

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
git clone --branch main https://github.com/chrischidori27-debug/SmartNutriTracker-jefes.git
cd SmartNutriTracker-jefes
```

### 2. Abrir el proyecto

Desde la raíz del repositorio abre `SmartNutriTracker.slnx` o `SmartNutriTracker/SmartNutriTracker.csproj` con Visual Studio.

### 3. Configurar la conexión a SQL Server

Abre `SmartNutriTracker/appsettings.json` y verifica que la cadena de conexión corresponda a tu instancia de SQL Server LocalDB:

```json
{
  "ConnectionStrings": {
    "ConexionSQL": "Server=(localdb)\\MSSQLLocalDB;Database=SmartNutriTracker;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

Al iniciar, la aplicación ejecuta `EnsureCreatedAsync()` y asegura condicionalmente las tablas añadidas para instalaciones existentes, incluida `CitasNutricionales`, sin borrar datos. `EnsureCreatedAsync()` no es un sistema de migraciones para actualizar automáticamente tablas existentes: revisa los cambios de esquema antes de reutilizar una base antigua y nunca borres la base para “actualizarla” sin respaldo.

### 4. Restaurar dependencias

```bash
dotnet restore SmartNutriTracker.slnx
```

### 5. Compilar el proyecto

```bash
dotnet build SmartNutriTracker.slnx
```

### 6. Ejecutar la aplicación

```bash
dotnet run --project SmartNutriTracker/SmartNutriTracker.csproj
```

Abre la dirección local que indique `dotnet run`. La cadena de conexión predeterminada usa SQL Server LocalDB de Windows; en otro sistema operativo configura una instancia compatible y accesible. No se debe subir la base de datos local ni credenciales privadas al repositorio.

La aplicación requiere `Jwt:SigningKey` con al menos 32 bytes, configurado mediante User Secrets o la variable de entorno `Jwt__SigningKey`. Para emitir tokens, usa `POST /api/auth/login` con `{ "correo": "...", "contrasena": "..." }` y envía el token en `Authorization: Bearer <token>`. `POST /api/auth/registro` solo crea cuentas de estudiante.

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
│   │   ├── Home.razor / Login.razor / Registro.razor
│   │   ├── Alimentos.razor / Menus.razor / Imc.razor
│   │   ├── Recomendaciones.razor / Notificaciones.razor
│   │   ├── Estudiantes.razor / MiPerfil.razor / PanelEstudiantes.razor
│   │   ├── ConsumoAlimentos.razor / HabitosDiarios.razor / HistorialHabitos.razor
│   │   └── Usuarios.razor / Seguridad.razor
│   │
│   ├── Shared/
│   │   └── StudentTrendChart.razor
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
│   ├── PerfilEstudiante.cs / HistorialFisico.cs
│   ├── ConsumoAlimento.cs / HabitoDiario.cs
│   └── SmartNutriTrackerContext.cs
│
├── Servicios/
│   ├── UsuarioServicio.cs / ImcServicio.cs / NutricionServicio.cs
│   ├── RecomendacionServicio.cs / AuditoriaServicio.cs / SesionServicio.cs
│   ├── NotificacionServicio.cs / AlertaServicio.cs
│   ├── ContadorNotificacionesServicio.cs / PerfilEstudianteServicio.cs
│   ├── ConsumoServicio.cs / HabitoServicio.cs
│   └── CalculosNutricionales.cs / ValidadorCampos.cs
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

- Contraseñas almacenadas mediante hash y tokens JWT firmados con una clave local no versionada.
- Validación de datos durante el registro.
- Comprobación de correos electrónicos duplicados.
- Restricción del registro público al rol Estudiante; el personal requiere una cuenta creada por administración.
- Autorización de endpoints API y control de propiedad de menús/notificaciones para estudiantes.
- Separación de responsabilidades mediante servicios y modelos.

No uses las credenciales de demostración en producción. Protege los User Secrets y genera una clave JWT distinta por entorno.

## 👥 Equipo de desarrollo

Proyecto académico desarrollado como parte de la asignatura de **Programación Web III**.

| Información | Detalle |
|---|---|
| Institución | Universidad del Valle (UNIVALLE) |
| Proyecto | SmartNutriTracker |
| Asignatura | Programación Web III |
| Repositorio | [GitHub - SmartNutriTracker-jefes](https://github.com/chrischidori27-debug/SmartNutriTracker-jefes) |

## 📌 Estado del proyecto

<div align="center">

<img src="https://img.shields.io/badge/Version-1.0-22C55E?style=for-the-badge">
<img src="https://img.shields.io/badge/Estado-En%20desarrollo-2563EB?style=for-the-badge">

<br><br>


</div>

## 🔔 Notificaciones, alertas y logs (Equipo 6)

- **HU-27 – Alertas:** al agregar o quitar alimentos de un menú se evalúa el total del día por estudiante. Si supera `CaloriasMaximas`, baja de `CaloriasMinimas` o supera `PorcentajeGrasaMaximo`, se crea una alerta para todos los docentes. También se pueden evaluar todas con `POST /api/alertas/evaluar` o con el botón "Evaluar alertas de hoy".
- **HU-28 – Recordatorios y bandeja:** al iniciar la aplicación (y desde el botón "Generar recordatorios" o `POST /api/notificaciones/recordatorios`) se crea un recordatorio para cada usuario activo que aún no registró menú en la fecha actual. La página `/notificaciones` usa el mismo estilo visual que Recomendaciones y el menú lateral muestra una insignia verde con el número de notificaciones sin leer, leída desde la base de datos y actualizada automáticamente al marcar como leídas.
- **Notificación por recomendación:** al generar una recomendación desde la interfaz o desde la API se guarda automáticamente un resumen en la bandeja, vinculado al usuario autenticado cuando corresponda.
- **HU-29 – Logs:** logger global a archivo (`logs/smartnutri-AAAAMMDD.log`), filtros configurables en `appsettings.json`, middleware de solicitudes/errores y auditoría en `LogsAuditoria`. Las últimas líneas se consultan en `GET /api/logs`.
- **HU-32 – Swagger:** UI en `/swagger`, documento OpenAPI en `/openapi/v1.json`. Incluye todos los grupos: Alimentos, Nutrición, Recomendaciones, Notificaciones, Alertas y Logs.
- **JWT:** `POST /api/auth/login` entrega un token para usar los endpoints protegidos; `POST /api/auth/registro` permite el alta pública de estudiantes. La consulta nutricional de un menú por un estudiante solo permite su propio menú.

### Usuarios de demostración local

Al activar el seeder de desarrollo, se crean estas cuentas con la contraseña local configurada en `DemoData:Password`:

| Rol | Correo |
|---|---|
| Nutricionista | `camilo@smartnutri.com`, `americo@smartnutri.com`, `guzman@smartnutri.com`, `oliver@smartnutri.com`, `chris@smartnutri.com` |
| Estudiante | `estudiante1@smartnutri.com`, `estudiante2@smartnutri.com` |
| Docente | `docente1@smartnutri.com`, `docente2@smartnutri.com` |

El seeder también añade alimentos de ejemplo y datos sintéticos para los dos estudiantes. No publica la contraseña ni los hashes en el repositorio.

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
