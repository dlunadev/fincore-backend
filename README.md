# FinCore API

Portal de gestión de transferencias entre cuentas. API REST construida con .NET 10, PostgreSQL y Clean Architecture.

---

## Prerrequisitos

| Herramienta | Versión mínima |
|-------------|----------------|
| .NET SDK    | 10.0           |
| Docker      | 24+            |
| Node.js     | 18+ _(solo para commitlint)_ |

> **macOS (Apple Silicon):** instalá el SDK con Homebrew y agregá el PATH:
> ```bash
> brew install dotnet
> echo 'export PATH="/opt/homebrew/opt/dotnet/bin:$HOME/.dotnet/tools:$PATH"' >> ~/.zshrc
> source ~/.zshrc
> ```

---

## Configuración del entorno

Copiá el archivo de ejemplo y editá tus valores:

```bash
cp .env.example .env.local
```

> También podés usar `.env` directamente — la API busca `.env.local` primero y cae a `.env` como fallback.

Variables mínimas:

| Variable | Ejemplo |
|----------|---------|
| `POSTGRES_PASSWORD` | `s3cr3t` |
| `ConnectionStrings__DefaultConnection` | `Host=localhost;Port=5432;Database=fincore;Username=fincore_user;Password=s3cr3t` |
| `Jwt__SecretKey` | cadena aleatoria de mínimo 32 caracteres |

> La password en `POSTGRES_PASSWORD` y en `ConnectionStrings__DefaultConnection` deben ser **idénticas**.

El archivo de entorno se carga automáticamente **solo en Development**. En producción las variables deben venir del orquestador (Docker, k8s, etc.).

---

## Base de datos

Levantá PostgreSQL con Docker:

```bash
docker-compose up -d
```

> Si cambiaste la password después de haber levantado el contenedor, recreá el volumen:
> ```bash
> docker-compose down -v && docker-compose up -d
> ```

Las migraciones y el seed se ejecutan automáticamente al iniciar la API **en entorno Development**. Para correr migraciones manualmente:

```bash
DOTNET_ROLL_FORWARD=LatestMajor dotnet ef migrations add <nombre> \
  --project src/FinCore.Infrastructure \
  --startup-project src/FinCore.WebAPI \
  --output-dir persistence/migrations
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

La API necesita `ASPNETCORE_ENVIRONMENT=Development` para cargar el archivo `.env` y ejecutar migraciones. Esto se configura en `Properties/launchSettings.json` (gitignoreado — crealo la primera vez):

```json
{
  "profiles": {
    "http": {
      "commandName": "Project",
      "applicationUrl": "http://localhost:5000",
      "environmentVariables": {
        "ASPNETCORE_ENVIRONMENT": "Development"
      }
    }
  }
}
```

La API queda disponible en `http://localhost:5000`.

Swagger UI: `http://localhost:5000/swagger`

Health check: `http://localhost:5000/healthz`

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
→ devuelve { token, expires_at, user: { id, email, name } }
→ usar el token como: Authorization: Bearer <token>
```

En Swagger, click en **Authorize** e ingresá el token.

> **Rate limiting:** el endpoint de login acepta un máximo de **10 requests por minuto** por instancia. Exceder ese límite devuelve `429 Too Many Requests`.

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

**Respuesta:**
```json
{
  "token": "eyJhbGci...",
  "expires_at": "2026-05-29T04:00:00Z",
  "user": {
    "id": "uuid",
    "email": "admin@fincore.com",
    "name": "Admin"
  }
}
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
  "account_number": "ACC-010",
  "holder_name": "Empresa Ejemplo SA",
  "currency": "USD",
  "initial_balance": 50000.00
}
```

Monedas válidas: `USD`, `EUR`, `GBP`, `ARS`, `BRL`, `MXN`.

**Body — PUT /api/accounts/{id}:**
```json
{
  "holder_name": "Empresa Ejemplo Actualizada SA",
  "currency": "USD"
}
```

**Reglas de negocio:**
- El número de cuenta debe ser único.
- Desactivar una cuenta no la elimina — queda con estado `Inactive`.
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
  "source_account_id": "uuid-cuenta-origen",
  "destination_account_id": "uuid-cuenta-destino",
  "type": "Debit",
  "amount": 5000.00
}
```

**Respuesta:**
```json
{
  "id": "uuid",
  "source_account_id": "uuid",
  "destination_account_id": "uuid",
  "source_account": { "account_number": "ACC-001", "holder_name": "Alice" },
  "destination_account": { "account_number": "ACC-002", "holder_name": "Bob" },
  "type": "Debit",
  "amount": 5000.00,
  "status": "Pending",
  "created_at": "2026-05-29T00:00:00Z",
  "updated_at": "2026-05-29T00:00:00Z"
}
```

