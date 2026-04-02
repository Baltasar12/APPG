# API Contract: APPG

## 1. Modelado de Dominio (Domain Model)

### Entidades Principales
- **User**: Entidad central para autenticación y cuenta corporativa. Contiene información compartida básica y credenciales. Roles: `CLIENT`, `PROFESSIONAL`, `ADMIN`.
- **ProfessionalProfile**: Detalles específicos vinculados a un usuario profesional (biografía, tarifa, ubicación, métricas de calidad).
- **ServiceCategory**: Categorías de oficios/servicios disponibles (Ej: Plomería, Electricidad, Jardinería, Clases).
- **Booking (Reserva/Solicitud)**: Representa el vínculo transaccional. Es la solicitud de un `CLIENT` a un `PROFESSIONAL` para un trabajo.
- **Review**: Valoración (1 a 5 estrellas) y comentario dejado por un cliente hacia un profesional tras finalizar un `Booking`.

### Relaciones
- Un `User` tiene un `ProfessionalProfile` (Relación 1 a 1, opcional dependiendo del Rol).
- Un `ProfessionalProfile` pertenece a múltiples `ServiceCategory` (Relación N a N).
- Un `Booking` conecta a un `User` (Cliente) con un `User` (Profesional).
- Un `Review` pertenece exclusivamente a un `Booking` completado y afecta el rating del `ProfessionalProfile`.

---

## 2. Autenticación, Autorización y Roles

- **Mecanismo**: Todos los endpoints privados están protegidos con **JSON Web Token (JWT)**.
- **Transporte**: El cliente debe enviar el token en el Header de sus peticiones usando el esquema Bearer:
  `Authorization: Bearer <JWT_TOKEN>`
- **Roles y Permisos**:
  - `CLIENT`: Rol por defecto de quienes buscan servicios. Pueden navegar profesionales, crear reservas y publicar reviews.
  - `PROFESSIONAL`: Profesionales que ofrecen servicios. Pueden actualizar su perfil, listar sus solicitudes entrantes y cambiar el estado de las mismas (Aceptar, Rechazar).
  - `ADMIN`: Administra catálogos, bloquea usuarios, monitorea transacciones.

---

## 3. Estándar de Formato de Respuestas y Errores

Para garantizar la consistencia, TODAS las respuestas de la API siguen una estructura unificada.

### Formato de Éxito (Success)
Todas las respuestas exitosas devuelven los datos dentro de un nodo `data`. Opcionalmente incluyen un nodo `meta` para paginación y metadatos adicionales, muy útil para los métodos GET en colecciones.

```json
{
  "data": { ... },
  "meta": { ...opcional }
}
```

### Formato de Error
Todas las respuestas con error (4xx, 5xx) adoptan el siguiente formato predictivo y estándar:

```json
{
  "error": "TipoDeErrorGral",
  "message": "Descripción legible y específica del error",
  "statusCode": 400
}
```

### Códigos HTTP y Comportamiento ante Inexistencia
- `200 OK`: Petición GET, PUT, PATCH exitosa.
- `201 Created`: Recurso creado exitosamente luego de un POST.
- `400 Bad Request`: Error en validaciones de datos enviados, o negocio.
- `401 Unauthorized`: Token faltante, expirado o firma inválida.
- `403 Forbidden`: Token válido pero carece de permisos para acceder a ese recurso. **Regla estricta:** Si el recurso solicitado *existe* pero no le pertenece al usuario o excede su nivel de permisos, se retorna 403.
- `404 Not Found`: Entidad no existente. **Regla estricta:** Si el recurso solicitado *no existe* en la base de datos, se retorna 404 de inmediato, antes de evaluar cualquier regla de pertenencia o permiso.
- `500 Internal Server Error`: Comportamiento imprevisto del servidor.

---

## 4. Endpoints y Estructuras (Request / Response) 

*Prefijo base: `/api/v1`*

### 4.1 Autenticación

#### POST `/auth/register`
- **Permiso**: Público
- **Request Body**:
  ```json
  {
    "email": "user@gmail.com",
    "password": "Password123!",
    "firstName": "Ana",
    "lastName": "García",
    "role": "CLIENT"
  }
  ```
- **Response (201 Created)**:
  ```json
  {
    "data": {
      "user": {
        "id": "uuid-1234",
        "email": "user@gmail.com",
        "role": "CLIENT",
        "createdAt": "2024-05-15T09:00:00Z",
        "updatedAt": "2024-05-15T09:00:00Z"
      },
      "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6..."
    }
  }
  ```

