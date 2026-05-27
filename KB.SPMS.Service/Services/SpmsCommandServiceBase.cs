using System.Text;
using System.Text.Json;
using KB.SPMS.Service.Commons;
using KB.SPMS.Service.Data;
using KB.SPMS.Service.Data.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace KB.SPMS.Service;

public abstract class SpmsCommandServiceBase<TRequest> : BaseCommandService<ActionResult, TRequest>
{
    protected readonly SpmsDbContext _db;

    protected SpmsCommandServiceBase(
        SpmsDbContext db,
        IServiceProvider serviceProvider)
        : base(serviceProvider)
    {
        _db = db;
    }

    protected static BaseDataResponse<T> Success<T>(T data, string message = "Success")
    {
        return new BaseDataResponse<T>
        {
            Success = true,
            Message = message,
            Data = data
        };
    }

    protected static BasePagedResponse<T> Paged<T>(IReadOnlyList<T> data, long total, int page, int pageSize)
    {
        return new BasePagedResponse<T>
        {
            Success = true,
            Message = "Success",
            Data = data,
            Total = total,
            Page = page,
            PageSize = pageSize
        };
    }

    protected static BaseResponse Failure(string message)
    {
        return new BaseResponse
        {
            Success = false,
            Message = message
        };
    }

    protected static (int Page, int PageSize, int Skip) NormalizePaging(int? page, int? pageSize)
    {
        var safePage = page.GetValueOrDefault(1);
        if (safePage <= 0)
        {
            safePage = 1;
        }

        var safePageSize = pageSize.GetValueOrDefault(20);
        if (safePageSize <= 0)
        {
            safePageSize = 20;
        }

        if (safePageSize > 200)
        {
            safePageSize = 200;
        }

        return (safePage, safePageSize, (safePage - 1) * safePageSize);
    }

    protected static string BuildLikePattern(string rawValue)
    {
        return $"%{rawValue.Trim()}%";
    }

    protected async Task<object?> BuildMaterialInventoryDataAsync(string materialCode)
    {
        var material = await _db.materials
            .AsNoTracking()
            .Where(item => item.code == materialCode)
            .Select(item => new
            {
                Id = item.id,
                Code = item.code,
                ShortName = item.short_name,
                Description = item.description,
                Uom = item.uom,
                UnitPrice = item.unit_price,
                ImageUrl = item.image_url,
                IsActive = item.is_active,
                UpdatedAt = item.updated_at
            })
            .FirstOrDefaultAsync();

        if (material is null)
        {
            return null;
        }

        var stock = await _db.inventory_balances
            .AsNoTracking()
            .Where(balance => balance.material_id == material.Id)
            .OrderBy(balance => balance.storage_location.code)
            .ThenBy(balance => balance.bin != null ? balance.bin.code : "")
            .Select(balance => new
            {
                StorageLocationId = balance.storage_location_id,
                StorageCode = balance.storage_location.code,
                StorageName = balance.storage_location.name,
                BinId = balance.bin_id,
                BinCode = balance.bin != null ? balance.bin.code : null,
                Quantity = balance.quantity,
                LastMovementAt = balance.last_movement_at,
                UpdatedAt = balance.updated_at
            })
            .ToListAsync();

        var movements = await _db.inventory_movements
            .AsNoTracking()
            .Where(movement => movement.material_id == material.Id)
            .OrderByDescending(movement => movement.movement_at)
            .Take(30)
            .Select(movement => new
            {
                Id = movement.id,
                MovementType = movement.movement_type,
                ReferenceType = movement.reference_type,
                ReferenceId = movement.reference_id,
                Quantity = movement.quantity,
                FromStorageCode = movement.from_storage_location != null ? movement.from_storage_location.code : null,
                FromBinCode = movement.from_bin != null ? movement.from_bin.code : null,
                ToStorageCode = movement.to_storage_location != null ? movement.to_storage_location.code : null,
                ToBinCode = movement.to_bin != null ? movement.to_bin.code : null,
                MovementAt = movement.movement_at,
                Note = movement.note
            })
            .ToListAsync();

        var totalQty = stock.Sum(row => row.Quantity);

        return new
        {
            Material = material,
            TotalQuantity = totalQty,
            Stock = stock,
            RecentMovements = movements
        };
    }

