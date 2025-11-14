# Sistema de Gestión de Empleados (SGE)

El Sistema de Gestión de Empleados (SGE) es una aplicación de escritorio desarrollada en VB.NET que permite gestionar de manera eficiente la información de los empleados de una organización. El sistema implementa las mejores prácticas de desarrollo de software, incluyendo arquitectura en capas, principios SOLID y patrones de diseño modernos.


### Lenguaje y Framework
- **Visual Basic .NET**: Lenguaje de programación principal
- **.NET Framework 4.7.2+**: Plataforma de desarrollo
- **Windows Forms**: Framework para la interfaz gráfica

### Base de Datos
- **SQL Server 2016+**: Sistema de gestión de base de datos
- **Procedimientos Almacenados**: Para todas las operaciones CRUD
- **Índices Optimizados**: Para mejorar el rendimiento de búsquedas

### Herramientas de Desarrollo
- **Visual Studio 2025+**: IDE de desarrollo
- **SQL Server Management Studio**: Gestión de base de datos

## 🏗️ Arquitectura del Sistema

### Arquitectura en Capas (3-Tier)

El sistema está diseñado siguiendo una arquitectura en tres capas claramente separadas:

```
┌─────────────────────────────────────────┐
│     CAPA DE PRESENTACIÓN                │
│  (FormPrincipal, FormEmpleado)          │
│  - Interfaz de usuario                  │
│  - Validación de entrada                │
└─────────────────────────────────────────┘
                  ↓
┌─────────────────────────────────────────┐
│   CAPA DE LÓGICA DE NEGOCIO             │
│  (EmpleadoService, EmpleadoValidador)   │
│  - Reglas de negocio                    │
│  - Validación de datos                  │
│  - Coordinación de operaciones          │
└─────────────────────────────────────────┘
                  ↓
┌─────────────────────────────────────────┐
│     CAPA DE ACCESO A DATOS              │
│  (SqlEmpleadoRepository)                │
│  - Conexión a base de datos             │
│  - Operaciones CRUD                     │
│  - Procedimientos almacenados           │
└─────────────────────────────────────────┘
                  ↓
         ┌─────────────┐
         │ SQL Server  │
         └─────────────┘
```

### Procedimientos Almacenados

1. **sp_ObtenerTodosEmpleados**: Lista todos los empleados
2. **sp_ObtenerEmpleadoPorId**: Obtiene un empleado específico
3. **sp_BuscarEmpleados**: Búsqueda por ID o nombre
4. **sp_InsertarEmpleado**: Crea un nuevo empleado
5. **sp_ActualizarEmpleado**: Actualiza datos de un empleado
6. **sp_EliminarEmpleado**: Elimina un empleado


## Archivos Adjuntos

Con este correo se adjuntan los siguientes archivos:

1. **Código Fuente Completo**
   - Proyecto Visual Studio (.vbproj)
   - Todos los archivos de código fuente
   - Archivo de configuración (App.config)

2. **Base de Datos**
   - Script de inicialización (InitDB.sql)
   - Procedimientos almacenados
   - Datos de prueba


---


## Requisitos del Sistema

- Windows 10 o superior
- .NET Framework 4.7.2 o superior
- SQL Server 2016 o superior (Express Edition compatible)
- Visual Studio 2017 o superior (para desarrollo)

## Configuración Inicial

### 1. Configurar Base de Datos

Ejecute el script de inicialización de la base de datos:

```bash
sqlcmd -S localhost -i Database\InitDB.sql
```

O abra el archivo `Database\InitDB.sql` en SQL Server Management Studio y ejecútelo.

Este script creará:
- Base de datos `SGE_DB`
- Tabla `Empleados` con índices
- Procedimientos almacenados para operaciones CRUD
- Datos de prueba (opcional)

### 2. Configurar Connection String

Edite el archivo `App.config` y ajuste la cadena de conexión según su configuración de SQL Server:

```xml
<add name="SGEConnection" 
     connectionString="Server=localhost;Database=SGE_DB;Integrated Security=true;" 
     providerName="System.Data.SqlClient" />
```

Si usa autenticación SQL Server en lugar de Windows Authentication:

```xml
<add name="SGEConnection" 
     connectionString="Server=localhost;Database=SGE_DB;User Id=sa;Password=tu_password;" 
     providerName="System.Data.SqlClient" />
```

### 3. Compilar el Proyecto

Abra el proyecto en Visual Studio:

```bash
SistemaGestionEmpleados.vbproj
```

O compile desde la línea de comandos:

```bash
msbuild SistemaGestionEmpleados.vbproj /p:Configuration=Release
```

## Estructura del Proyecto

```
SistemaGestionEmpleados/
├── Database/
│   └── InitDB.sql              # Script de inicialización de BD
├── Program.vb                   # Punto de entrada
├── App.config                   # Configuración de la aplicación
└── SistemaGestionEmpleados.vbproj
```

## Arquitectura

El sistema sigue una arquitectura en capas de tres niveles:

1. **Capa de Presentación**: Formularios Windows Forms
2. **Capa de Lógica de Negocio**: Servicios y validación
3. **Capa de Acceso a Datos**: Repositorios y gestión de BD

Principios SOLID aplicados para garantizar mantenibilidad y extensibilidad.


## Autor

**Oscar Javier Rivera**  
Noviembre 2025

## Licencia

Uso interno - Departamento de Recursos Humanos