**Reglas de negocio:**
- Al registrar, el estado inicial es siempre `Pending`.
- La cuenta origen debe estar activa y tener saldo suficiente.
- La cuenta origen y destino deben tener la **misma moneda**.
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
    "id": "uuid",
    "transaction_id": "uuid",
    "performed_by": "Admin",
    "previous_status": "Pending",
    "new_status": "Completed",
    "timestamp": "2026-05-29T03:00:00Z"
  }
]
```

---

## Respuestas de error

| Código | Cuándo |
|--------|--------|
| `400` | Validación de input (FluentValidation) o regla de negocio violada |
| `401` | Token ausente, inválido o expirado |
| `404` | Recurso no encontrado |
| `409` | Conflicto de concurrencia — la cuenta fue modificada por otra operación simultánea |
| `429` | Rate limit excedido en `/api/auth/login` |
| `500` | Error inesperado del servidor |

**Formato (errores de negocio):**
```json
{ "error": "descripción del error" }
```

**Formato (validación de input — 400):**
```json
{
  "errors": {
    "amount": ["Amount must be greater than zero."],
    "source_account_id": ["Source account ID is required."]
  }
}
```

---

## Arquitectura

```
src/
├── FinCore.Domain/          # Entidades, interfaces de repositorios, enumeraciones
├── FinCore.Application/     # Casos de uso, DTOs, validators, interfaces de servicios
├── FinCore.Infrastructure/  # EF Core, repositorios, JWT, BCrypt
└── FinCore.WebAPI/          # Controllers, middleware, Swagger, Program.cs
```

Cada capa se organiza internamente por dominio: `accounts/`, `transactions/`, `audit/`, `auth/`.

Las dependencias fluyen hacia adentro: `WebAPI → Application → Domain`. Infrastructure implementa las interfaces definidas en Domain y Application.

---

## Tests

### Correr todos los tests

```bash
# Unit tests (sin dependencias externas)
dotnet test tests/FinCore.Application.Tests

# Integration tests (requiere Docker corriendo)
dotnet test tests/FinCore.Integration.Tests

# Todos juntos
dotnet test
```

### Unit tests — `FinCore.Application.Tests`

74 tests sin dependencias externas. Usan **Moq** para mockear repositorios y servicios.

| Área | Archivo | Tests |
|------|---------|-------|
| Domain | `domain/account-tests.cs` | `create`, `update`, `deactivate`, `debit`, `credit`, `hasSufficientBalance` |
| Domain | `domain/transaction-tests.cs` | `create`, `complete`, `reject`, `isPending` — incluyendo estados inválidos |
| Domain | `domain/audit-log-tests.cs` | `create` |
| Accounts | `accounts/create-account-use-case-tests.cs` | éxito, número duplicado |
| Accounts | `accounts/update-account-use-case-tests.cs` | éxito, no encontrado |
| Accounts | `accounts/deactivate-account-use-case-tests.cs` | éxito, no encontrado |
| Accounts | `accounts/get-account-use-case-tests.cs` | éxito, no encontrado |
| Accounts | `accounts/get-accounts-use-case-tests.cs` | paginación |
| Transactions | `transactions/create-transaction-use-case-tests.cs` | éxito, cuenta inactiva, saldo insuficiente, destino no encontrado, currency mismatch |
| Transactions | `transactions/complete-transaction-use-case-tests.cs` | éxito, no encontrado, ya completada |
| Transactions | `transactions/reject-transaction-use-case-tests.cs` | éxito, no encontrado, ya rechazada |
| Transactions | `transactions/get-transaction-use-case-tests.cs` | éxito, no encontrado |
| Transactions | `transactions/get-transactions-use-case-tests.cs` | filtros + paginación |
| Audit | `audit/get-audit-logs-use-case-tests.cs` | éxito, transacción no encontrada |
| Auth | `auth/login-use-case-tests.cs` | éxito, email inválido, contraseña incorrecta |
| Validators | `validators/login-request-validator-tests.cs` | email válido/inválido, password mínima |
| Validators | `validators/create-account-request-validator-tests.cs` | campos requeridos, currency válida, balance >= 0 |
| Validators | `validators/create-transaction-request-validator-tests.cs` | IDs requeridos, origen ≠ destino, monto > 0 |

### Integration tests — `FinCore.Integration.Tests`

Usan **Testcontainers** para levantar un PostgreSQL real por suite. Las migraciones se aplican automáticamente al iniciar el fixture. Cada clase limpia sus tablas antes de ejecutar.

| Área | Archivo | Tests |
|------|---------|-------|
| Accounts | `accounts/account-repository-tests.cs` | CRUD, búsqueda por nombre/número, paginación |
| Transactions | `transactions/transaction-repository-tests.cs` | CRUD, filtro por estado y tipo |
| Audit | `audit/audit-log-repository-tests.cs` | inserción, orden por timestamp |
| Auth | `auth/user-repository-tests.cs` | búsqueda por email, email inexistente |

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