#### POST `/auth/login`
- **Permiso**: Público
- **Request Body**:
  ```json
  {
    "email": "user@gmail.com",
    "password": "Password123!"
  }
  ```
- **Response (200 OK)**:
  ```json
  {
    "data": {
      "user": {
        "id": "uuid-1234",
        "email": "user@gmail.com",
        "role": "CLIENT",
        "createdAt": "2024-05-15T09:00:00Z",
        "updatedAt": "2024-05-15T09:00:00Z"
      },
      "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6..."
    }
  }
  ```

### 4.2 Usuarios (Users)

#### GET `/users/me`
Obtiene la información detallada del usuario actualmente logueado.
- **Permiso**: Autenticado (`CLIENT`, `PROFESSIONAL`, `ADMIN`)
- **Response (200 OK)**:
  ```json
  {
    "data": {
      "id": "uuid-1234",
      "email": "user@gmail.com",
      "firstName": "Ana",
      "lastName": "García",
      "role": "CLIENT",
      "createdAt": "2024-05-15T09:00:00Z",
      "updatedAt": "2024-05-15T09:00:00Z"
    }
  }
  ```

### 4.3 Profesionales (Professionals)

#### GET `/professionals`
- **Permiso**: Público (con datos limitados) o Autenticado.
- **Querystrings**: `?category_id=uuid&search=electricista&page=1&limit=10`
- **Response (200 OK)**:
  ```json
  {
    "data": [
      {
        "id": "uuid-0001",
        "userId": "uuid-1111",
        "fullName": "Carlos Gómez",
        "description": "Electricista matriculado",
        "rating": 4.8,
        "hourlyPrice": 45.00,
        "createdAt": "2024-05-01T10:00:00Z",
        "updatedAt": "2024-05-10T12:00:00Z"
      }
    ],
    "meta": { "total": 12, "page": 1, "limit": 10 }
  }
  ```

#### GET `/professionals/{id}`
- **Permiso**: Público o Autenticado.
- **Response (200 OK)**:
  ```json
  {
    "data": {
      "id": "uuid-0001",
      "userId": "uuid-1111",
      "fullName": "Carlos Gómez",
      "description": "Electricista matriculado",
      "rating": 4.8,
      "hourlyPrice": 45.00,
      "categories": [
        { "id": "uuid-cat-1", "name": "Electricidad" }
      ],
      "recentReviews": [
        { "id": "uuid-rev-1", "rating": 5, "comment": "Excelente." }
      ],
      "createdAt": "2024-05-01T10:00:00Z",
      "updatedAt": "2024-05-10T12:00:00Z"
    }
  }
  ```

### 4.4 Reservas (Bookings)

#### Máquina de Estados de Reserva (Booking Status Transitions)

El ciclo de vida de una reserva fluye a través de los siguientes estados de manera estricta. Sólo los roles indicados pueden ejecutar estas transiciones explícitas mediante el endpoint `PATCH /bookings/{id}/status`:

- **PENDING** → **ACCEPTED** (Ejecuta: `PROFESSIONAL`)
- **PENDING** → **REJECTED** (Ejecuta: `PROFESSIONAL`)
- **PENDING** → **CANCELLED** (Ejecuta: `CLIENT` o `PROFESSIONAL`)
- **ACCEPTED** → **COMPLETED** (Ejecuta: `PROFESSIONAL` o `CLIENT`)
- **ACCEPTED** → **CANCELLED** (Ejecuta: `CLIENT` o `PROFESSIONAL`)
- **REJECTED** → *(Estado terminal, sin transiciones)*
- **COMPLETED** → *(Estado terminal, sin transiciones)*
- **CANCELLED** → *(Estado terminal, sin transiciones)*

#### GET `/bookings`
Lista las reservas del usuario. Se filtran automáticamente según su rol: a un CLIENT le lista las reservas que solicitó, y a un PROFESSIONAL las reservas que le asignaron o solicitaron.
- **Permiso**: Autenticado (`CLIENT`, `PROFESSIONAL`)
- **Querystrings**: `?status=PENDING&page=1&limit=10`
- **Response (200 OK)**:
  ```json
  {
    "data": [
      {
        "id": "uuid-booking-1",
        "professionalId": "uuid-0001",
        "clientId": "uuid-1234",
        "status": "PENDING",
        "scheduledDate": "2024-05-20T14:00:00Z",
        "createdAt": "2024-05-15T09:00:00Z",
        "updatedAt": "2024-05-15T09:00:00Z"
      }
    ],
    "meta": {
      "total": 5,
      "page": 1,
      "limit": 10
    }
  }
  ```

