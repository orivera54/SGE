# Guía Visual - Sistema de Gestión de Empleados

## Capturas de Pantalla y Descripciones

Esta guía proporciona descripciones detalladas de las pantallas de la aplicación para ayudarle a familiarizarse con la interfaz.

---

## 1. Ventana Principal (FormPrincipal)

### Descripción de la Pantalla

**Título de la Ventana**: "Sistema de Gestión de Empleados"

**Elementos Visuales**:

```
┌─────────────────────────────────────────────────────────────────┐
│ Sistema de Gestión de Empleados                            [_][□][X]│
├─────────────────────────────────────────────────────────────────┤
│                                                                 │
│  Búsqueda: [________________]  [Buscar]  [Refrescar]          │
│                                                                 │
│  [Nuevo]  [Editar]  [Eliminar]                                │
│                                                                 │
│  ┌───────────────────────────────────────────────────────────┐ │
│  │ ID │ Nombre Completo    │ Fecha Cont. │ Cargo      │ ... │ │
│  ├────┼────────────────────┼─────────────┼────────────┼─────┤ │
│  │ 1  │ Juan Pérez García  │ 15/01/2024  │ Desarrolla...│ │ │
│  │ 2  │ María López Ruiz   │ 20/02/2024  │ Gerente RH │ ... │ │
│  │ 3  │ Carlos Martínez    │ 10/03/2024  │ Analista   │ ... │ │
│  │ 4  │ Ana Rodríguez      │ 05/04/2024  │ Diseñadora │ ... │ │
│  │ 5  │ Luis García Soto   │ 12/05/2024  │ Contador   │ ... │ │
│  └───────────────────────────────────────────────────────────┘ │
│                                                                 │
│  Total de empleados: 5                                         │
└─────────────────────────────────────────────────────────────────┘
```

**Componentes**:

1. **Barra de Título**: Muestra el nombre de la aplicación
2. **Campo de Búsqueda**: Cuadro de texto para ingresar criterios de búsqueda
3. **Botón "Buscar"**: Ejecuta la búsqueda
4. **Botón "Refrescar"**: Recarga todos los empleados
5. **Botón "Nuevo"**: Abre el formulario para crear un empleado
6. **Botón "Editar"**: Abre el formulario para editar el empleado seleccionado
7. **Botón "Eliminar"**: Elimina el empleado seleccionado
8. **Tabla de Empleados (DataGridView)**: Muestra todos los registros

**Columnas de la Tabla**:
- **ID**: Número único del empleado
- **Nombre Completo**: Nombre y apellidos
- **Fecha Contratación**: Fecha de ingreso
- **Cargo**: Puesto del empleado
- **Salario**: Salario en formato monetario
- **Departamento**: Departamento asignado

**Estados Visuales**:
- Fila seleccionada: Resaltada en azul
- Fila sin seleccionar: Fondo blanco alternado con gris claro
- Botones deshabilitados: Gris (cuando no hay selección)

---

## 2. Formulario de Empleado - Modo Crear (FormEmpleado)

### Descripción de la Pantalla

**Título de la Ventana**: "Nuevo Empleado"

**Elementos Visuales**:

```
┌─────────────────────────────────────────────────┐
│ Nuevo Empleado                          [_][□][X]│
├─────────────────────────────────────────────────┤
│                                                 │
│  Nombre Completo: *                            │
│  [_________________________________________]   │
│                                                 │
│  Fecha de Contratación: *                      │
│  [15/01/2024 ▼]  📅                           │
│                                                 │
│  Cargo: *                                      │
│  [_________________________________________]   │
│                                                 │
│  Salario: *                                    │
│  [_________________________________________]   │
│                                                 │
│  Departamento: *                               │
│  [Seleccione un departamento... ▼]            │
│                                                 │
│                                                 │
│           [Guardar]    [Cancelar]              │
│                                                 │
│  * Campos obligatorios                         │
└─────────────────────────────────────────────────┘
```

**Componentes**:

