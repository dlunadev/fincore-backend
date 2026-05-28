# FinCore API

Portal de gestión de transferencias entre cuentas. API REST construida con .NET 8, PostgreSQL y Clean Architecture.

---

## Prerrequisitos

| Herramienta | Versión mínima |
|-------------|----------------|
| .NET SDK    | 8.0 LTS        |
| PostgreSQL  | 15             |
| Docker      | 24+            |
| Node.js     | 18+ _(solo para commitlint)_ |

---

## Configuración del entorno

```bash
cp .env.example .env
```

Edita `.env` y completa al menos estas variables (ver `.env.example` para la lista completa):

| Variable | Valor de ejemplo |
|----------|-----------------|
| `POSTGRES_PASSWORD` | `s3cr3t` |
| `ConnectionStrings__DefaultConnection` | `Host=localhost;Port=5432;Database=fincore;Username=fincore_user;Password=s3cr3t` |
| `Jwt__SecretKey` | cadena aleatoria de mínimo 32 caracteres |

---

## Base de datos

Levanta PostgreSQL con Docker:

```bash
docker-compose up -d
```

Las migraciones y el seed se ejecutan automáticamente al iniciar la API. Si preferís correrlos manualmente:

```bash
dotnet ef database update --project src/FinCore.Infrastructure --startup-project src/FinCore.WebAPI
```

Para cargar datos de ejemplo directamente con SQL:

```bash
psql -h localhost -U fincore_user -d fincore -f db/seed.sql
```

**Datos de seed incluidos:**
- 5 cuentas (4 activas, 1 inactiva)
- 10 transacciones en distintos estados (Pendiente, Completada, Rechazada)
- 3 registros de auditoría
- 1 usuario administrador

---

## Levantar en desarrollo

```bash
dotnet run --project src/FinCore.WebAPI
```

La API queda disponible en `http://localhost:5000`.

Swagger UI: `http://localhost:5000/swagger`

---

## Autenticación

Todos los endpoints (excepto `/api/auth/login`) requieren JWT.

**Usuario por defecto (seed):**

```
Email:    admin@fincore.com
Password: Admin123!
```

**Flujo:**

```
POST /api/auth/login
→ devuelve { token, name, email }
→ usar el token como: Authorization: Bearer <token>
```

En Swagger, click en **Authorize** e ingresá el token.

---

## Endpoints

### Autenticación

| Método | Ruta | Descripción |
|--------|------|-------------|
| `POST` | `/api/auth/login` | Obtener JWT |

**Body:**
```json
{ "email": "admin@fincore.com", "password": "Admin123!" }
```

---

### Cuentas `/api/accounts`

| Método | Ruta | Descripción |
|--------|------|-------------|
| `GET` | `/api/accounts` | Listar cuentas (paginado + búsqueda) |
| `GET` | `/api/accounts/{id}` | Obtener cuenta por ID |
| `POST` | `/api/accounts` | Crear cuenta |
| `PUT` | `/api/accounts/{id}` | Editar cuenta |
| `PATCH` | `/api/accounts/{id}/deactivate` | Desactivar cuenta |

**Query params — GET /api/accounts:**

| Param | Tipo | Descripción |
|-------|------|-------------|
| `search` | string | Busca por nombre o número de cuenta |
| `page` | int | Número de página (default: 1) |
| `pageSize` | int | Registros por página (default: 20) |

**Body — POST /api/accounts:**
```json
{
  "accountNumber": "ACC-010",
  "holderName": "Empresa Ejemplo SA",
  "currency": "USD",
  "initialBalance": 50000.00
}
```

**Body — PUT /api/accounts/{id}:**
```json
{
  "holderName": "Empresa Ejemplo Actualizada SA",
  "currency": "USD"
}
```

**Reglas de negocio:**
- El número de cuenta debe ser único.
- Desactivar una cuenta no la elimina — queda en el sistema con estado `Inactive`.
- Las cuentas inactivas no pueden usarse como origen ni destino en nuevas transacciones.