    protected string? ResolveExternalUserId()
    {
        var principal = ResolvePrincipal();
        return principal.FindFirst("sub")?.Value
               ?? principal.FindFirst("uid")?.Value
               ?? principal.FindFirst("user_id")?.Value
               ?? principal.FindFirst("oid")?.Value;
    }

    protected string? ResolveUsername()
    {
        var principal = ResolvePrincipal();
        return principal.FindFirst("preferred_username")?.Value
               ?? principal.FindFirst("username")?.Value
               ?? principal.FindFirst("upn")?.Value
               ?? principal.Identity?.Name;
    }

    protected string? ResolveDisplayName()
    {
        var principal = ResolvePrincipal();
        return principal.FindFirst("name")?.Value
               ?? principal.FindFirst("preferred_username")?.Value
               ?? principal.Identity?.Name;
    }

    protected async Task<app_user?> FindCurrentUserAsync(bool track = false)
    {
        var externalUserId = ResolveExternalUserId();
        var username = ResolveUsername();

        if (string.IsNullOrWhiteSpace(externalUserId) && string.IsNullOrWhiteSpace(username))
        {
            return null;
        }

        var query = track ? _db.app_users : _db.app_users.AsNoTracking();

        return await query.FirstOrDefaultAsync(user =>
            (!string.IsNullOrWhiteSpace(externalUserId) && user.external_user_id == externalUserId)
            || (!string.IsNullOrWhiteSpace(username) && user.username == username));
    }

    protected async Task<long?> ResolveCurrentUserIdAsync()
    {
        var user = await FindCurrentUserAsync();
        return user?.id;
    }

    protected async Task<List<RolePayload>> GetUserRolesAsync(long userId)
    {
        return await _db.user_roles
            .AsNoTracking()
            .Where(userRole => userRole.user_id == userId)
            .OrderBy(userRole => userRole.role.name)
            .Select(userRole => new RolePayload(userRole.role.id, userRole.role.code, userRole.role.name))
            .ToListAsync();
    }

    protected async Task<List<PermissionPayload>> GetPermissionsForUserAsync(long userId)
    {
        var rows = await _db.user_roles
            .AsNoTracking()
            .Where(userRole => userRole.user_id == userId)
            .SelectMany(userRole => userRole.role.role_permissions)
            .Select(row => new PermissionPayload(
                row.permission.id,
                row.permission.code,
                row.permission.name,
                row.permission.module,
                row.permission.action))
            .ToListAsync();

        return rows
            .GroupBy(row => row.Code, StringComparer.OrdinalIgnoreCase)
            .Select(group => group.First())
            .OrderBy(row => row.Module)
            .ThenBy(row => row.Action)
            .ToList();
    }

    protected async Task<List<PermissionPayload>> GetPermissionsForRoleCodesAsync(IEnumerable<string> roleCodes)
    {
        var normalizedRoleCodes = roleCodes
            .Where(role => !string.IsNullOrWhiteSpace(role))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        if (normalizedRoleCodes.Length == 0)
        {
            return [];
        }

        var rows = await _db.role_permissions
            .AsNoTracking()
            .Where(row => normalizedRoleCodes.Contains(row.role.code))
            .Select(row => new PermissionPayload(
                row.permission.id,
                row.permission.code,
                row.permission.name,
                row.permission.module,
                row.permission.action))
            .ToListAsync();

        return rows
            .GroupBy(row => row.Code, StringComparer.OrdinalIgnoreCase)
            .Select(group => group.First())
            .OrderBy(row => row.Module)
            .ThenBy(row => row.Action)
            .ToList();
    }

    protected async Task<List<role>> ResolveRolesAsync(IReadOnlyCollection<string> roleInputs)
    {
        if (roleInputs.Count == 0)
        {
            return [];
        }

        return await _db.roles
            .AsNoTracking()
            .Where(role =>
                roleInputs.Contains(role.code) ||
                roleInputs.Contains(role.name))
            .ToListAsync();
    }

