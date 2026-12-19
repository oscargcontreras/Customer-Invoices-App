# Customer Invoices

Aplicación para consultar clientes y sus facturas, y enviar recordatorios de pago por correo. Al procesar un cliente, sus facturas pendientes se recorren en segundo plano: se envía un correo por cada una y la factura avanza al siguiente estado.

La arquitectura y las decisiones técnicas están explicadas en [docs/ARQUITECTURA.md](docs/ARQUITECTURA.md).

| Parte | Tecnología |
|---|---|
| Backend | .NET 10, Quartz, MailKit |
| Frontend | Angular 22, ng-zorro, Tailwind CSS |
| Base de datos | MongoDB 8 |
| Correo (desarrollo) | Mailpit |

## Requisitos

- [Docker](https://www.docker.com/) con Docker Compose
- [SDK de .NET 10](https://dotnet.microsoft.com/download) o superior, con el runtime de ASP.NET Core 10
- [Node.js](https://nodejs.org/) 22.22.3 o superior de la versión 22, 24.15 o superior de la versión 24, o 26 en adelante

## Inicio rápido

Los comandos son para PowerShell y parten de la raíz del repositorio.

### 1. Servicios de Docker

```powershell
docker compose up -d
docker compose ps
```

Espera a que ambos servicios aparezcan como `healthy`.

### 2. Backend

```powershell
cd customer-invoices-backend
dotnet run --project src/CustomerInvoices-Backend.Api
```

La primera vez la base de datos está vacía. Para crear datos de prueba, activa el seeder antes de iniciar:

```powershell
$env:SeedDatabase = "true"
dotnet run --project src/CustomerInvoices-Backend.Api
```

También puedes activarlo en `src/CustomerInvoices-Backend.Api/appsettings.json`, cambiando el valor a `true`:

```json
"SeedDatabase": true
```

Con esta opción, el seeder se ejecuta en cada inicio hasta que vuelvas a ponerlo en `false`.

Crea 3 clientes con 9 facturas cada uno. Si ya existen, no los duplica.

### 3. Frontend

En otra terminal:

```powershell
cd customer-invoices-frontend
npm install
npm start
```

Abre <http://localhost:4200>.

## Puertos

| Servicio | Puerto | Dirección |
|---|---|---|
| Frontend | 4200 | <http://localhost:4200> |
| Backend (HTTP) | 5186 | <http://localhost:5186/api> |
| Backend (HTTPS, solo con `--launch-profile https`) | 7088 | <https://localhost:7088/api> |
| MongoDB | 27017 | `mongodb://localhost:27017` |
| Mailpit, SMTP | 1025 | `localhost:1025` |
| Mailpit, bandeja de correos | 8025 | <http://localhost:8025> |

Los correos que envía la aplicación no salen a internet: se ven en la bandeja de Mailpit.

## Endpoints

URL base: `http://localhost:5186/api`

| Método | Ruta | Descripción | Respuestas |
|---|---|---|---|
| GET | `/customers` | Lista los clientes | 200 |
| GET | `/customers/{id}` | Consulta un cliente | 200, 404 |
| POST | `/customers` | Crea un cliente | 201, 400, 409 |
| PUT | `/customers/{id}` | Actualiza el nombre y el email de un cliente | 200, 400, 404, 409 |
| GET | `/invoices` | Lista las facturas, con filtros opcionales | 200, 400 |
| GET | `/invoices/{id}` | Consulta una factura | 200, 404 |
| POST | `/invoices` | Crea una factura | 201, 400, 404 |
| POST | `/invoices/customers/{customerId}/process` | Inicia el procesamiento de las facturas de un cliente | 202, 404, 409 |

En desarrollo, la especificación OpenAPI está en <http://localhost:5186/openapi/v1.json>.

### Filtrar facturas

`customerId` y `statuses` son opcionales. Para filtrar por varios estados, repite `statuses`:

```
GET /api/invoices?customerId={customerId}&statuses=primerrecordatorio&statuses=segundorecordatorio
```

### Crear un cliente

```json
{
  "name": "Ana Torres",
  "email": "ana.torres@example.com"
}
```

### Crear y actualizar clientes

El email debe ser único, sin distinguir mayúsculas de minúsculas. Si ya lo usa otro cliente, la API responde `409`.

### Crear una factura

El cliente debe existir; si no, la API responde `404`. El estado debe ser `primerrecordatorio`, `segundorecordatorio` o `desactivado`; si no, responde `400`.

```json
{
  "customerId": "00000000-0000-0000-0000-000000000000",
  "totalAmount": 50000,
  "status": "primerrecordatorio"
}
```

### Procesar las facturas de un cliente

Responde `202` de inmediato y el trabajo continúa en segundo plano. Responde `409` si el cliente no tiene correo o si sus facturas ya se están procesando.

| Estado actual | Correo que se envía | Estado siguiente |
|---|---|---|
| `primerrecordatorio` | Primer recordatorio | `segundorecordatorio` |
| `segundorecordatorio` | Segundo recordatorio | `desactivado` |
| `desactivado` | Ninguno | No cambia |

Si el envío de un correo falla o la API se detiene, las facturas restantes conservan su estado. Para continuar, vuelve a llamar al endpoint.

## Pruebas del backend

```powershell
cd customer-invoices-backend
dotnet test
```

Son pruebas unitarias de los servicios de clientes y facturas. No necesitan Docker.

## Configuración

**Backend:** los valores están en `customer-invoices-backend/src/CustomerInvoices-Backend.Api/appsettings.json`. Se pueden sobrescribir con variables de entorno, usando `__` para separar los niveles:

| Variable | Valor por defecto | Uso |
|---|---|---|
| `SeedDatabase` | `false` | Crea los datos de prueba al iniciar |
| `MongoDbSettings__ConnectionString` | MongoDB local | Conexión a la base de datos |
| `MongoDbSettings__DatabaseName` | `CustomerInvoices` | Nombre de la base de datos |
| `EmailSettings__SmtpHost` | `localhost` | Servidor SMTP |
| `EmailSettings__SmtpPort` | `1025` | Puerto SMTP |
| `Cors__AllowedOrigins__0` | `http://localhost:4200` | Origen permitido para el frontend |

**Docker:** para cambiar puertos o credenciales, copia `.env.example` como `.env` y edítalo. Si lo haces, actualiza también la configuración del backend. Las credenciales de MongoDB solo se aplican al crear el volumen por primera vez.

**Frontend:** la dirección del backend está en `customer-invoices-frontend/src/environments/globals.ts`.

Las credenciales incluidas en el repositorio son solo para desarrollo local.

## Detener los servicios

```powershell
docker compose down
```

Los datos se conservan. Para borrarlos también, usa `docker compose down -v`.

## Estructura

```
├── docker-compose.yml
├── customer-invoices-backend
│   ├── src
│   │   ├── CustomerInvoices-Backend.Api             Controladores y configuración
│   │   ├── CustomerInvoices-Backend.Application     Servicios y tareas en segundo plano
│   │   ├── CustomerInvoices-Backend.Domain          Entidades e interfaces de repositorios
│   │   └── CustomerInvoices-Backend.Infrastructure  MongoDB, correo y seeder
│   └── tests
│       └── CustomerInvoices-Backend.Api.Tests       Pruebas unitarias
└── customer-invoices-frontend                       Aplicación Angular
```