---

### Transacciones `/api/transactions`

| Método | Ruta | Descripción |
|--------|------|-------------|
| `GET` | `/api/transactions` | Listar transacciones (paginado + filtros) |
| `GET` | `/api/transactions/{id}` | Obtener transacción por ID |
| `POST` | `/api/transactions` | Registrar transacción |
| `PATCH` | `/api/transactions/{id}/complete` | Aprobar transacción |
| `PATCH` | `/api/transactions/{id}/reject` | Rechazar transacción |
| `GET` | `/api/transactions/{id}/audit` | Historial de auditoría |

**Query params — GET /api/transactions:**

| Param | Tipo | Valores |
|-------|------|---------|
| `status` | string | `Pending`, `Completed`, `Rejected` |
| `type` | string | `Debit`, `Credit` |
| `from` | datetime | Fecha inicio (`2025-01-01`) |
| `to` | datetime | Fecha fin (`2025-12-31`) |
| `page` | int | Default: 1 |
| `pageSize` | int | Default: 20 |

**Body — POST /api/transactions:**
```json
{
  "sourceAccountId": "uuid-cuenta-origen",
  "destinationAccountId": "uuid-cuenta-destino",
  "type": "Debit",
  "amount": 5000.00
}
```

**Reglas de negocio:**
- Al registrar, el estado inicial es siempre `Pending`.
- La cuenta origen debe estar activa y tener saldo suficiente.
- Solo las transacciones en estado `Pending` pueden cambiar de estado.
- Al **completar**: se descuenta el monto de la cuenta origen y se acredita en la destino.
- Al **rechazar**: los saldos no cambian.
- Cada cambio de estado genera un registro de auditoría automáticamente.

---

### Auditoría

| Método | Ruta | Descripción |
|--------|------|-------------|
| `GET` | `/api/transactions/{id}/audit` | Historial de cambios de una transacción |

**Respuesta:**
```json
[
  {
    "id": "...",
    "transactionId": "...",
    "performedBy": "Admin",
    "previousStatus": "Pending",
    "newStatus": "Completed",
    "timestamp": "2025-05-28T15:30:00Z"
  }
]
```

---

## Respuestas de error

| Código | Cuándo |
|--------|--------|
| `400` | Validación de negocio (saldo insuficiente, cuenta inactiva, estado inválido) |
| `401` | Token ausente, inválido o expirado |
| `404` | Recurso no encontrado |
| `500` | Error inesperado del servidor |

**Formato:**
```json
{ "error": "descripción del error" }
```

---

## Arquitectura

```
src/
├── FinCore.Domain/          # Entidades, interfaces de repositorios, enumeraciones
├── FinCore.Application/     # Casos de uso, DTOs, interfaces de servicios
├── FinCore.Infrastructure/  # EF Core, repositorios, JWT, BCrypt
└── FinCore.WebAPI/          # Controllers, middleware, Swagger, Program.cs
```

Cada capa se organiza internamente por dominio: `accounts/`, `transactions/`, `audit/`, `auth/`.

Las dependencias fluyen hacia adentro: `WebAPI → Application → Domain`. Infrastructure implementa las interfaces definidas en Domain y Application.

---

## Commits

Este proyecto usa [Conventional Commits](https://www.conventionalcommits.org/) con Husky.

```bash
# Formato
<type>(<scope>): <description>

# Ejemplos
feat(accounts): add server-side pagination
fix(transactions): validate inactive destination account
chore(docker): update postgres image to 15-alpine
```

**Tipos:** `feat`, `fix`, `chore`, `docs`, `refactor`, `test`, `perf`, `ci`, `build`

**Scopes:** `accounts`, `transactions`, `audit`, `auth`, `infra`, `db`, `docker`, `domain`, `application`, `api`
