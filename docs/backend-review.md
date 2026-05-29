# Backend Review — FinCore API

Revisión completa del backend: qué funciona bien, qué no, alertas de seguridad, mejoras propuestas y opiniones técnicas.

---

## Lo que está bien

- **Clean Architecture bien aplicada** — dependencias fluyen hacia adentro, Infrastructure implementa interfaces declaradas en Domain/Application. La organización por feature dentro de cada capa funciona y escala.
- **Entidades con invariantes en el dominio** — `Account.debit()` valida balance, `Transaction.create()` valida monto y cuentas distintas. La lógica de negocio vive donde debe.
- **Factory methods + private setters** — entidades inmutables salvo por sus propios métodos.
- **EF Core configurations explícitas** — nada por convención, todo declarado: precision en decimales, max length, índices por campo filtrable, enums como string.
- **Coverage de tests sólido** — unit (Moq) + integration (Testcontainers) cubre los caminos felices y los errores principales.
- **Seed idempotente** — no duplica si ya hay datos.
- **`JsonStringEnumConverter`** — los campos `status` y `type` aparecen como strings, no enteros mágicos.

---

## Lo que está mal o falta

### 1. No hay validación de DTOs entrantes (crítico)

Los records no tienen `[Required]`, `[StringLength]`, `[Range]`, etc. Mandar `POST /api/accounts` con `{}` produce un `NullReferenceException` o un account con campos vacíos. No hay `ModelState` check en los controllers.

**Fix:** agregar FluentValidation o data annotations + `[ApiController]` ya gatilla 400 automático si las validás.

### 2. `CompleteTransactionUseCase` no re-valida nada (crítico para integridad)

```csharp
// src/FinCore.Application/transactions/use-cases/complete-transaction-use-case.cs
transaction.complete();
source.debit(transaction.Amount);   // no chequea si source sigue activa
destination.credit(transaction.Amount); // no chequea destino tampoco
```

Si entre la creación (Pending) y la completitud alguien desactiva la cuenta origen o destino, la transacción se aprueba igual. Tampoco re-valida saldo explícitamente.

### 3. No se valida que origen y destino tengan la misma moneda

Podés mandar 100 USD desde una cuenta USD a una cuenta EUR. El sistema lo permite y simplemente debita 100 de una y acredita 100 en la otra. Bug de negocio serio.

### 4. Race condition en saldos (concurrencia)

No hay optimistic concurrency (`[Timestamp]` o `xmin` con `IsRowVersion`). Dos requests simultáneos para completar transacciones distintas sobre la misma cuenta origen con balance limítrofe pueden ambos pasar la verificación y dejar el saldo negativo.

**Fix:** agregar `xmin` como `IsRowVersion` en `Account` y EF Core lanza `DbUpdateConcurrencyException` si hubo conflicto.

### 5. `TransactionType` (Debit/Credit) no hace nada (smell)

`CompleteTransactionUseCase` hace `source.debit()` + `destination.credit()` siempre, independiente del `Type`. El campo existe pero no cambia comportamiento. O es decorativo y debería removerse, o le falta lógica.

### 6. Migrations + Seed en cada arranque de la API

```csharp
// Program.cs
await db.Database.MigrateAsync();
await DataSeeder.SeedAsync(db);
```

En producción esto es peligroso: si dos instancias arrancan en paralelo pueden chocar. Las migrations deben ser un step separado del deploy. El seed solo en dev.

**Fix:** envolver en `if (app.Environment.IsDevelopment())` o sacarlo al CI/CD.

### 7. No hay health endpoint

Ni `/health` ni `/healthz`. Cualquier orquestador (k8s, ECS) lo necesita para liveness/readiness.

### 8. El formato de error no es estándar

Devolvemos `{ "error": "..." }`. La convención moderna es RFC 7807 (`application/problem+json`) que ASP.NET Core ya provee con `Results.Problem()` o `ProblemDetails`.

### 9. `DotNetEnv.Env.Load()` corre en producción también

La búsqueda de `.env.local` / `.env` no está condicionada al entorno. En prod, donde las variables vienen del orquestador, esto es ruido innecesario y posible source de bugs.

**Fix:** `if (builder.Environment.IsDevelopment()) { ... }`.

---

## Seguridad

### Alta

