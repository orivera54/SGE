# Manual de Usuario - Sistema de Gestión de Empleados (SGE)

## Tabla de Contenidos

1. [Introducción](#introducción)
2. [Requisitos del Sistema](#requisitos-del-sistema)
3. [Instalación y Configuración](#instalación-y-configuración)
4. [Inicio de la Aplicación](#inicio-de-la-aplicación)
5. [Interfaz Principal](#interfaz-principal)
6. [Operaciones CRUD](#operaciones-crud)
7. [Funcionalidad de Búsqueda](#funcionalidad-de-búsqueda)
8. [Solución de Problemas](#solución-de-problemas)
9. [Preguntas Frecuentes](#preguntas-frecuentes)

---

## Introducción

El Sistema de Gestión de Empleados (SGE) es una aplicación de escritorio diseñada para el departamento de Recursos Humanos que permite gestionar de manera centralizada y segura la información de los empleados de la empresa.

### Características Principales

- **Gestión Completa de Empleados**: Crear, visualizar, editar y eliminar registros de empleados
- **Búsqueda Rápida**: Localizar empleados por nombre o ID
- **Validación de Datos**: Asegura la integridad de la información ingresada
- **Interfaz Intuitiva**: Diseño simple y fácil de usar
- **Almacenamiento Seguro**: Todos los datos se guardan en SQL Server

---

## Requisitos del Sistema

### Requisitos Mínimos

- **Sistema Operativo**: Windows 10 o superior
- **Framework**: .NET Framework 4.7.2 o superior
- **Base de Datos**: SQL Server 2016 o superior (Express Edition compatible)
- **Memoria RAM**: Mínimo 4 GB
- **Espacio en Disco**: 100 MB para la aplicación
- **Resolución de Pantalla**: 1024x768 o superior

### Software Necesario

1. Microsoft .NET Framework 4.7.2 o superior
2. SQL Server 2016 o superior (puede ser Express Edition)
3. SQL Server Management Studio (opcional, para administración de base de datos)

---

## Instalación y Configuración

### Paso 1: Instalar SQL Server


Si aún no tiene SQL Server instalado:

1. Descargue SQL Server Express desde el sitio oficial de Microsoft
2. Ejecute el instalador y siga las instrucciones en pantalla
3. Durante la instalación, seleccione:
   - **Tipo de instalación**: Básica o Personalizada
   - **Modo de autenticación**: Windows Authentication (recomendado)
4. Anote el nombre de la instancia de SQL Server (por defecto: `localhost` o `.\SQLEXPRESS`)

### Paso 2: Configurar la Base de Datos

1. Localice el archivo `InitDB.sql` en la carpeta `Database` de la aplicación
2. Abra SQL Server Management Studio (SSMS) o cualquier cliente SQL
3. Conéctese a su instancia de SQL Server
4. Abra el archivo `InitDB.sql` en SSMS
5. Ejecute el script completo (presione F5 o haga clic en "Ejecutar")
6. Verifique que la base de datos `SGE_DB` se haya creado correctamente

**Nota**: El script `InitDB.sql` crea automáticamente:
- La base de datos `SGE_DB`
- La tabla `Empleados` con todos sus campos
- Los índices necesarios para búsquedas rápidas
- Los procedimientos almacenados para operaciones CRUD

### Paso 3: Configurar la Cadena de Conexión

1. Localice el archivo `App.config` en la carpeta de instalación de la aplicación
2. Abra el archivo con un editor de texto (Notepad, Notepad++, etc.)
3. Busque la sección `<connectionStrings>`
4. Modifique la cadena de conexión según su configuración:

```xml
<connectionStrings>
  <add name="SGEConnection" 
       connectionString="Server=localhost;Database=SGE_DB;Integrated Security=true;" 
       providerName="System.Data.SqlClient" />
</connectionStrings>
```

**Parámetros de la cadena de conexión**:
- `Server`: Nombre del servidor SQL (ej: `localhost`, `.\SQLEXPRESS`, `192.168.1.100`)
- `Database`: Nombre de la base de datos (debe ser `SGE_DB`)
- `Integrated Security=true`: Usa autenticación de Windows

**Si usa autenticación SQL Server** (usuario y contraseña):
```xml
connectionString="Server=localhost;Database=SGE_DB;User Id=usuario;Password=contraseña;"
```

5. Guarde el archivo `App.config`

### Paso 4: Instalar la Aplicación

1. Copie la carpeta de la aplicación a una ubicación en su computadora (ej: `C:\Program Files\SGE`)
2. Asegúrese de que todos los archivos estén presentes:
   - `SistemaGestionEmpleados.exe`
   - `App.config`
   - Archivos DLL necesarios
3. Cree un acceso directo en el escritorio si lo desea

---

## Inicio de la Aplicación

### Primera Ejecución

1. Haga doble clic en `SistemaGestionEmpleados.exe`
2. La aplicación intentará conectarse a la base de datos
3. Si la conexión es exitosa, se mostrará la ventana principal
4. Si hay un error de conexión, verifique:
   - Que SQL Server esté en ejecución
   - Que la cadena de conexión en `App.config` sea correcta
   - Que la base de datos `SGE_DB` exista

### Ventana de Inicio

Al iniciar la aplicación correctamente, verá:
- La ventana principal con el título "Sistema de Gestión de Empleados"
- Una tabla (DataGridView) que muestra todos los empleados registrados
- Botones de operación en la parte superior o lateral
- Un campo de búsqueda para localizar empleados

---

## Interfaz Principal

### Componentes de la Ventana Principal

La ventana principal (`FormPrincipal`) contiene los siguientes elementos:

#### 1. Tabla de Empleados (DataGridView)
Muestra todos los empleados registrados con las siguientes columnas:
- **ID**: Identificador único del empleado
- **Nombre Completo**: Nombre y apellidos del empleado
- **Fecha de Contratación**: Fecha en que el empleado fue contratado
- **Cargo**: Puesto o posición del empleado
- **Salario**: Salario del empleado (formato monetario)
- **Departamento**: Departamento al que pertenece el empleado

#### 2. Barra de Búsqueda
- **Campo de texto**: Para ingresar el criterio de búsqueda (nombre o ID)
- **Botón "Buscar"**: Ejecuta la búsqueda
- **Botón "Refrescar"**: Recarga la lista completa de empleados

#### 3. Botones de Operación
- **Nuevo**: Abre el formulario para crear un nuevo empleado
- **Editar**: Abre el formulario para modificar el empleado seleccionado
- **Eliminar**: Elimina el empleado seleccionado (con confirmación)

### Navegación

- Use el mouse para seleccionar un empleado en la tabla
- Haga doble clic en un empleado para editarlo rápidamente
- Use los botones para realizar operaciones
- La tabla se actualiza automáticamente después de cada operación

---

## Operaciones CRUD

### Crear un Nuevo Empleado

**Pasos**:

1. En la ventana principal, haga clic en el botón **"Nuevo"**
2. Se abrirá el formulario "Empleado" en modo creación
3. Complete todos los campos obligatorios:
   - **Nombre Completo**: Ingrese el nombre y apellidos del empleado
   - **Fecha de Contratación**: Seleccione la fecha usando el calendario
   - **Cargo**: Ingrese el puesto o posición (ej: "Desarrollador", "Gerente")
   - **Salario**: Ingrese el salario en formato numérico (ej: 50000.00)
   - **Departamento**: Seleccione el departamento del menú desplegable
4. Haga clic en el botón **"Guardar"**
5. Si todos los datos son válidos:
   - Verá un mensaje de confirmación: "Empleado creado exitosamente"
   - El formulario se cerrará automáticamente
   - La tabla principal se actualizará mostrando el nuevo empleado
6. Si hay errores de validación:
   - Verá un mensaje indicando qué campos necesitan corrección
   - Corrija los errores y vuelva a hacer clic en "Guardar"

**Validaciones**:
- Todos los campos son obligatorios
- El nombre completo no puede estar vacío
- La fecha de contratación debe ser válida
- El salario debe ser un número positivo
- Debe seleccionar un departamento

**Ejemplo**:
```
Nombre Completo: Juan Pérez García
Fecha de Contratación: 15/01/2024
Cargo: Desarrollador Senior
Salario: 75000.00
Departamento: Tecnología
```

### Visualizar Empleados

**Ver Todos los Empleados**:
1. Al abrir la aplicación, la tabla muestra automáticamente todos los empleados
2. Para actualizar la lista, haga clic en el botón **"Refrescar"**

**Ver Detalles de un Empleado**:
1. Seleccione un empleado en la tabla haciendo clic en su fila
2. Los detalles se muestran en las columnas de la tabla
3. Para ver más detalles o editar, haga clic en **"Editar"**

### Editar un Empleado Existente

**Pasos**:

1. En la ventana principal, seleccione el empleado que desea editar
2. Haga clic en el botón **"Editar"** (o haga doble clic en la fila del empleado)
3. Se abrirá el formulario "Empleado" en modo edición
4. Los campos se cargarán con los datos actuales del empleado
5. Modifique los campos que desee actualizar
6. Haga clic en el botón **"Guardar"**
7. Si todos los datos son válidos:
   - Verá un mensaje de confirmación: "Empleado actualizado exitosamente"
   - El formulario se cerrará automáticamente
   - La tabla principal se actualizará con los nuevos datos
8. Para cancelar sin guardar cambios, haga clic en **"Cancelar"**

**Nota**: El ID del empleado no se puede modificar, ya que es un identificador único generado automáticamente.

### Eliminar un Empleado

**Pasos**:

1. En la ventana principal, seleccione el empleado que desea eliminar
2. Haga clic en el botón **"Eliminar"**
3. Aparecerá un cuadro de diálogo de confirmación:
   - "¿Está seguro de que desea eliminar al empleado [Nombre]?"
4. Opciones:
   - Haga clic en **"Sí"** para confirmar la eliminación
   - Haga clic en **"No"** para cancelar
5. Si confirma la eliminación:
   - El empleado se eliminará permanentemente de la base de datos
   - Verá un mensaje: "Empleado eliminado exitosamente"
   - La tabla se actualizará automáticamente

**⚠️ ADVERTENCIA**: La eliminación es permanente y no se puede deshacer. Asegúrese de seleccionar el empleado correcto antes de confirmar.

---

## Funcionalidad de Búsqueda

El SGE ofrece una potente funcionalidad de búsqueda para localizar empleados rápidamente.

### Buscar por Nombre

**Pasos**:

1. En el campo de búsqueda, ingrese el nombre o parte del nombre del empleado
2. Haga clic en el botón **"Buscar"**
3. La tabla mostrará solo los empleados cuyos nombres contengan el texto ingresado

**Ejemplos**:
- Buscar "Juan" mostrará: Juan Pérez, María Juana, Juan Carlos López
- Buscar "Pérez" mostrará: Juan Pérez García, Ana Pérez Rodríguez
- Buscar "Gar" mostrará: Juan Pérez García, Carlos García

**Características**:
- La búsqueda no distingue entre mayúsculas y minúsculas
- Busca coincidencias parciales (no necesita el nombre completo)
- Busca en cualquier parte del nombre (inicio, medio o final)

### Buscar por ID

**Pasos**:

1. En el campo de búsqueda, ingrese el ID numérico del empleado
2. Haga clic en el botón **"Buscar"**
3. La tabla mostrará solo el empleado con ese ID exacto

**Ejemplo**:
- Buscar "5" mostrará solo el empleado con ID = 5

### Resultados de Búsqueda

**Si se encuentran resultados**:
- La tabla mostrará solo los empleados que coincidan con el criterio
- Puede realizar operaciones (editar, eliminar) sobre los resultados

**Si no se encuentran resultados**:
- Verá un mensaje: "No se encontraron empleados con el criterio especificado"
- La tabla quedará vacía

### Limpiar Búsqueda y Ver Todos

Para volver a ver todos los empleados después de una búsqueda:

1. Borre el contenido del campo de búsqueda
2. Haga clic en el botón **"Refrescar"**
3. La tabla mostrará nuevamente todos los empleados

**Atajo**: También puede hacer clic directamente en "Refrescar" sin borrar el campo de búsqueda.

---

## Solución de Problemas

### Error: "No se pudo conectar a la base de datos"

**Causas posibles**:
1. SQL Server no está en ejecución
2. La cadena de conexión en `App.config` es incorrecta
3. La base de datos `SGE_DB` no existe
4. Problemas de permisos de usuario

**Soluciones**:
1. Verifique que SQL Server esté en ejecución:
   - Abra "Servicios" de Windows
   - Busque "SQL Server (MSSQLSERVER)" o "SQL Server (SQLEXPRESS)"
   - Asegúrese de que el estado sea "En ejecución"
2. Revise la cadena de conexión en `App.config`
3. Ejecute nuevamente el script `InitDB.sql`
4. Verifique que su usuario de Windows tenga permisos en SQL Server

### Error: "Por favor complete todos los campos obligatorios"

**Causa**: Uno o más campos obligatorios están vacíos.

**Solución**: Complete todos los campos marcados como obligatorios:
- Nombre Completo
- Fecha de Contratación
- Cargo
- Salario
- Departamento

### Error: "El valor ingresado en Salario no es válido"

**Causa**: El salario contiene caracteres no numéricos o formato incorrecto.

**Solución**: 
- Ingrese solo números y punto decimal
- Ejemplo correcto: `50000.00` o `50000`
- Ejemplo incorrecto: `$50,000` o `cincuenta mil`

### La tabla no muestra empleados

**Causas posibles**:
1. No hay empleados registrados en la base de datos
2. Hay un filtro de búsqueda activo
3. Error de conexión a la base de datos

**Soluciones**:
1. Cree un nuevo empleado usando el botón "Nuevo"
2. Haga clic en "Refrescar" para limpiar filtros
3. Verifique la conexión a la base de datos

### El botón "Editar" o "Eliminar" no funciona

**Causa**: No hay ningún empleado seleccionado en la tabla.

**Solución**: Haga clic en una fila de la tabla para seleccionar un empleado antes de usar estos botones.

---

## Preguntas Frecuentes

### ¿Puedo usar la aplicación en múltiples computadoras?

Sí, siempre que todas las computadoras:
- Tengan acceso al mismo servidor SQL Server
- Tengan la aplicación instalada
- Tengan configurada la misma cadena de conexión en `App.config`

### ¿Los datos se guardan automáticamente?

No, debe hacer clic en el botón "Guardar" en el formulario de empleado para que los cambios se guarden en la base de datos.

### ¿Puedo recuperar un empleado eliminado?

No, la eliminación es permanente. Se recomienda tener copias de seguridad regulares de la base de datos.

### ¿Cómo hago una copia de seguridad de los datos?

Use SQL Server Management Studio para crear un backup de la base de datos `SGE_DB`:
1. Abra SSMS y conéctese al servidor
2. Haga clic derecho en la base de datos `SGE_DB`
3. Seleccione "Tareas" > "Hacer copia de seguridad"
4. Siga las instrucciones del asistente

### ¿Puedo agregar más departamentos?

Los departamentos están definidos en el código de la aplicación. Para agregar más departamentos, contacte al administrador del sistema o al equipo de desarrollo.

### ¿Cuántos empleados puedo registrar?

No hay un límite práctico. La base de datos SQL Server puede manejar millones de registros. El rendimiento dependerá del hardware del servidor.

### ¿La aplicación requiere conexión a Internet?

No, la aplicación funciona completamente en red local o en una sola computadora. Solo necesita acceso al servidor SQL Server.

### ¿Puedo exportar los datos a Excel?

Esta funcionalidad no está incluida en la versión actual. Puede usar SQL Server Management Studio para exportar datos a CSV o Excel.

---

## Contacto y Soporte

Para soporte técnico o reportar problemas:
- Contacte al departamento de TI de su empresa
- Envíe un correo al administrador del sistema
- Consulte la documentación técnica para desarrolladores

---

**Versión del Manual**: 1.0.0  
**Fecha de Actualización**: Noviembre 2024  
**Sistema**: Sistema de Gestión de Empleados (SGE)