1. **Nombre Completo**: Campo de texto libre
2. **Fecha de Contratación**: Selector de fecha (DateTimePicker) con calendario
3. **Cargo**: Campo de texto libre
4. **Salario**: Campo de texto numérico
5. **Departamento**: Lista desplegable (ComboBox) con opciones predefinidas
6. **Botón "Guardar"**: Valida y guarda el empleado
7. **Botón "Cancelar"**: Cierra el formulario sin guardar

**Opciones del Departamento**:
- Recursos Humanos
- Tecnología
- Ventas
- Marketing
- Finanzas
- Operaciones
- Administración

**Indicadores Visuales**:
- Asterisco (*) rojo: Campo obligatorio
- Borde rojo: Campo con error de validación
- Tooltip: Mensaje de ayuda al pasar el mouse

---

## 3. Formulario de Empleado - Modo Editar

### Descripción de la Pantalla

**Título de la Ventana**: "Editar Empleado"

**Elementos Visuales**:

```
┌─────────────────────────────────────────────────┐
│ Editar Empleado                         [_][□][X]│
├─────────────────────────────────────────────────┤
│                                                 │
│  ID: 1 (No editable)                           │
│                                                 │
│  Nombre Completo: *                            │
│  [Juan Pérez García_____________________]     │
│                                                 │
│  Fecha de Contratación: *                      │
│  [15/01/2024 ▼]  📅                           │
│                                                 │
│  Cargo: *                                      │
│  [Desarrollador Senior__________________]     │
│                                                 │
│  Salario: *                                    │
│  [75000.00______________________________]     │
│                                                 │
│  Departamento: *                               │
│  [Tecnología ▼]                               │
│                                                 │
│                                                 │
│           [Guardar]    [Cancelar]              │
│                                                 │
│  * Campos obligatorios                         │
└─────────────────────────────────────────────────┘
```

**Diferencias con Modo Crear**:
- Título: "Editar Empleado" en lugar de "Nuevo Empleado"
- Campo ID visible (solo lectura, no editable)
- Todos los campos pre-poblados con datos existentes
- Mismo comportamiento de validación

---

## 4. Diálogo de Confirmación de Eliminación

### Descripción de la Pantalla

**Elementos Visuales**:

```
┌─────────────────────────────────────────────┐
│ Confirmar Eliminación              [_][□][X]│
├─────────────────────────────────────────────┤
│                                             │
│     ⚠️                                      │
│                                             │
│  ¿Está seguro de que desea eliminar        │
│  al empleado "Juan Pérez García"?          │
│                                             │
│  Esta acción no se puede deshacer.         │
│                                             │
│                                             │
│           [Sí]        [No]                  │
│                                             │
└─────────────────────────────────────────────┘
```

**Componentes**:
- Icono de advertencia (⚠️)
- Mensaje de confirmación con nombre del empleado
- Advertencia sobre irreversibilidad
- Botón "Sí": Confirma y elimina
- Botón "No": Cancela la operación

---

## 5. Mensaje de Éxito

### Descripción de la Pantalla

**Elementos Visuales**:

```
┌─────────────────────────────────────────┐
│ Operación Exitosa              [_][□][X]│
├─────────────────────────────────────────┤
│                                         │
│     ✓                                   │
│                                         │
│  Empleado creado exitosamente          │
│                                         │
│                                         │
│              [Aceptar]                  │
│                                         │
└─────────────────────────────────────────┘
```

**Variantes de Mensajes**:
- "Empleado creado exitosamente"
- "Empleado actualizado exitosamente"
- "Empleado eliminado exitosamente"

---

## 6. Mensaje de Error de Validación

### Descripción de la Pantalla

**Elementos Visuales**:

```
┌─────────────────────────────────────────────┐
│ Error de Validación                [_][□][X]│
├─────────────────────────────────────────────┤
│                                             │
│     ❌                                      │
│                                             │
│  Por favor corrija los siguientes errores: │
│                                             │
│  • El campo Nombre Completo es obligatorio │
│  • El campo Salario debe ser numérico      │
│  • Debe seleccionar un Departamento        │
│                                             │
│                                             │
│              [Aceptar]                      │
│                                             │
└─────────────────────────────────────────────┘
```

**Tipos de Errores Comunes**:
- Campo obligatorio vacío
- Formato de salario inválido
- Fecha inválida
- Departamento no seleccionado

---