#### GET `/bookings/{id}`
Obtiene el detalle completo de una reserva en específico.
- **Permiso**: Autenticado (`CLIENT`, `PROFESSIONAL`) - Solo si el usuario es partícipe de dicha reserva (de lo contrario 403 Forbidden).
- **Response (200 OK)**:
  ```json
  {
    "data": {
      "id": "uuid-booking-1",
      "professionalId": "uuid-0001",
      "clientId": "uuid-1234",
      "description": "Cambio de tablero eléctrico principal",
      "status": "PENDING",
      "scheduledDate": "2024-05-20T14:00:00Z",
      "createdAt": "2024-05-15T09:00:00Z",
      "updatedAt": "2024-05-15T09:00:00Z"
    }
  }
  ```

#### POST `/bookings`
- **Permiso**: `CLIENT`
- **Request Body**:
  ```json
  {
    "professionalId": "uuid-0001",
    "description": "Cambio de tablero eléctrico principal",
    "scheduledDate": "2024-05-20T14:00:00Z"
  }
  ```
- **Response (201 Created)**:
  ```json
  {
    "data": {
      "id": "uuid-booking-1",
      "professionalId": "uuid-0001",
      "clientId": "uuid-1234",
      "description": "Cambio de tablero eléctrico principal",
      "status": "PENDING",
      "scheduledDate": "2024-05-20T14:00:00Z",
      "createdAt": "2024-05-15T09:00:00Z",
      "updatedAt": "2024-05-15T09:00:00Z"
    }
  }
  ```

#### PATCH `/bookings/{id}/status`
- **Permiso**: Según matriz de Máquina de Estados (Pendiente -> Aceptado/Rechazado) | (-> Cancelado/Completado). 403 si el rol intenta transición no permitida.
- **Request Body**:
  ```json
  { "status": "ACCEPTED" }
  ```
- **Response (200 OK)**:
  ```json
  {
    "data": {
      "id": "uuid-booking-1",
      "professionalId": "uuid-0001",
      "clientId": "uuid-1234",
      "description": "Cambio de tablero eléctrico principal",
      "status": "ACCEPTED",
      "scheduledDate": "2024-05-20T14:00:00Z",
      "createdAt": "2024-05-15T09:00:00Z",
      "updatedAt": "2024-05-16T10:00:00Z"
    }
  }
  ```

### 4.5 Reseñas (Reviews)

#### GET `/reviews`
Lista las reseñas y valoraciones del sistema. Generalmente se buscarán filtradas por profesional.
- **Permiso**: Público (con limite de datos) o Autenticado.
- **Querystrings**: `?professionalId=uuid-0001&page=1&limit=10`
- **Response (200 OK)**:
  ```json
  {
    "data": [
      {
        "id": "uuid-rev-1",
        "bookingId": "uuid-booking-previo",
        "clientId": "uuid-1234",
        "professionalId": "uuid-0001",
        "rating": 5,
        "comment": "Trabajo muy prolijo. Recomendable.",
        "createdAt": "2024-05-18T12:00:00Z",
        "updatedAt": "2024-05-18T12:00:00Z"
      }
    ],
    "meta": {
      "total": 24,
      "page": 1,
      "limit": 10
    }
  }
  ```

#### POST `/reviews`
Crea una reseña sobre un trabajo provisto. La reserva asociada debe estar previamente completada.
- **Permiso**: `CLIENT`
- **Request Body**:
  ```json
  {
    "bookingId": "uuid-booking-previo",
    "rating": 5,
    "comment": "Trabajo muy prolijo. Recomendable."
  }
  ```
- **Response (201 Created)**:
  ```json
  {
    "data": {
      "id": "uuid-rev-1",
      "bookingId": "uuid-booking-previo",
      "clientId": "uuid-1234",
      "professionalId": "uuid-0001",
      "rating": 5,
      "comment": "Trabajo muy prolijo. Recomendable.",
      "createdAt": "2024-05-18T12:01:00Z",
      "updatedAt": "2024-05-18T12:01:00Z"
    }
  }
  ```

---

## 5. Reglas de Validación de Datos

