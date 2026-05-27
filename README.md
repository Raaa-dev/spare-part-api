# KB.SPMS

Starter solution following the command-service pattern from `KBLoyaltyRewardMobileAPI`.

## Projects

- `KB.SPMS.API`
  - API layer (controllers, versioning, middleware pipeline, swagger)
- `KB.SPMS.Service`
  - command services, DTOs, base response, exception + validation middleware, DI extensions

## Folder Structure

- `KB.SPMS.API/Controllers/BaseController.cs`
- `KB.SPMS.API/Controllers/v1/SystemController.cs`
- `KB.SPMS.API/Program.cs`
- `KB.SPMS.Service/Commons/BaseResponse.cs`
- `KB.SPMS.Service/Contracts/IBaseCommandService.cs`
- `KB.SPMS.Service/Services/BaseCommandService.cs`
- `KB.SPMS.Service/Extensions/CommandServiceRegisterExtensions.cs`
- `KB.SPMS.Service/Extensions/ServiceCollectionExtensions.cs`
- `KB.SPMS.Service/Middlewares/ApiExceptionMiddleware.cs`
- `KB.SPMS.Service/Middlewares/ValidateModelFilter.cs`
- `KB.SPMS.Service/Services/SystemHealth/*`

## Pattern

1. Define request/response DTOs under a feature folder in `KB.SPMS.Service/Services/<Feature>/`.
2. Create command service by inheriting `BaseCommandService<TResponse, TRequest>`.
3. Controller calls `RunAsync<TResponse, TRequest>(request)` from `BaseController`.
4. DI auto-registers all command services implementing `IBaseCommandService<,>`.

## Docker

Build API image:

```bash
docker build -t kb-spms-api:latest -f Dockerfile .
```

Run all services (API + PostgreSQL + Redis):

```bash
docker compose up --build -d
```

Stop all services:

```bash
docker compose down
```

API URL:

- `http://localhost:8080/swagger`

Notes:

- PostgreSQL runs on `localhost:5433` by default (`postgres/postgres`, database: `kb_spms`)
- Redis runs on `localhost:6380` by default
- DB schema auto-initializes from `database/postgresql/001_init_spms_schema.sql` on first PostgreSQL startup
- You can override exposed ports with env vars: `API_PORT`, `POSTGRES_PORT`, `REDIS_PORT`

## Rescaffold Database Model

Start containers:

```bash
docker compose up --build -d
docker compose ps
```

PostgreSQL connection (default from compose):

- Host: `localhost`
- Port: `5433`
- Database: `kb_spms`
- Username: `postgres`
- Password: `postgres`

Install scaffold dependencies (one-time):

```bash
dotnet tool uninstall --global dotnet-ef
dotnet tool install --global dotnet-ef --version 9.0.10
dotnet add KB.SPMS.Service package Npgsql.EntityFrameworkCore.PostgreSQL --version 9.0.0
dotnet add KB.SPMS.Service package Microsoft.EntityFrameworkCore.Design --version 9.0.10
dotnet add KB.SPMS.Service package Npgsql --version 9.0.0
dotnet add KB.SPMS.API package Microsoft.EntityFrameworkCore.Design --version 9.0.10
```

Rescaffold:

```bash
dotnet ef dbcontext scaffold \
  "Host=localhost;Port=5433;Database=kb_spms;Username=postgres;Password=postgres" \
  Npgsql.EntityFrameworkCore.PostgreSQL \
  --project KB.SPMS.Service \
  --startup-project KB.SPMS.API \
  --context SpmsDbContext \
  --context-dir Data \
  --output-dir Data/Entities \
  --use-database-names \
  --no-onconfiguring \
  --force
```

Optional: scaffold selected tables only by adding repeated `--table <table_name>`.
Generated files location (inside service project):

- `KB.SPMS.Service/Data/SpmsDbContext.cs`
- `KB.SPMS.Service/Data/Entities/*`

If you previously saw the warning about expression index
`uq_inventory_balances_material_storage_bin`, apply:

```bash
docker exec -i kb-spms-postgres psql -U postgres -d kb_spms \
  -v ON_ERROR_STOP=1 \
  < database/postgresql/002_fix_inventory_balances_unique_index.sql
```

## SAP Write-Through (Direct Post)

Endpoints:

- `POST /api/v1.0/material-requisitions/{mrNo}/post`
- `POST /api/v1.0/goods-receipts/{grNo}/post`
- `POST /api/v1.0/transfers/{transferNo}/post`

Headers:

- `Authorization: Bearer <token>`
- `X-Idempotency-Key: <unique-key>`

Body:

```json
{
  "remarks": "post by spare parts team"
}
```

Behavior:

- API calls SAP directly first (write-through).
- Success: updates local document to `POSTED`, stores SAP document number, and writes local movement/update state.
- SAP business error: returns 4xx and stores failed sync job.
- SAP timeout/unknown: returns `202 Accepted` with `PENDING_VERIFY` and stores retry job.

SAP path config keys (optional override):

- `SapWriteThrough:MaterialRequisitionPostPath`
- `SapWriteThrough:GoodsReceiptPostPath`
- `SapWriteThrough:TransferPostPath`

## OpenAPI Contract

- File: `openapi/spms-v1.yaml`
- OpenAPI version: `3.0.3`
- Scope: full v1 endpoint catalog with role annotation via `x-roles`

## Endpoint Scaffold Status

- `System health`, `Material Requisition post`, and core read/write business endpoints are implemented in
  `KB.SPMS.API/Controllers/v1/ScaffoldedEndpointsController.cs`.
- Remaining `501 Not Implemented` endpoints are currently:
  - `POST /api/v1.0/bins/qr/export`
  - `GET /api/v1.0/goods-receipts/export`
  - `GET /api/v1.0/material-requisitions/export`
  - `POST /api/v1.0/materials/pictures/bulk`
  - `GET /api/v1.0/materials/pictures/upload-result/{jobId}`
  - `POST /api/v1.0/materials/qr/export`
  - `GET /api/v1.0/transfers/export`