## 7. Mensaje de Error de Conexión

### Descripción de la Pantalla

**Elementos Visuales**:

```
┌─────────────────────────────────────────────┐
│ Error de Conexión                  [_][□][X]│
├─────────────────────────────────────────────┤
│                                             │
│     ⚠️                                      │
│                                             │
│  No se pudo conectar a la base de datos.   │
│                                             │
│  Verifique que:                            │
│  • SQL Server esté en ejecución            │
│  • La configuración en App.config sea      │
│    correcta                                │
│  • Tenga permisos de acceso                │
│                                             │
│                                             │
│              [Aceptar]                      │
│                                             │
└─────────────────────────────────────────────┘
```

---

## 8. Resultado de Búsqueda

### Descripción de la Pantalla - Con Resultados

**Elementos Visuales**:

```
┌─────────────────────────────────────────────────────────────────┐
│ Sistema de Gestión de Empleados                            [_][□][X]│
├─────────────────────────────────────────────────────────────────┤
│                                                                 │
│  Búsqueda: [Juan___________]  [Buscar]  [Refrescar]           │
│                                                                 │
│  [Nuevo]  [Editar]  [Eliminar]                                │
│                                                                 │
│  Resultados de búsqueda para: "Juan"                           │
│                                                                 │
│  ┌───────────────────────────────────────────────────────────┐ │
│  │ ID │ Nombre Completo    │ Fecha Cont. │ Cargo      │ ... │ │
│  ├────┼────────────────────┼─────────────┼────────────┼─────┤ │
│  │ 1  │ Juan Pérez García  │ 15/01/2024  │ Desarrolla...│ │ │
│  │ 6  │ María Juana Torres │ 18/06/2024  │ Asistente  │ ... │ │
│  └───────────────────────────────────────────────────────────┘ │
│                                                                 │
│  Se encontraron 2 empleados                                    │
└─────────────────────────────────────────────────────────────────┘
```

### Descripción de la Pantalla - Sin Resultados

**Elementos Visuales**:

```
┌─────────────────────────────────────────────────────────────────┐
│ Sistema de Gestión de Empleados                            [_][□][X]│
├─────────────────────────────────────────────────────────────────┤
│                                                                 │
│  Búsqueda: [XYZ____________]  [Buscar]  [Refrescar]           │
│                                                                 │
│  [Nuevo]  [Editar]  [Eliminar]                                │
│                                                                 │
│  ┌───────────────────────────────────────────────────────────┐ │
│  │                                                           │ │
│  │                                                           │ │
│  │         No se encontraron empleados                       │ │
│  │         con el criterio "XYZ"                            │ │
│  │                                                           │ │
│  │         Intente con otro criterio de búsqueda            │ │
│  │                                                           │ │
│  └───────────────────────────────────────────────────────────┘ │
│                                                                 │
│  0 empleados encontrados                                       │
└─────────────────────────────────────────────────────────────────┘
```

---

## 9. Selector de Fecha (DateTimePicker)

### Descripción del Componente

**Elementos Visuales**:

```
┌─────────────────────────────────────┐
│  Fecha de Contratación: *           │
│  [15/01/2024 ▼]  📅                │
│                                     │
│  Al hacer clic en 📅 o ▼:          │
│                                     │
│  ┌─────────────────────────────┐   │
│  │   Enero 2024          ◀ ▶  │   │
│  ├─────────────────────────────┤   │
│  │ D  L  M  M  J  V  S        │   │
│  │    1  2  3  4  5  6        │   │
│  │ 7  8  9 10 11 12 13        │   │
│  │14 [15]16 17 18 19 20       │   │
│  │21 22 23 24 25 26 27        │   │
│  │28 29 30 31                 │   │
│  └─────────────────────────────┘   │
│                                     │
│  Día seleccionado: [15] (resaltado)│
└─────────────────────────────────────┘
```

**Funcionalidad**:
- Clic en flechas (◀ ▶) para cambiar de mes
- Clic en un día para seleccionarlo
- El día actual se muestra en negrita
- El día seleccionado se resalta

---

## 10. Lista Desplegable de Departamentos (ComboBox)

### Descripción del Componente

**Elementos Visuales**:

