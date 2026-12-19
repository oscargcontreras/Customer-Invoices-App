# Arquitectura y decisiones

Este documento explica cómo está organizada la aplicación y por qué tomé cada decisión. Los pasos para ejecutarla están en el [README](../README.md).

## Visión general

- **Frontend:** Angular 22 con ng-zorro y Tailwind CSS.
- **Backend:** API REST en .NET 10.
- **Base de datos:** MongoDB.
- **Correo:** Mailpit, que recibe los correos de recordatorio en desarrollo.

## Backend: arquitectura limpia

La prueba técnica pedía código limpio, así que organicé el backend con arquitectura limpia, en sus cuatro capas clásicas: Api, Application, Domain e Infrastructure. Cada capa depende solo de las capas que le corresponden, y el dominio no depende de ninguna.

Las dependencias entre capas son:

- **Api** depende de Application e Infrastructure.
- **Infrastructure** depende de Application y Domain.
- **Application** depende de Domain.
- **Domain** no depende de ninguna.

| Capa | Responsabilidad | Contenido |
|---|---|---|
| **Domain** | Reglas del negocio, sin dependencias externas | Entidades `Customer` e `Invoice`, interfaces de repositorios, filtros y constantes de estados |
| **Application** | Casos de uso | Servicios de clientes y facturas, tarea en segundo plano y la abstracción del envío de correos |
| **Infrastructure** | Implementación técnica | Repositorios con MongoDB, envío de correos con MailKit y seeder |
| **Api** | Entrada HTTP | Controladores, modelos de petición con validaciones, configuración de Quartz y CORS |

### Entidades que controlan su propio estado

Solo las entidades del dominio pueden modificar su estado. Sus propiedades tienen `private set` y los cambios se hacen a través de métodos de la propia entidad:

- `Customer.Crear` y `Customer.Update`.
- `Invoice.Create`, `Invoice.Update` y `Invoice.UpdateStatus`.

Así, ninguna otra capa puede dejar una entidad en un estado inválido, y fechas como `UpdatedAt` se actualizan siempre en el mismo lugar.

### Inversión de dependencias

Application define lo que necesita mediante interfaces (`ICustomersRepository`, `IInvoicesRepository`, `IEmailService`), e Infrastructure las implementa. Por eso los servicios no dependen de MongoDB ni de MailKit, y en las pruebas se pueden reemplazar por simulaciones.

## Frontend: vistas, servicios, APIs y adaptadores

Es una estructura que he aplicado en varios proyectos de mi carrera: funciona y evoluciona bien. Las pantallas no llaman directamente a la API. Cada petición pasa por un proceso de validación y adaptación del modelo, lo que mantiene el código más limpio.

| Carpeta | Responsabilidad |
|---|---|
| `views` | Pantallas y formularios: listados de clientes y facturas, y formularios de creación y edición |
| `services` | Punto de entrada de las vistas; usan las APIs y aplican los adaptadores |
| `apis` | Peticiones HTTP al backend, sin lógica de pantalla |
| `adapters` | Contratos de la API y funciones que los convierten en modelos del frontend |
| `models` | Tipos que usan las vistas |

Los formularios usan formularios reactivos de Angular, con validaciones equivalentes a las del backend.

Para la interfaz usé la librería de componentes ng-zorro, porque es la que sé usar y conozco por haber trabajado con ella en varios proyectos.

## Decisiones técnicas

| Decisión | Motivo |
|---|---|
| **MongoDB** | Lo indicaban las instrucciones de la prueba. |
| **Quartz para el procesamiento** | Por experiencia, los procesos que pueden tardar deben ejecutarse en segundo plano para no bloquear al usuario. Elegí Quartz porque es una librería que conozco y he usado en proyectos con clientes. |
| **Mailpit** | Confío en él por su facilidad de instalación y uso; lo usamos en ambientes de pruebas de aplicaciones. Los correos no salen a internet y se pueden revisar en su bandeja web. |
| **ng-zorro** | Es la librería de componentes que sé usar y conozco por haber trabajado con ella en varios proyectos. |
| **Seeder** | Permite contar con registros de prueba desde la primera ejecución. Se activa con `SeedDatabase` y no duplica los clientes que ya existen. |
| **Sin autenticación** | Para la prueba quedaba fuera del alcance. Se podría implementar, pero decidí no hacerlo. |

### Procesamiento de facturas

El flujo responde a mi entendimiento de lo que debía hacer el software:

1. El usuario pulsa procesar sobre un cliente y el frontend llama a `POST /api/invoices/customers/{customerId}/process`.
2. El backend valida que el cliente exista y tenga correo, programa la tarea en Quartz y responde `202 Accepted` de inmediato.
3. En segundo plano, la tarea busca las facturas del cliente en primer o segundo recordatorio.
4. Por cada factura envía un correo y luego avanza su estado:
   - `primerrecordatorio`: envía el primer recordatorio y pasa a `segundorecordatorio`.
   - `segundorecordatorio`: envía el segundo recordatorio y pasa a `desactivado`.

El estado solo cambia después de enviar el correo. Si un envío falla, la factura conserva su estado y se puede volver a procesar. Mientras la tarea de un cliente está en curso, una nueva solicitud para ese cliente responde `409 Conflict`, para evitar correos duplicados.

## Reglas de validación

- **Email único:** al crear o actualizar un cliente, el servicio verifica que ningún otro cliente use ese email, sin distinguir mayúsculas de minúsculas. Si ya existe, la API responde `409 Conflict`.
- **Facturas:** al crear una factura, el servicio verifica que el estado sea uno de los tres permitidos (`400 Bad Request` si no) y que el cliente exista (`404 Not Found` si no).

## Pruebas

El backend tiene pruebas unitarias con xUnit sobre los servicios de clientes y facturas. Las dependencias (repositorios, correo y Quartz) se reemplazan con NSubstitute, así que las pruebas no necesitan MongoDB ni Mailpit.

## Limitaciones conocidas

- La aplicación no tiene autenticación.
- Las tareas de Quartz se guardan en memoria: si la API se detiene durante un procesamiento, hay que volver a solicitarlo.