- **Email**: Formato regex RFC estándar (`email@dominio.com`).
- **Contraseña (Password)**: Mínimo 8 caracteres, conteniendo al menos un número y una letra mayúscula.
- **Roles**: Obligatorio que sea uno de los valores definidos (`CLIENT`, `PROFESSIONAL`).
- **Fechas**: Toda fecha transmitida debe estar en formato ISO-8601 (`YYYY-MM-DDTHH:mm:ssZ`). Todos los modelos devuelven por defecto `createdAt` y `updatedAt`.
- **Paginación**: Default `page=1`, max `limit=50`.
- **Reglas de Negocio en Bookings**:
  - Validar que el ID del profesional corresponda efectivamente a un usuario que sea proveedor y posea perfil activo.
  - La fecha `scheduledDate` debe ser en el futuro respecto a la fecha de creación del sistema.
  - El acceso al detalle de la reserva (`GET /bookings/{id}`) sólo está permitido si el usuario que lo pide constituye el `CLIENT` o el `PROFESSIONAL` que conforman la reserva. En caso de no serlo, devolver explícitamente `403 Forbidden`.
  - Las transiciones de estados mediante llamado a `PATCH` sólo pueden ser ejecutadas respetando la máquina de estados definida en la sección 4.4. De lo contrario, retornar validación de Bad Request (400) o Forbidden (403).
- **Reglas de Negocio en Reviews**:
  - Sólo el cliente de una reserva puede crear un review para ella.
  - Sólo se puede calificar si el booking alcanzó el estado de finalizado de forma exitosa (`COMPLETED`).
  - No se permite más de 1 review por reserva.
  - El campo `rating` debe poseer un valor entero entre 1 y 5.

---

## 6. Guía y Alineación para Frontend

- **Apertura de Respuestas (Wrapper)**: Recordar que en TODA respuesta exitosa (200, 201), el payload útil viene encapsulado dentro de la clave `data`. Ejemplo para listar reservas: `const reservas = response.data.data;`. Se recomienda usar un interceptor para desempaquetar automáticamente esta propiedad.
- **Interceptores de Petición**: El frontend (React, Vue, React Native, etc) debe usar un interceptor (Ej: Axios) para inyectar automáticamente el JWT en todas las requests subsecuentes protegidas. 
- **Manejo Centralizado de Sesión Expulsada**: Configurar captura global de error `401 Unauthorized`. Si el backend responde un 401, el cliente de la API del Frontend debe borrar el token guardado localmente (e.g. `localStorage`) y forzar redirección al Login.
- **Hardcoding de Estados**: El frontend debe usar tipados absolutos de Typescript o enums para los estados de bookings: `export enum BookingStatus { PENDING = 'PENDING', ACCEPTED = 'ACCEPTED', REJECTED = 'REJECTED', CANCELLED = 'CANCELLED', COMPLETED = 'COMPLETED' }`.

---

## BONUS: Especificación OpenAPI (Swagger)

Fragmento extendido de la especificación para evidenciar el wrapper de payload y los nuevos endpoints:

```yaml
openapi: 3.0.3
info:
  title: APPG API
  version: 1.1.0
  description: Contrato de API para la plataforma APPG.
servers:
  - url: http://api.appg.com/api/v1
components:
  securitySchemes:
    bearerAuth:
      type: http
      scheme: bearer
      bearerFormat: JWT
  schemas:
    Error:
      type: object
      properties:
        error:
          type: string
        message:
          type: string
        statusCode:
          type: integer
    User:
      type: object
      properties:
        id:
          type: string
        email:
          type: string
        firstName:
          type: string
        lastName:
          type: string
        role:
          type: string
        createdAt:
          type: string
          format: date-time
        updatedAt:
          type: string
          format: date-time
security:
  - bearerAuth: []
paths:
  /auth/login:
    post:
      summary: Retorna el JWT para acceso
      security: []
      requestBody:
        required: true
        content:
          application/json:
            schema:
              type: object
              required: [email, password]
              properties:
                email:
                  type: string
                  format: email
                password:
                  type: string
      responses:
        "200":
          description: Login exitoso.
          content:
            application/json:
              schema:
                type: object
                properties:
                  data:
                    type: object
                    properties:
                      user:
                        $ref: '#/components/schemas/User'
                      token:
                        type: string
        "400":
          description: Credenciales erróneas.
          content:
            application/json:
              schema:
                $ref: '#/components/schemas/Error'
  /users/me:
    get:
      summary: Obtiene la información del usuario autenticado
      responses:
        "200":
          description: Perfil del usuario autenticado
          content:
            application/json:
              schema:
                type: object
                properties:
                  data:
                    $ref: '#/components/schemas/User'
        "401":
          description: No autenticado
          content:
            application/json:
              schema:
                $ref: '#/components/schemas/Error'
```