```
┌─────────────────────────────────────┐
│  Departamento: *                    │
│  [Tecnología ▼]                     │
│                                     │
│  Al hacer clic en ▼:                │
│                                     │
│  ┌─────────────────────────────┐   │
│  │ Recursos Humanos           │   │
│  │ Tecnología            ✓    │   │
│  │ Ventas                     │   │
│  │ Marketing                  │   │
│  │ Finanzas                   │   │
│  │ Operaciones                │   │
│  │ Administración             │   │
│  └─────────────────────────────┘   │
│                                     │
│  Opción seleccionada: ✓            │
└─────────────────────────────────────┘
```

**Funcionalidad**:
- Clic en ▼ para abrir la lista
- Clic en una opción para seleccionarla
- La opción seleccionada muestra ✓
- Se puede escribir para buscar (autocompletado)

---

## Flujo Visual de Operaciones

### Crear Empleado

```
[Ventana Principal]
       ↓
   Clic "Nuevo"
       ↓
[Formulario Vacío]
       ↓
  Completar Campos
       ↓
   Clic "Guardar"
       ↓
   ¿Válido?
    ↙     ↘
  Sí       No
   ↓        ↓
[Mensaje  [Mensaje
 Éxito]    Error]
   ↓        ↓
[Ventana  [Formulario
Principal  con Errores]
Actualizada]
```

### Editar Empleado

```
[Ventana Principal]
       ↓
Seleccionar Empleado
       ↓
   Clic "Editar"
       ↓
[Formulario con Datos]
       ↓
  Modificar Campos
       ↓
   Clic "Guardar"
       ↓
   ¿Válido?
    ↙     ↘
  Sí       No
   ↓        ↓
[Mensaje  [Mensaje
 Éxito]    Error]
   ↓        ↓
[Ventana  [Formulario
Principal  con Errores]
Actualizada]
```

### Eliminar Empleado

```
[Ventana Principal]
       ↓
Seleccionar Empleado
       ↓
   Clic "Eliminar"
       ↓
[Diálogo Confirmación]
       ↓
   ¿Confirma?
    ↙     ↘
  Sí       No
   ↓        ↓
[Mensaje  [Ventana
 Éxito]   Principal
   ↓      Sin Cambios]
[Ventana
Principal
Actualizada]
```

### Buscar Empleado

```
[Ventana Principal]
       ↓
Ingresar Criterio
       ↓
   Clic "Buscar"
       ↓
  ¿Hay Resultados?
    ↙     ↘
  Sí       No
   ↓        ↓
[Tabla    [Mensaje
 Filtrada] "No encontrado"]
   ↓        ↓
Clic      Clic
"Refrescar" "Refrescar"
   ↓        ↓
[Tabla Completa]
```

---

## Códigos de Color

### Estados de la Interfaz

- **Azul**: Elemento seleccionado o activo
- **Verde**: Operación exitosa
- **Rojo**: Error o advertencia
- **Gris**: Elemento deshabilitado
- **Blanco/Gris claro**: Filas alternadas en tabla

### Iconos

- ✓ : Éxito / Seleccionado
- ❌ : Error
- ⚠️ : Advertencia
- 📅 : Calendario
- 🔍 : Búsqueda
- ➕ : Agregar/Nuevo
- ✏️ : Editar
- 🗑️ : Eliminar

---

## Notas para Capturas de Pantalla Reales

Si desea crear capturas de pantalla reales de la aplicación:

1. Use la herramienta "Recortes" de Windows (Win + Shift + S)
2. Capture cada pantalla mencionada en esta guía
3. Guarde las imágenes con nombres descriptivos:
   - `01_ventana_principal.png`
   - `02_formulario_nuevo.png`
   - `03_formulario_editar.png`
   - `04_dialogo_eliminar.png`
   - `05_mensaje_exito.png`
   - `06_mensaje_error.png`
   - `07_busqueda_resultados.png`
   - `08_busqueda_sin_resultados.png`
4. Agregue las imágenes a la carpeta `Docs/Screenshots/`
5. Actualice este documento con referencias a las imágenes reales

---

**Versión**: 1.0.0  
**Fecha**: Noviembre 2024

