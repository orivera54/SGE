# Guía Rápida - Sistema de Gestión de Empleados

## Inicio Rápido en 5 Minutos

### 1. Configuración Inicial (Solo primera vez)

**Configurar Base de Datos**:
```
1. Abrir SQL Server Management Studio
2. Ejecutar el archivo: Database/InitDB.sql
3. Verificar que se creó la base de datos SGE_DB
```

**Configurar Conexión**:
```
1. Abrir App.config
2. Verificar la línea:
   Server=localhost;Database=SGE_DB;Integrated Security=true;
3. Cambiar "localhost" por su servidor si es necesario
```

### 2. Iniciar la Aplicación

```
1. Doble clic en SistemaGestionEmpleados.exe
2. La ventana principal se abrirá mostrando la lista de empleados
```

---

## Operaciones Básicas

### ➕ Crear Empleado

```
1. Clic en botón "Nuevo"
2. Completar todos los campos:
   - Nombre Completo
   - Fecha de Contratación
   - Cargo
   - Salario (solo números)
   - Departamento
3. Clic en "Guardar"
```

### ✏️ Editar Empleado

```
1. Seleccionar empleado en la tabla
2. Clic en botón "Editar"
3. Modificar los campos deseados
4. Clic en "Guardar"
```

### 🗑️ Eliminar Empleado

```
1. Seleccionar empleado en la tabla
2. Clic en botón "Eliminar"
3. Confirmar la eliminación
```

### 🔍 Buscar Empleado

**Por Nombre**:
```
1. Escribir nombre (o parte) en el campo de búsqueda
2. Clic en "Buscar"
```

**Por ID**:
```
1. Escribir número de ID en el campo de búsqueda
2. Clic en "Buscar"
```

**Ver Todos**:
```
1. Clic en "Refrescar"
```

---

## Atajos y Consejos

✅ **Doble clic** en un empleado para editarlo rápidamente

✅ **Refrescar** limpia cualquier búsqueda y muestra todos los empleados

✅ Todos los campos son **obligatorios** al crear/editar

✅ El **ID** se genera automáticamente, no se puede modificar

✅ La **eliminación es permanente**, confirme antes de eliminar

---

## Solución Rápida de Problemas

| Problema | Solución |
|----------|----------|
| No conecta a BD | Verificar que SQL Server esté en ejecución |
| Campos obligatorios | Completar todos los campos antes de guardar |
| Salario inválido | Usar solo números (ej: 50000.00) |
| Botón no funciona | Seleccionar un empleado en la tabla primero |
| No hay empleados | Crear uno nuevo con el botón "Nuevo" |

---

## Campos del Formulario

| Campo | Tipo | Ejemplo |
|-------|------|---------|
| Nombre Completo | Texto | Juan Pérez García |
| Fecha Contratación | Fecha | 15/01/2024 |
| Cargo | Texto | Desarrollador Senior |
| Salario | Número | 75000.00 |
| Departamento | Lista | Tecnología |

---

## Departamentos Disponibles

- Recursos Humanos
- Tecnología
- Ventas
- Marketing
- Finanzas
- Operaciones
- Administración

---

**Para más información, consulte el Manual de Usuario completo en `ManualUsuario.md`**

