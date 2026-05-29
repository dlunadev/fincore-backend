# FinCore Backend — API Reference

**Base URL:** `https://<host>/api`  
**Auth:** JWT Bearer (excepto `/auth/login`)  
**Errores estándar:** `{ "error": "mensaje" }`

---

## Enums

```csharp
AccountStatus    { Active, Inactive }
TransactionType  { Debit, Credit }
TransactionStatus { Pending, Completed, Rejected }
```

---

## Tipos reutilizables

### `PagedResult<T>`

```json
{
  "items":      "T[]",
  "totalCount": "int",
  "page":       "int",
  "pageSize":   "int",
  "totalPages": "int"
}
```

> `totalPages` es calculado: `ceil(totalCount / pageSize)`

---

## Auth

### `POST /api/auth/login`

Sin autenticación requerida.

**Input** (`LoginRequest`)
```json
{ "email": "string", "password": "string" }
```

**Output `200`** (`LoginResponse`)
```json
{ "token": "string (JWT)", "name": "string", "email": "string" }
```

| Código | Causa |
|--------|-------|
| `401`  | Credenciales inválidas |

---

## Accounts

Todos los endpoints requieren `Authorization: Bearer <token>`.

### `GET /api/accounts`

**Query params**

| Param      | Tipo     | Default | Descripción        |
|------------|----------|---------|--------------------|
| `search`   | `string` | `null`  | Búsqueda libre     |
| `page`     | `int`    | `1`     | Página actual      |
| `pageSize` | `int`    | `20`    | Items por página   |

**Output `200`** → `PagedResult<AccountResponse>`
```json
{
  "items": [{
    "id":             "guid",
    "account_number": "string",
    "holder_name":    "string",
    "currency":       "string",
    "balance":        "decimal",
    "status":         "Active | Inactive",
    "created_at":     "datetime",
    "updated_at":     "datetime"
  }],
  "totalCount": 0, "page": 1, "pageSize": 20, "totalPages": 0
}
```

---

### `GET /api/accounts/{id}`

**Path:** `id: guid`

**Output `200`** → `AccountResponse` (mismo shape que arriba)

| Código | Causa |
|--------|-------|
| `404`  | Account no encontrada |

---

### `POST /api/accounts`

**Input** (`CreateAccountRequest`)
```json
{
  "account_number":  "string",
  "holder_name":     "string",
  "currency":        "string",
  "initial_balance": "decimal"
}
```

**Output `201`** → `AccountResponse`  
`Location: /api/accounts/{id}`

| Código | Causa |
|--------|-------|
| `400`  | `account_number` ya en uso |

---

### `PUT /api/accounts/{id}`

**Input** (`UpdateAccountRequest`)
```json
{ "holder_name": "string", "currency": "string" }
```

**Output `200`** → `AccountResponse`

| Código | Causa |
|--------|-------|
| `404`  | Account no encontrada |

---

### `PATCH /api/accounts/{id}/deactivate`

Sin body.

**Output `204 No Content`**

| Código | Causa |
|--------|-------|
| `404`  | Account no encontrada |

---

## Transactions

Todos los endpoints requieren `Authorization: Bearer <token>`.

### `GET /api/transactions`

**Query params**

| Param      | Tipo                | Default | Descripción      |
|------------|---------------------|---------|------------------|
| `status`   | `TransactionStatus` | `null`  | Filtro por estado |
| `type`     | `TransactionType`   | `null`  | Filtro por tipo  |
| `from`     | `datetime`          | `null`  | Fecha inicio     |
| `to`       | `datetime`          | `null`  | Fecha fin        |
| `page`     | `int`               | `1`     | Página actual    |
| `pageSize` | `int`               | `20`    | Items por página |

**Output `200`** → `PagedResult<TransactionResponse>`
```json
{
  "items": [{
    "id":                     "guid",
    "source_account_id":      "guid",
    "destination_account_id": "guid",
    "type":                   "Debit | Credit",
    "amount":                 "decimal",
    "status":                 "Pending | Completed | Rejected",
    "created_at":             "datetime",
    "updated_at":             "datetime"
  }],
  "totalCount": 0, "page": 1, "pageSize": 20, "totalPages": 0
}
```

---

### `GET /api/transactions/{id}`

**Output `200`** → `TransactionResponse`

| Código | Causa |
|--------|-------|
| `404`  | Transacción no encontrada |

---

### `POST /api/transactions`

**Input** (`CreateTransactionRequest`)
```json
{
  "source_account_id":      "guid",
  "destination_account_id": "guid",
  "type":                   "Debit | Credit",
  "amount":                 "decimal"
}
```

**Output `201`** → `TransactionResponse`  
`Location: /api/transactions/{id}`

**Validaciones de dominio** (→ `400`)
- `amount` debe ser positivo
- `source_account_id ≠ destination_account_id`
- Source account debe existir y estar `Active`
- Source account debe tener saldo suficiente
- Destination account debe existir y estar `Active`

---

### `PATCH /api/transactions/{id}/complete`

Sin body. El `performed_by` se extrae del JWT (`ClaimTypes.Name`).

**Output `200`** → `TransactionResponse` con `status: Completed`

**Efectos colaterales:**
- Debita `amount` de la source account
- Acredita `amount` en la destination account
- Crea un `AuditLog` con `previousStatus → Completed`

| Código | Causa |
|--------|-------|
| `404`  | Transacción o cuenta no encontrada |
| `400`  | La transacción no está en estado `Pending` |

---

### `PATCH /api/transactions/{id}/reject`

Sin body. El `performed_by` se extrae del JWT.

**Output `200`** → `TransactionResponse` con `status: Rejected`

**Efectos colaterales:**
- Crea un `AuditLog` con `previousStatus → Rejected`
- No mueve saldo

| Código | Causa |
|--------|-------|
| `404`  | Transacción no encontrada |
| `400`  | La transacción no está en estado `Pending` |

---

### `GET /api/transactions/{id}/audit`

**Output `200`** → `AuditLogResponse[]`
```json
[{
  "id":              "guid",
  "transaction_id":  "guid",
  "performed_by":    "string (nombre del usuario JWT)",
  "previous_status": "Pending | Completed | Rejected",
  "new_status":      "Pending | Completed | Rejected",
  "timestamp":       "datetime"
}]
```

| Código | Causa |
|--------|-------|
| `404`  | Transacción no encontrada |

---

## Manejo de errores global

El middleware `ErrorHandlingMiddleware` convierte excepciones de dominio en respuestas HTTP:

| Excepción                     | HTTP  |
|-------------------------------|-------|
| `KeyNotFoundException`        | `404` |
| `InvalidOperationException`   | `400` |
| `UnauthorizedAccessException` | `401` |
| Cualquier otra                | `500` |

Response body siempre: `{ "error": "mensaje" }`