    protected static List<string> NormalizeRoleInputs(IEnumerable<string>? roles)
    {
        return (roles ?? [])
            .Where(role => !string.IsNullOrWhiteSpace(role))
            .Select(role => role.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    protected static IReadOnlyList<string> ResolveRoleClaims(ClaimsPrincipal principal)
    {
        var rawRoles = principal.FindAll("roles").Select(claim => claim.Value)
            .Concat(principal.FindAll("role").Select(claim => claim.Value))
            .Concat(principal.FindAll(ClaimTypes.Role).Select(claim => claim.Value));

        return rawRoles
            .Where(value => !string.IsNullOrWhiteSpace(value))
            .SelectMany(value => value.Contains(',')
                ? value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                : [value.Trim()])
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(value => value)
            .ToList();
    }

    protected async Task<sap_sync_job> EnqueueSapSyncJobAsync(
        string jobType,
        string direction,
        string entityType,
        long? entityId,
        string? requestPayload,
        string status = "PENDING",
        string? errorMessage = null)
    {
        var row = new sap_sync_job
        {
            job_type = jobType,
            direction = direction,
            entity_type = entityType,
            entity_id = entityId,
            status = status,
            request_payload = requestPayload,
            response_payload = null,
            error_message = errorMessage,
            retry_count = 0,
            next_retry_at = null,
            created_at = DateTime.UtcNow,
            updated_at = DateTime.UtcNow
        };

        _db.sap_sync_jobs.Add(row);
        await _db.SaveChangesAsync();

        return row;
    }

    protected async Task<string> GenerateUniqueDocumentNoAsync(
        string prefix,
        Func<string, Task<bool>> existsAsync,
        int maxAttempt = 20)
    {
        for (var attempt = 0; attempt < maxAttempt; attempt++)
        {
            var candidate = $"{prefix}{DateTime.UtcNow:yyMMddHHmmss}{Random.Shared.Next(100, 1000)}";
            if (!await existsAsync(candidate))
            {
                return candidate;
            }
        }

        return $"{prefix}{Guid.NewGuid():N}".ToUpperInvariant()[..24];
    }

    protected async Task UpdateSapSyncJobStateAsync(
        long jobId,
        string status,
        string? errorMessage,
        string? responsePayloadRaw,
        bool incrementRetry = false,
        DateTime? nextRetryAtUtc = null)
    {
        var job = await _db.sap_sync_jobs.FirstOrDefaultAsync(item => item.id == jobId);
        if (job is null)
        {
            return;
        }

        job.status = status;
        job.error_message = errorMessage;
        job.response_payload = NormalizeJsonPayload(responsePayloadRaw);
        job.updated_at = DateTime.UtcNow;
        job.next_retry_at = nextRetryAtUtc;

        if (incrementRetry)
        {
            job.retry_count += 1;
        }

        await _db.SaveChangesAsync();
    }

    protected async Task ApplyInventoryDeltaAsync(
        long materialId,
        long storageLocationId,
        long? binId,
        decimal deltaQty,
        DateTime movementAt)
    {
        var balance = await _db.inventory_balances.FirstOrDefaultAsync(item =>
            item.material_id == materialId &&
            item.storage_location_id == storageLocationId &&
            item.bin_id == binId);

        if (balance is null)
        {
            if (deltaQty < 0)
            {
                throw new InvalidOperationException(
                    $"Insufficient stock for material {materialId} at storage {storageLocationId}.");
            }

            _db.inventory_balances.Add(new inventory_balance
            {
                material_id = materialId,
                storage_location_id = storageLocationId,
                bin_id = binId,
                quantity = deltaQty,
                last_movement_at = movementAt,
                updated_at = movementAt
            });

            return;
        }

        var nextQty = balance.quantity + deltaQty;
        if (nextQty < 0)
        {
            throw new InvalidOperationException(
                $"Insufficient stock for material {materialId} at storage {storageLocationId}.");
        }

        balance.quantity = nextQty;
        balance.last_movement_at = movementAt;
        balance.updated_at = movementAt;
    }

    protected static bool IsPendingSapJobStatus(string status)
    {
        return string.Equals(status, "PENDING", StringComparison.OrdinalIgnoreCase)
               || string.Equals(status, "PROCESSING", StringComparison.OrdinalIgnoreCase)
               || string.Equals(status, "RETRY", StringComparison.OrdinalIgnoreCase);
    }

    protected static string SerializeJson(object value)
    {
        return JsonSerializer.Serialize(value);
    }

    protected static string? NormalizeJsonPayload(string? rawPayload)
    {
        if (string.IsNullOrWhiteSpace(rawPayload))
        {
            return null;
        }

        var trimmed = rawPayload.Trim();
        try
        {
            using var _ = JsonDocument.Parse(trimmed);
            return trimmed;
        }
        catch (JsonException)
        {
            return JsonSerializer.Serialize(new { raw = trimmed });
        }
    }

    protected static object? TryDeserializeObject(string rawPayload)
    {
        try
        {
            return JsonSerializer.Deserialize<object>(rawPayload);
        }
        catch (JsonException)
        {
            return rawPayload;
        }
    }

    protected static string BuildCsv(IEnumerable<string> headers, IEnumerable<IEnumerable<string?>> rows)
    {
        var builder = new StringBuilder();
        builder.AppendLine(string.Join(",", headers.Select(EscapeCsvCell)));

        foreach (var row in rows)
        {
            builder.AppendLine(string.Join(",", row.Select(EscapeCsvCell)));
        }

        return builder.ToString();
    }

    protected static byte[] BuildSimplePdf(string title, IEnumerable<string> lines)
    {
        var textLines = new List<string>
        {
            title,
            $"Generated UTC: {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}"
        };
        textLines.AddRange(lines);

        var contentBuilder = new StringBuilder();
        contentBuilder.AppendLine("BT");
        contentBuilder.AppendLine("/F1 10 Tf");
        contentBuilder.AppendLine("50 800 Td");

        var maxLines = 55;
        var rendered = 0;
        foreach (var line in textLines)
        {
            if (rendered >= maxLines)
            {
                break;
            }

            if (rendered > 0)
            {
                contentBuilder.AppendLine("0 -14 Td");
            }

            contentBuilder.AppendLine($"({EscapePdfText(line)}) Tj");
            rendered++;
        }

        contentBuilder.AppendLine("ET");
        var contentStream = contentBuilder.ToString();

        var objects = new List<string>
        {
            "<< /Type /Catalog /Pages 2 0 R >>",
            "<< /Type /Pages /Count 1 /Kids [3 0 R] >>",
            "<< /Type /Page /Parent 2 0 R /MediaBox [0 0 595 842] /Resources << /Font << /F1 4 0 R >> >> /Contents 5 0 R >>",
            "<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica >>",
            $"<< /Length {Encoding.ASCII.GetByteCount(contentStream)} >>\nstream\n{contentStream}endstream"
        };

        using var stream = new MemoryStream();
        void WriteAscii(string value)
        {
            var bytes = Encoding.ASCII.GetBytes(value);
            stream.Write(bytes, 0, bytes.Length);
        }

        WriteAscii("%PDF-1.4\n");

        var offsets = new List<long>();
        for (var i = 0; i < objects.Count; i++)
        {
            offsets.Add(stream.Position);
            WriteAscii($"{i + 1} 0 obj\n{objects[i]}\nendobj\n");
        }

        var xrefOffset = stream.Position;
        WriteAscii($"xref\n0 {objects.Count + 1}\n");
        WriteAscii("0000000000 65535 f \n");
        foreach (var offset in offsets)
        {
            WriteAscii($"{offset:0000000000} 00000 n \n");
        }

        WriteAscii($"trailer\n<< /Size {objects.Count + 1} /Root 1 0 R >>\n");
        WriteAscii($"startxref\n{xrefOffset}\n%%EOF");

        return stream.ToArray();
    }

    private static string EscapePdfText(string value)
    {
        return value
            .Replace("\\", "\\\\", StringComparison.Ordinal)
            .Replace("(", "\\(", StringComparison.Ordinal)
            .Replace(")", "\\)", StringComparison.Ordinal);
    }

    private static string EscapeCsvCell(string? value)
    {
        if (value is null)
        {
            return string.Empty;
        }

        var needsQuote = value.Contains(',') || value.Contains('"') || value.Contains('\n') || value.Contains('\r');
        if (!needsQuote)
        {
            return value;
        }

        return $"\"{value.Replace("\"", "\"\"")}\"";
    }

    protected ClaimsPrincipal CurrentPrincipal()
    {
        return ResolvePrincipal();
    }

    private ClaimsPrincipal ResolvePrincipal()
    {
        var accessor = ServiceProvider.GetService(typeof(IHttpContextAccessor)) as IHttpContextAccessor;
        return accessor?.HttpContext?.User ?? new ClaimsPrincipal(new ClaimsIdentity());
    }

    protected sealed record RolePayload(long Id, string Code, string Name);

    protected sealed record PermissionPayload(long Id, string Code, string Name, string Module, string Action);
}