1. **No rate limiting en `/api/auth/login`** — brute force libre. Una IP puede probar 1000 passwords por segundo. Agregar `Microsoft.AspNetCore.RateLimiting` (built-in en .NET 7+).
2. **`PasswordHash` se devuelve si serializás un `User`** — hoy no se expone, pero si alguien agrega un endpoint `/api/users/me` sin DTO, se filtra el hash. Marcar `PasswordHash` con `[JsonIgnore]` o asegurar que solo se exponen DTOs.
3. **JWT sin refresh token** — si el token de 60 min expira, el usuario tiene que loguearse de nuevo. Para una app real con UI vas a querer refresh tokens + revocation.

### Media

4. **CORS con `AllowAnyHeader().AllowAnyMethod()`** — está atado a un origen específico, lo cual lo salva. Si alguien cambia `Cors__AllowedOrigin` a `*` por error, queda completamente abierto. Loggear el origen al arrancar ayuda.
5. **El mensaje de `InvalidOperationException` se devuelve textual al cliente** — está bien para errores de negocio, pero si EF lanza un `InvalidOperationException` interno (por ejemplo, tracking duplicado), filtraría detalle interno como 400.
6. **El JWT secret en `.env.local` de ejemplo es predictible** — en prod, generar 32+ bytes aleatorios.
7. **No hay validación de complejidad de password** — si agregás registro, alguien va a poder usar `123`.

### Baja

8. **No hay request size limit** — un payload grande tira la API. Configurar `MaxRequestBodySize`.
9. **Logging del error middleware** loguea `ex.Message` y el path, pero no incluye `userId` (claim del JWT) ni `correlationId`. Para auditar incidentes vas a quererlo.

---

## Mejoras / opiniones

### Sobre el código

1. **Convenciones invertidas (snake_case en DTOs, camelCase en métodos de dominio)** — funcionan pero cualquier dev .NET que entre al proyecto tropieza. Lo aceptable: dejar PascalCase en C# y usar `JsonNamingPolicy.SnakeCaseLower` en `AddJsonOptions` para que el JSON salga snake_case sin distorsionar el código. Idem con métodos de dominio.
2. **`internal static class AccountMappings`** — los extension methods sobre entities cuando crecen explotan. Cuando crezca, mover a un `Mappings/` dedicado o usar Mapster/AutoMapper.
3. **`PagedResult<T>` no es un `record`** — y debería serlo, es un value object inmutable.
4. **El `AuditLog` solo registra cambios de estado en transacciones** — si es para compliance, faltan: creación/desactivación de cuentas, modificaciones, accesos. Si es solo para tracking de aprobaciones, OK pero el nombre engaña.
5. **No hay logging estructurado** — todo va por `ILogger` sin scopes. Para producción agregar `Serilog` con enrichers (UserId, CorrelationId).

### Sobre el diseño

6. **No hay API versioning** — `/api/v1/accounts`. Hoy no duele, pero cualquier breaking change rompe clientes.
7. **No hay idempotency keys en POST** — si el cliente hace retry de `POST /api/transactions` por timeout, doble transacción. Header `Idempotency-Key` + cache de 24h.
8. **Search por `Contains`** (`LIKE '%x%'`) no usa índice. Para datasets grandes vas a querer `pg_trgm` o full-text. Para esta escala está bien.
9. **`GetTransactions` no permite ordenar** — siempre `OrderByDescending(CreatedAt)`. Razonable como default pero limitante.
10. **No usamos `Result<T>` para errores esperados** — todo se maneja con excepciones, incluyendo cosas predecibles como "cuenta no encontrada". Las excepciones son caras y mezclan errores reales con flow control. Un `OneOf<T, NotFound, BusinessError>` o un `Result<T>` propio sería más limpio. Es un debate religioso en .NET.

---

## Resumen ejecutivo

Prioridades antes de cualquier "go live":

| # | Cambio | Esfuerzo |
|---|--------|----------|
| 1 | Validación de DTOs (FluentValidation o annotations) | 1 día |
| 2 | Currency match en transacciones | 30 min |
| 3 | Optimistic concurrency (`xmin`) en `Account` | 1 hora |
| 4 | Rate limiting en login | 30 min |
| 5 | Migrate/Seed condicional a Development | 5 min |
| 6 | Health endpoint | 10 min |

El resto puede quedar como deuda técnica sin riesgo inmediato.
