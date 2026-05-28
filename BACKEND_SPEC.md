# FinCore API — Especificación Backend

> Extraído de: Prueba Técnica Desarrollador Fullstack v1.0 · 2025

---

## Stack

| Capa         | Tecnología                        | Versión mínima |
|--------------|-----------------------------------|----------------|
| Backend      | .NET 8 (C#) — ASP.NET Core Web API | .NET 8 LTS     |
| Base de datos | PostgreSQL                        | PostgreSQL 15+ |
| ORM          | Entity Framework Core o Dapper    | EF Core 8      |
| Auth         | JWT Bearer Tokens                 | —              |

---

## Dominio

### Entidades

**Account (Cuenta)**
- Número de cuenta (único)
- Titular
- Moneda
- Saldo
- Estado: `Activa` / `Inactiva`

**Transaction (Transacción)**
- Cuenta origen
- Cuenta destino
- Tipo: `Débito` / `Crédito`
- Monto
- Estado: `Pendiente` / `Completada` / `Rechazada`
- Fecha

**AuditLog (Registro de auditoría)**
- Usuario que realizó el cambio
- Estado anterior
- Estado nuevo
- Timestamp

---

## Historias de usuario (scope backend)

### Historia 1 — Cuentas

- `GET /accounts` — Listado con búsqueda por nombre o número. **Paginado en servidor.**
- `POST /accounts` — Crear cuenta. Validar que el número de cuenta sea único.
- `PUT /accounts/{id}` — Editar cuenta.
- `PATCH /accounts/{id}/deactivate` — Desactivar cuenta (no elimina del sistema).

**Reglas de negocio:**
- Las cuentas inactivas no pueden usarse en nuevas transacciones.

---

### Historia 2 — Transacciones

- `POST /transactions` — Registrar transacción. Estado inicial siempre `Pendiente`.
- `GET /transactions` — Listado filtrable por estado, tipo y rango de fechas. **Paginado en servidor.**

**Reglas de negocio al registrar:**
- La cuenta origen debe estar activa.
- La cuenta origen debe tener saldo suficiente.
- El saldo **no** se actualiza al registrar — solo cuando la transacción pasa a `Completada`.

---

### Historia 3 — Cambio de estado y auditoría

- `PATCH /transactions/{id}/complete` — Aprobar transacción.
- `PATCH /transactions/{id}/reject` — Rechazar transacción.
- `GET /transactions/{id}/audit` — Historial de auditoría de una transacción.

**Reglas de negocio:**
- Solo las transacciones en estado `Pendiente` pueden cambiar de estado.
- Al `Completada`: ajustar saldos de ambas cuentas.
- Al `Rechazada`: los saldos no cambian.
- Cada cambio genera un `AuditLog` con: usuario (puede ser valor fijo si no hay login completo), estado anterior, estado nuevo y timestamp.

---

## Seguridad

- Todos los endpoints protegidos con **JWT Bearer Token**. Sin token válido → sin respuesta.
- Contraseñas hasheadas con **bcrypt**. Nunca en texto plano en la base de datos.
- **CORS** configurado para aceptar únicamente el origen del frontend.

---

## Manejo de errores HTTP

| Código | Cuándo usarlo                        |
|--------|--------------------------------------|
| 400    | Errores de validación                |
| 401    | Sin autenticación / token inválido   |
| 404    | Recurso no encontrado                |
| 500    | Errores inesperados del servidor     |

- Los errores del servidor deben registrarse en consola con suficiente contexto para entender qué pasó.

---

## Rendimiento

- La paginación es **obligatoriamente en servidor**. No se acepta traer todos los registros y filtrar en el cliente.
- Los campos usados para filtrar deben tener **índices en la base de datos**: `estado`, `fecha`, `cuenta`.

---

## Arquitectura — Clean Architecture

Cuatro proyectos en la solución. Las dependencias fluyen **hacia adentro** (Domain no depende de nadie).

```
src/
├── FinCore.Domain          # Entidades, interfaces de repositorios, enumeraciones
├── FinCore.Application     # Casos de uso, DTOs, interfaces de servicios, validaciones
├── FinCore.Infrastructure  # Repositorios, DbContext, migraciones, JWT
└── FinCore.WebAPI          # Controllers, middlewares, Swagger, DI, Program.cs
```

### Detalle por capa

| Proyecto           | Responsabilidad                                                                 | Dependencias         |
|--------------------|---------------------------------------------------------------------------------|----------------------|
| `Domain`           | Entidades (`Account`, `Transaction`, `AuditLog`), interfaces de repos, enums   | Ninguna              |
| `Application`      | Casos de uso, DTOs, interfaces de servicios, validaciones de negocio            | Solo `Domain`        |
| `Infrastructure`   | Implementaciones de repos, `DbContext` EF Core, migraciones, JWT               | `Application`        |
| `WebAPI`           | Controllers, middlewares de error, Swagger, DI container, `Program.cs`         | `Application` + `Infrastructure` |

**Regla:** Sin lógica de negocio en los controllers. Toda la lógica va en `Application`.

---

## Qué entregar (repositorio backend)

- [ ] Código fuente con estructura Clean Architecture completa.
- [ ] Script SQL **o** migraciones de EF Core para inicializar la base de datos.
  - Seed: al menos **5 cuentas** de ejemplo.
  - Seed: al menos **10 transacciones** en distintos estados.
- [ ] Archivo `.env.example` con todas las variables de entorno documentadas.
- [ ] Swagger activo en entorno de desarrollo.
- [ ] README funcional (ver sección abajo).

---

## README — Mínimo requerido

1. Prerequisitos con versiones exactas (.NET, PostgreSQL).
2. Cómo configurar las variables de entorno.
3. Cómo inicializar la base de datos.
4. Comando exacto para correr el proyecto en modo desarrollo.
5. URL de Swagger.
6. Decisiones técnicas no obvias explicadas brevemente.

---

## Criterios de evaluación (backend)

| Pilar                    | Qué se revisa                                                                                      | Peso   |
|--------------------------|----------------------------------------------------------------------------------------------------|--------|
| Arquitectura y Diseño    | 4 capas bien separadas, dependencias hacia adentro, sin lógica en controllers, interfaces + DI     | 25 pts |
| Calidad del Código       | Nombres claros, métodos con una sola responsabilidad, sin duplicación, principios SOLID evidentes  | 25 pts |
| Dominio del Stack (.NET) | Endpoints RESTful bien definidos, manejo correcto de errores HTTP                                  | 25 pts |
| Base de Datos            | Modelo relacional con FK y constraints, índices donde corresponde, ORM sin N+1, seed funcional     | 15 pts |
| Entrega y Documentación  | README funcional, historial de commits coherente, repositorio separado del frontend                | 10 pts |

**Total: 100 pts**

### Escala

| Puntaje  | Nivel     |
|----------|-----------|
| 90 – 100 | Excelente |
| 75 – 89  | Muy bueno |
| 60 – 74  | Aceptable |
| < 60     | No cumple |

---

## Commits

- Un commit por feature o cambio lógico.
- Evitar mensajes genéricos: `fix`, `changes`, `wip`.
- Un solo commit con todo descuenta puntos en evaluación.
