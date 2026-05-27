# PostgreSQL Bootstrap

## 1) Apply schema

```bash
psql "postgresql://<user>:<password>@<host>:<port>/<database>" \
  -v ON_ERROR_STOP=1 \
  -f database/postgresql/001_init_spms_schema.sql
```

For existing databases already created from older script versions, apply incremental fix:

```bash
psql "postgresql://<user>:<password>@<host>:<port>/<database>" \
  -v ON_ERROR_STOP=1 \
  -f database/postgresql/002_fix_inventory_balances_unique_index.sql
```

## 2) Scaffold EF Core model (example)

Install packages (if not yet):

```bash
dotnet tool uninstall --global dotnet-ef
dotnet tool install --global dotnet-ef --version 9.0.10
dotnet add KB.SPMS.Service package Npgsql.EntityFrameworkCore.PostgreSQL --version 9.0.0
dotnet add KB.SPMS.Service package Microsoft.EntityFrameworkCore.Design --version 9.0.10
dotnet add KB.SPMS.Service package Npgsql --version 9.0.0
dotnet add KB.SPMS.API package Microsoft.EntityFrameworkCore.Design --version 9.0.10
```

Scaffold:

```bash
dotnet ef dbcontext scaffold \
  "Host=<host>;Port=<port>;Database=<database>;Username=<user>;Password=<password>" \
  Npgsql.EntityFrameworkCore.PostgreSQL \
  --project KB.SPMS.Service \
  --startup-project KB.SPMS.API \
  --context SpmsDbContext \
  --context-dir Data \
  --output-dir Data/Entities \
  --use-database-names \
  --no-onconfiguring
```

Optional: use selected tables only during first scaffold with repeated `--table <table_name>`.
Generated files location (inside service project):

- `KB.SPMS.Service/Data/SpmsDbContext.cs`
- `KB.SPMS.Service/Data/Entities/*`
