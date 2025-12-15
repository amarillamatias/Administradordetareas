# Administrador de Tareas - API REST (.NET 8)

API RESTful para la gestión de tareas, cumpliendo con la rúbrica de evaluación.

## Características
- CRUD de tareas (crear, leer, actualizar, eliminar)
- Filtrado por prioridad y estado
- Búsqueda por texto
- Ordenamiento por fecha
- Persistencia simulada en archivo JSON local
- Código modular y buenas prácticas
- Validaciones de datos en el modelo

## Ejecución

1. **Requisitos:**
   - .NET 8 SDK

2. **Restaurar dependencias y compilar:**
   ```bash
   dotnet build
   ```

3. **Ejecutar la API:**
   ```bash
   dotnet run --project "Administrador de/Administrador de.csproj"
   ```

4. **Probar la API:**
   - Accede a Swagger UI en: `https://localhost:5001/swagger` (o el puerto indicado en consola)
   - Usa herramientas como Postman o cURL para consumir los endpoints `/api/tasks`

## Estructura principal
- `Models/TaskItem.cs`: Modelo de tarea
- `Services/TaskService.cs`: Lógica de negocio y persistencia
- `Controllers/TasksController.cs`: Endpoints REST
- `tasks.json`: Archivo de datos simulado

## Ejemplos de uso de la API

### Crear una tarea
**POST /api/tasks**
```json
{
  "titulo": "Nueva tarea",
  "descripcion": "Descripción opcional",
  "prioridad": 2, // 0=Baja, 1=Media, 2=Alta
  "estado": 0,    // 0=Pendiente, 1=EnProgreso, 2=Completada
  "fechaCreacion": "2024-06-01T12:00:00Z",
  "fechaLimite": "2024-06-10T12:00:00Z"
}
```
**Response 201 Created:**
```json
{
  "id": "...",
  "titulo": "Nueva tarea",
  "descripcion": "Descripción opcional",
  "prioridad": 2,
  "estado": 0,
  "fechaCreacion": "2024-06-01T12:00:00Z",
  "fechaLimite": "2024-06-10T12:00:00Z"
}
```

### Obtener todas las tareas (con filtros y ordenamiento)
**GET /api/tasks?prioridad=2&estado=0&search=importante&orderBy=fecha_desc**
**Response 200 OK:**
```json
[
  {
    "id": "...",
    "titulo": "Tarea importante",
    "descripcion": "...",
    "prioridad": 2,
    "estado": 0,
    "fechaCreacion": "2024-06-01T12:00:00Z",
    "fechaLimite": "2024-06-10T12:00:00Z"
  }
]
```

### Obtener una tarea por ID
**GET /api/tasks/{id}**
**Response 200 OK:**
```json
{
  "id": "...",
  "titulo": "Tarea ejemplo",
  "descripcion": "...",
  "prioridad": 1,
  "estado": 0,
  "fechaCreacion": "2024-06-01T12:00:00Z",
  "fechaLimite": "2024-06-10T12:00:00Z"
}
```
**Response 404 Not Found:**
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.4",
  "title": "Not Found",
  "status": 404,
  "traceId": "..."
}
```

### Actualizar una tarea
**PUT /api/tasks/{id}**
```json
{
  "titulo": "Tarea actualizada",
  "descripcion": "Nueva descripción",
  "prioridad": 1,
  "estado": 1,
  "fechaCreacion": "2024-06-01T12:00:00Z",
  "fechaLimite": "2024-06-15T12:00:00Z"
}
```
**Response 200 OK:**
```json
{
  "id": "...",
  "titulo": "Tarea actualizada",
  "descripcion": "Nueva descripción",
  "prioridad": 1,
  "estado": 1,
  "fechaCreacion": "2024-06-01T12:00:00Z",
  "fechaLimite": "2024-06-15T12:00:00Z"
}
```
**Response 400 Bad Request (validación):**
```json
{
  "errors": {
    "Titulo": ["The Titulo field is required."]
  },
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "traceId": "..."
}
```

### Eliminar una tarea
**DELETE /api/tasks/{id}**
**Response 204 No Content**

**Response 404 Not Found**

---

## Propuesta de Diseño Visual para la Interfaz Web

La futura interfaz web del Administrador de Tareas estará orientada a la claridad, profesionalismo y facilidad de uso, siguiendo estos lineamientos:

### 1. Framework y Responsividad
- Se utilizará **Bootstrap** para asegurar una UI responsiva y moderna, adaptable a dispositivos móviles y escritorio.
- El layout principal será fluido, con navegación superior o lateral según el espacio disponible.

### 2. Presentación de Tareas
- Las tareas se mostrarán en **tarjetas (cards)**, agrupadas o listadas según filtros.
- Cada tarjeta incluirá:
  - **Título** destacado y breve descripción.
  - **Badges** de prioridad (`Baja`, `Media`, `Alta`) y estado (`Pendiente`, `En Progreso`, `Completada`), con colores diferenciados y sobrios (ejemplo: gris, azul, verde, rojo).
  - Fechas relevantes (creación, límite) con iconos sutiles.
  - Botones de acción (editar, eliminar, marcar como completada) alineados y discretos.

### 3. Colores y Jerarquía Visual
- Paleta de colores sobria: fondo claro, tarjetas blancas, acentos en azul/gris, badges de colores suaves pero distinguibles.
- Tipografía clara y jerarquía visual marcada: títulos grandes, descripciones y metadatos en menor tamaño.
- Separación visual entre secciones mediante espaciados y bordes suaves.

### 4. Filtros y Búsqueda
- Barra superior o lateral con filtros por prioridad, estado y búsqueda por texto.
- Controles de ordenamiento (por fecha, prioridad, estado) accesibles y claros.

### 5. Formularios
- Formularios de alta y edición en modales o paneles laterales, con validaciones visuales inmediatas.
- Uso de componentes Bootstrap para inputs, selects y datepickers.

### 6. Accesibilidad y Experiencia de Usuario
- Contraste suficiente para accesibilidad.
- Feedback visual inmediato en acciones (toasts, alertas, loaders).
- Navegación intuitiva y mínima cantidad de clics para las acciones principales.

---

**Este diseño permitirá una experiencia de usuario profesional, clara y eficiente, maximizando la usabilidad y el atractivo visual de la aplicación.**

**Listo para ser consumido por una interfaz web en el futuro.**
