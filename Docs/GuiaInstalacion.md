# Guía de Instalación - Sistema de Gestión de Empleados

## Tabla de Contenidos

1. [Requisitos Previos](#requisitos-previos)
2. [Instalación de SQL Server](#instalación-de-sql-server)
3. [Configuración de la Base de Datos](#configuración-de-la-base-de-datos)
4. [Instalación de la Aplicación](#instalación-de-la-aplicación)
5. [Configuración de la Conexión](#configuración-de-la-conexión)
6. [Verificación de la Instalación](#verificación-de-la-instalación)
7. [Solución de Problemas](#solución-de-problemas)

---

## Requisitos Previos

Antes de comenzar la instalación, asegúrese de tener:

### Hardware Mínimo
- Procesador: Intel Core i3 o equivalente
- RAM: 4 GB (8 GB recomendado)
- Disco Duro: 10 GB de espacio libre
- Resolución de Pantalla: 1024x768 o superior

### Software Necesario
- Windows 10 o superior
- .NET Framework 4.7.2 o superior
- SQL Server 2016 o superior (Express Edition es suficiente)
- Permisos de administrador para la instalación

### Verificar .NET Framework

1. Abra el Panel de Control
2. Vaya a "Programas y características"
3. Busque "Microsoft .NET Framework"
4. Verifique que la versión sea 4.7.2 o superior

**Si no está instalado**:
- Descargue desde: https://dotnet.microsoft.com/download/dotnet-framework
- Ejecute el instalador y siga las instrucciones

---

## Instalación de SQL Server

### Opción 1: SQL Server Express (Recomendado para instalaciones individuales)

#### Paso 1: Descargar SQL Server Express

1. Visite: https://www.microsoft.com/sql-server/sql-server-downloads
2. Busque la sección "SQL Server Express"
3. Haga clic en "Descargar ahora"
4. Guarde el archivo de instalación

#### Paso 2: Ejecutar el Instalador

1. Haga doble clic en el archivo descargado
2. Seleccione el tipo de instalación:
   - **Básica**: Instalación rápida con configuración predeterminada (Recomendado)
   - **Personalizada**: Para usuarios avanzados
   - **Descargar medios**: Para instalación offline

#### Paso 3: Instalación Básica

Si eligió "Básica":

1. Acepte los términos de licencia
2. Seleccione la ubicación de instalación (o use la predeterminada)
3. Haga clic en "Instalar"
4. Espere a que se complete la instalación (puede tomar 10-20 minutos)
5. Anote el nombre de la instancia mostrado (generalmente: `localhost\SQLEXPRESS`)
6. Haga clic en "Cerrar"

#### Paso 4: Instalar SQL Server Management Studio (SSMS) - Opcional pero Recomendado

1. El instalador le ofrecerá instalar SSMS
2. Haga clic en "Instalar SSMS"
3. Se abrirá una página web
4. Descargue SSMS
5. Ejecute el instalador de SSMS
6. Siga las instrucciones en pantalla

### Opción 2: SQL Server Standard/Enterprise (Para instalaciones corporativas)

Si su organización ya tiene SQL Server instalado:

1. Obtenga el nombre del servidor de su administrador de TI
2. Obtenga las credenciales de acceso (si usa autenticación SQL)
3. Verifique que tenga permisos para crear bases de datos
4. Continúe con la sección "Configuración de la Base de Datos"

---

## Configuración de la Base de Datos

### Paso 1: Conectarse a SQL Server

#### Usando SQL Server Management Studio (SSMS):

1. Abra SQL Server Management Studio
2. En la ventana "Conectar al servidor":
   - **Tipo de servidor**: Motor de base de datos
   - **Nombre del servidor**: `localhost\SQLEXPRESS` (o el nombre de su servidor)
   - **Autenticación**: Autenticación de Windows (recomendado)
3. Haga clic en "Conectar"

#### Usando Azure Data Studio (Alternativa):

1. Abra Azure Data Studio
2. Haga clic en "Nueva conexión"
3. Ingrese los detalles del servidor
4. Haga clic en "Conectar"

### Paso 2: Ejecutar el Script de Inicialización

1. En SSMS, haga clic en "Archivo" > "Abrir" > "Archivo"
2. Navegue hasta la carpeta de instalación de SGE
3. Abra el archivo: `Database/InitDB.sql`
4. Revise el contenido del script (opcional)
5. Haga clic en "Ejecutar" (F5) o en el botón ▶️
6. Espere a que se complete la ejecución
7. Verifique que aparezca el mensaje: "Comando completado correctamente"

### Paso 3: Verificar la Creación de la Base de Datos

1. En el "Explorador de objetos" de SSMS, expanda "Bases de datos"
2. Haga clic derecho en "Bases de datos" y seleccione "Actualizar"
3. Debería ver la base de datos `SGE_DB`
4. Expanda `SGE_DB` > `Tablas`
5. Verifique que exista la tabla `dbo.Empleados`
6. Expanda `SGE_DB` > `Programación` > `Procedimientos almacenados`
7. Verifique que existan los procedimientos:
   - `sp_ObtenerTodosEmpleados`
   - `sp_ObtenerEmpleadoPorId`
   - `sp_BuscarEmpleados`
   - `sp_InsertarEmpleado`
   - `sp_ActualizarEmpleado`
   - `sp_EliminarEmpleado`

### Paso 4: Insertar Datos de Prueba (Opcional)

Si desea tener datos de ejemplo para probar:

```sql
-- Ejecute este script en SSMS
USE SGE_DB;

INSERT INTO Empleados (NombreCompleto, FechaContratacion, Cargo, Salario, Departamento)
VALUES 
('Juan Pérez García', '2024-01-15', 'Desarrollador Senior', 75000.00, 'Tecnología'),
('María López Ruiz', '2024-02-20', 'Gerente de Recursos Humanos', 90000.00, 'Recursos Humanos'),
('Carlos Martínez Soto', '2024-03-10', 'Analista de Datos', 60000.00, 'Tecnología'),
('Ana Rodríguez Torres', '2024-04-05', 'Diseñadora UX/UI', 65000.00, 'Tecnología'),
('Luis García Fernández', '2024-05-12', 'Contador', 55000.00, 'Finanzas');

SELECT * FROM Empleados;
```

---

## Instalación de la Aplicación

### Paso 1: Obtener los Archivos de la Aplicación

**Opción A: Desde un archivo ZIP**
1. Extraiga el archivo ZIP en una ubicación de su elección
2. Ubicación recomendada: `C:\Program Files\SGE`

**Opción B: Desde un repositorio**
1. Clone o descargue el repositorio
2. Compile el proyecto en Visual Studio (si es necesario)
3. Los archivos ejecutables estarán en la carpeta `bin\Release`

### Paso 2: Verificar los Archivos

Asegúrese de que la carpeta de instalación contenga:

```
SGE/
├── SistemaGestionEmpleados.exe
├── App.config
├── System.Data.SqlClient.dll (si es necesario)
├── Database/
│   └── InitDB.sql
└── Docs/
    ├── ManualUsuario.md
    ├── GuiaRapida.md
    └── GuiaInstalacion.md
```

### Paso 3: Configurar Permisos

1. Haga clic derecho en la carpeta de instalación
2. Seleccione "Propiedades"
3. Vaya a la pestaña "Seguridad"
4. Asegúrese de que su usuario tenga permisos de "Lectura y ejecución"

### Paso 4: Crear Acceso Directo (Opcional)

1. Haga clic derecho en `SistemaGestionEmpleados.exe`
2. Seleccione "Enviar a" > "Escritorio (crear acceso directo)"
3. Renombre el acceso directo a "Sistema de Gestión de Empleados"

---

## Configuración de la Conexión

### Paso 1: Abrir el Archivo de Configuración

1. Navegue a la carpeta de instalación
2. Haga clic derecho en `App.config`
3. Seleccione "Abrir con" > "Bloc de notas" (o su editor preferido)

### Paso 2: Configurar la Cadena de Conexión

Localice la sección `<connectionStrings>`:

```xml
<connectionStrings>
  <add name="SGEConnection" 
       connectionString="Server=localhost;Database=SGE_DB;Integrated Security=true;" 
       providerName="System.Data.SqlClient" />
</connectionStrings>
```

### Paso 3: Ajustar Según su Configuración

#### Configuración 1: SQL Server Express en la misma máquina (Más común)

```xml
connectionString="Server=localhost\SQLEXPRESS;Database=SGE_DB;Integrated Security=true;"
```

o

```xml
connectionString="Server=.\SQLEXPRESS;Database=SGE_DB;Integrated Security=true;"
```

#### Configuración 2: SQL Server en otra máquina

```xml
connectionString="Server=192.168.1.100;Database=SGE_DB;Integrated Security=true;"
```

Reemplace `192.168.1.100` con la dirección IP o nombre del servidor.

#### Configuración 3: Autenticación SQL Server (usuario y contraseña)

```xml
connectionString="Server=localhost;Database=SGE_DB;User Id=sa;Password=MiContraseña123;"
```

**⚠️ IMPORTANTE**: Si usa autenticación SQL, asegúrese de:
- Usar una contraseña segura
- Proteger el archivo App.config
- Considerar encriptar la cadena de conexión en producción

#### Configuración 4: Instancia nombrada personalizada

```xml
connectionString="Server=localhost\MIINSTANCIA;Database=SGE_DB;Integrated Security=true;"
```

Reemplace `MIINSTANCIA` con el nombre de su instancia.

### Paso 4: Guardar y Cerrar

1. Guarde los cambios en `App.config`
2. Cierre el editor

---

## Verificación de la Instalación

### Paso 1: Iniciar la Aplicación

1. Haga doble clic en `SistemaGestionEmpleados.exe`
2. Espere a que se cargue la aplicación

### Paso 2: Verificar la Conexión

**Si la conexión es exitosa**:
- La ventana principal se abrirá
- Verá la tabla de empleados (vacía o con datos de prueba)
- Los botones estarán habilitados

**Si hay un error de conexión**:
- Verá un mensaje de error
- Continúe con la sección "Solución de Problemas"

### Paso 3: Probar Funcionalidad Básica

1. Haga clic en el botón "Nuevo"
2. Complete el formulario con datos de prueba:
   - Nombre: Test Usuario
   - Fecha: Hoy
   - Cargo: Prueba
   - Salario: 50000
   - Departamento: Tecnología
3. Haga clic en "Guardar"
4. Verifique que el empleado aparezca en la tabla
5. Seleccione el empleado y haga clic en "Editar"
6. Modifique algún campo y guarde
7. Verifique que los cambios se reflejen
8. Seleccione el empleado y haga clic en "Eliminar"
9. Confirme la eliminación
10. Verifique que el empleado se haya eliminado

### Paso 4: Verificación Completa

✅ La aplicación inicia sin errores  
✅ Se puede crear un empleado  
✅ Se puede editar un empleado  
✅ Se puede eliminar un empleado  
✅ Se puede buscar empleados  
✅ Los datos persisten después de cerrar y abrir la aplicación  

---

## Solución de Problemas

### Problema 1: "No se pudo conectar a la base de datos"

**Causa**: SQL Server no está en ejecución o la cadena de conexión es incorrecta.

**Solución**:

1. Verificar que SQL Server esté en ejecución:
   - Presione `Win + R`
   - Escriba `services.msc` y presione Enter
   - Busque "SQL Server (MSSQLSERVER)" o "SQL Server (SQLEXPRESS)"
   - Verifique que el estado sea "En ejecución"
   - Si no está en ejecución, haga clic derecho y seleccione "Iniciar"

2. Verificar la cadena de conexión:
   - Abra `App.config`
   - Verifique que el nombre del servidor sea correcto
   - Intente con diferentes formatos: `localhost`, `.\SQLEXPRESS`, `(local)`

3. Probar la conexión manualmente:
   - Abra SSMS
   - Intente conectarse con los mismos parámetros
   - Si SSMS no puede conectarse, el problema es con SQL Server, no con la aplicación

### Problema 2: "La base de datos SGE_DB no existe"

**Causa**: El script de inicialización no se ejecutó correctamente.

**Solución**:

1. Abra SSMS
2. Conéctese al servidor
3. Ejecute el script `InitDB.sql` nuevamente
4. Verifique que no haya errores en la ventana de mensajes
5. Actualice la lista de bases de datos en el Explorador de objetos

### Problema 3: "Error al ejecutar InitDB.sql"

**Causa**: Permisos insuficientes o sintaxis incorrecta.

**Solución**:

1. Verifique que su usuario tenga permisos para crear bases de datos
2. Intente conectarse como administrador (sa)
3. Revise el mensaje de error específico
4. Ejecute el script línea por línea para identificar el problema

### Problema 4: "La aplicación no inicia"

**Causa**: .NET Framework no está instalado o está corrupto.

**Solución**:

1. Verifique la instalación de .NET Framework 4.7.2
2. Reinstale .NET Framework si es necesario
3. Verifique que todos los archivos DLL estén presentes
4. Ejecute la aplicación como administrador

### Problema 5: "Acceso denegado a la base de datos"

**Causa**: El usuario de Windows no tiene permisos en SQL Server.

**Solución**:

1. Abra SSMS como administrador
2. Expanda "Seguridad" > "Inicios de sesión"
3. Haga clic derecho en su usuario de Windows
4. Seleccione "Propiedades"
5. En "Asignación de usuarios", seleccione `SGE_DB`
6. Marque los roles: `db_datareader`, `db_datawriter`, `db_owner`
7. Haga clic en "Aceptar"

### Problema 6: "Error de red o específico de la instancia"

**Causa**: SQL Server no está configurado para aceptar conexiones remotas.

**Solución**:

1. Abra "Administrador de configuración de SQL Server"
2. Expanda "Configuración de red de SQL Server"
3. Seleccione "Protocolos para SQLEXPRESS" (o su instancia)
4. Habilite "TCP/IP"
5. Reinicie el servicio de SQL Server

### Problema 7: "Timeout al conectar"

**Causa**: El servidor SQL está sobrecargado o hay problemas de red.

**Solución**:

1. Aumente el timeout en la cadena de conexión:
   ```xml
   connectionString="Server=localhost;Database=SGE_DB;Integrated Security=true;Connection Timeout=30;"
   ```
2. Verifique la conectividad de red (si es un servidor remoto)
3. Reinicie SQL Server

---

## Instalación en Múltiples Computadoras

### Escenario: Servidor Central con Múltiples Clientes

#### En el Servidor (Una vez):

1. Instale SQL Server (Standard o Enterprise recomendado)
2. Configure SQL Server para aceptar conexiones remotas
3. Abra el puerto 1433 en el firewall
4. Ejecute el script `InitDB.sql`
5. Configure usuarios y permisos

#### En Cada Cliente:

1. Copie la carpeta de la aplicación
2. Edite `App.config` con la dirección del servidor:
   ```xml
   connectionString="Server=192.168.1.100;Database=SGE_DB;Integrated Security=true;"
   ```
3. Verifique la conectividad de red al servidor
4. Inicie la aplicación

---

## Desinstalación

### Desinstalar la Aplicación:

1. Cierre la aplicación si está en ejecución
2. Elimine la carpeta de instalación
3. Elimine el acceso directo del escritorio (si existe)

### Desinstalar la Base de Datos:

1. Abra SSMS
2. Conéctese al servidor
3. Haga clic derecho en `SGE_DB`
4. Seleccione "Eliminar"
5. Marque "Cerrar conexiones existentes"
6. Haga clic en "Aceptar"

### Desinstalar SQL Server (si es necesario):

1. Abra "Panel de Control" > "Programas y características"
2. Busque "Microsoft SQL Server"
3. Seleccione y haga clic en "Desinstalar"
4. Siga las instrucciones del asistente

---

## Mantenimiento

### Copias de Seguridad Recomendadas

**Frecuencia**: Diaria o semanal, según el volumen de cambios

**Procedimiento**:

1. Abra SSMS
2. Haga clic derecho en `SGE_DB`
3. Seleccione "Tareas" > "Hacer copia de seguridad"
4. Configure:
   - Tipo: Completa
   - Destino: Archivo en disco
   - Ubicación: Carpeta de backups
5. Haga clic en "Aceptar"

### Actualizaciones

Cuando haya una nueva versión de la aplicación:

1. Cierre la aplicación en todas las computadoras
2. Haga una copia de seguridad de la base de datos
3. Reemplace los archivos ejecutables
4. Ejecute cualquier script de actualización de base de datos (si se proporciona)
5. Verifique que `App.config` no se haya sobrescrito
6. Inicie la aplicación y verifique el funcionamiento

---

## Checklist de Instalación

Marque cada paso a medida que lo complete:

- [ ] Verificar requisitos de hardware
- [ ] Verificar .NET Framework 4.7.2 o superior
- [ ] Instalar SQL Server
- [ ] Instalar SQL Server Management Studio
- [ ] Conectarse a SQL Server
- [ ] Ejecutar script InitDB.sql
- [ ] Verificar creación de base de datos y tablas
- [ ] Copiar archivos de la aplicación
- [ ] Configurar App.config con cadena de conexión correcta
- [ ] Iniciar la aplicación
- [ ] Verificar conexión exitosa
- [ ] Probar crear empleado
- [ ] Probar editar empleado
- [ ] Probar eliminar empleado
- [ ] Probar búsqueda
- [ ] Crear acceso directo (opcional)
- [ ] Configurar copias de seguridad automáticas
- [ ] Documentar configuración específica de su instalación

---

## Contacto para Soporte

Si encuentra problemas durante la instalación:

1. Revise esta guía completa
2. Consulte la sección "Solución de Problemas"
3. Contacte al departamento de TI de su organización
4. Consulte la documentación técnica para desarrolladores

---

**Versión de la Guía**: 1.0.0  
**Fecha**: Noviembre 2024  
**Compatible con**: SGE v1.0.0

