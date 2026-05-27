using KB.SPMS.Service.Data;
using KB.SPMS.Service.Data.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.SPMS.Service.Users;

public class ListUsersService : SpmsCommandServiceBase<ListUsersRequest>
{
    public ListUsersService(SpmsDbContext db, IServiceProvider serviceProvider) : base(db, serviceProvider) { }

    protected override async Task<ActionResult> ExecuteAsync(ListUsersRequest request)
    {
        var (safePage, safePageSize, skip) = NormalizePaging(request.Page, request.PageSize);
        var query = _db.app_users.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var pattern = BuildLikePattern(request.Search);
            query = query.Where(user =>
                EF.Functions.ILike(user.username, pattern)
                || EF.Functions.ILike(user.display_name, pattern)
                || (user.email != null && EF.Functions.ILike(user.email, pattern))
                || EF.Functions.ILike(user.external_user_id, pattern));
        }

        var total = await query.LongCountAsync();

        var users = await query
            .OrderBy(user => user.username)
            .Skip(skip)
            .Take(safePageSize)
            .Select(user => new
            {
                Id = user.id,
                ExternalUserId = user.external_user_id,
                Username = user.username,
                DisplayName = user.display_name,
                Email = user.email,
                SupervisorUserId = user.supervisor_user_id,
                IsActive = user.is_active,
                CreatedAt = user.created_at,
                UpdatedAt = user.updated_at
            })
            .ToListAsync();

        var userIds = users.Select(user => user.Id).ToArray();

        var roleRows = await _db.user_roles
            .AsNoTracking()
            .Where(userRole => userIds.Contains(userRole.user_id))
            .OrderBy(userRole => userRole.role.name)
            .Select(userRole => new
            {
                UserId = userRole.user_id,
                RoleId = userRole.role_id,
                RoleCode = userRole.role.code,
                RoleName = userRole.role.name
            })
            .ToListAsync();

        var rolesByUser = roleRows
            .GroupBy(row => row.UserId)
            .ToDictionary(
                group => group.Key,
                group => group.Select(row => new { Id = row.RoleId, Code = row.RoleCode, Name = row.RoleName }).ToList());

        var rows = users
            .Select(user => new
            {
                user.Id,
                user.ExternalUserId,
                user.Username,
                user.DisplayName,
                user.Email,
                user.SupervisorUserId,
                user.IsActive,
                user.CreatedAt,
                user.UpdatedAt,
                Roles = rolesByUser.GetValueOrDefault(user.Id, [])
            })
            .ToList();

        return new OkObjectResult(Paged(rows.Select(item => (object)item).ToList(), total, safePage, safePageSize));
    }
}

public class CreateUserService : SpmsCommandServiceBase<CreateUserRequest>
{
    public CreateUserService(SpmsDbContext db, IServiceProvider serviceProvider) : base(db, serviceProvider) { }

    protected override async Task<ActionResult> ExecuteAsync(CreateUserRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.ExternalUserId) ||
            string.IsNullOrWhiteSpace(request.Username) ||
            string.IsNullOrWhiteSpace(request.DisplayName))
        {
            return new BadRequestObjectResult(Failure("externalUserId, username, and displayName are required."));
        }

        var normalizedRoles = NormalizeRoleInputs(request.Roles);
        if (normalizedRoles.Count == 0)
        {
            return new BadRequestObjectResult(Failure("At least one role is required."));
        }

        var roleEntities = await ResolveRolesAsync(normalizedRoles);
        if (roleEntities.Count != normalizedRoles.Count)
        {
            var found = roleEntities.Select(role => role.code).ToHashSet(StringComparer.OrdinalIgnoreCase);
            var missing = normalizedRoles.Where(role => !found.Contains(role)).ToArray();
            return new BadRequestObjectResult(Failure($"Unknown role(s): {string.Join(", ", missing)}"));
        }

        if (await _db.app_users.AsNoTracking().AnyAsync(item => item.external_user_id == request.ExternalUserId.Trim()))
        {
            return new ConflictObjectResult(Failure($"externalUserId '{request.ExternalUserId}' already exists."));
        }

        if (await _db.app_users.AsNoTracking().AnyAsync(item => item.username == request.Username.Trim()))
        {
            return new ConflictObjectResult(Failure($"username '{request.Username}' already exists."));
        }

        long? supervisorUserId = null;
        if (request.SupervisorUserId.HasValue)
        {
            supervisorUserId = await _db.app_users
                .AsNoTracking()
                .Where(item => item.id == request.SupervisorUserId.Value)
                .Select(item => (long?)item.id)
                .FirstOrDefaultAsync();

            if (!supervisorUserId.HasValue)
            {
                return new BadRequestObjectResult(Failure($"supervisorUserId '{request.SupervisorUserId}' was not found."));
            }
        }

        var currentUserId = await ResolveCurrentUserIdAsync();
        var now = DateTime.UtcNow;
        var user = new app_user
        {
            external_user_id = request.ExternalUserId.Trim(),
            username = request.Username.Trim(),
            display_name = request.DisplayName.Trim(),
            email = request.Email?.Trim(),
            supervisor_user_id = supervisorUserId,
            is_active = true,
            created_at = now,
            updated_at = now
        };

        _db.app_users.Add(user);
        await _db.SaveChangesAsync();

        foreach (var role in roleEntities)
        {
            _db.user_roles.Add(new user_role
            {
                user_id = user.id,
                role_id = role.id,
                assigned_by_user_id = currentUserId,
                assigned_at = now
            });
        }

        await _db.SaveChangesAsync();

        return new ObjectResult(Success(new
        {
            user.id,
            user.external_user_id,
            user.username,
            user.display_name,
            user.email,
            user.supervisor_user_id,
            user.is_active,
            Roles = roleEntities.Select(role => new { role.id, role.code, role.name })
        }, "User created."))
        {
            StatusCode = StatusCodes.Status201Created
        };
    }
}

public class GetUserByIdService : SpmsCommandServiceBase<GetUserByIdRequest>
{
    public GetUserByIdService(SpmsDbContext db, IServiceProvider serviceProvider) : base(db, serviceProvider) { }

    protected override async Task<ActionResult> ExecuteAsync(GetUserByIdRequest request)
    {
        var user = await _db.app_users
            .AsNoTracking()
            .Where(item => item.id == request.UserId)
            .Select(item => new
            {
                Id = item.id,
                ExternalUserId = item.external_user_id,
                Username = item.username,
                DisplayName = item.display_name,
                Email = item.email,
                SupervisorUserId = item.supervisor_user_id,
                SupervisorUsername = item.supervisor_user != null ? item.supervisor_user.username : null,
                IsActive = item.is_active,
                CreatedAt = item.created_at,
                UpdatedAt = item.updated_at
            })
            .FirstOrDefaultAsync();

        if (user is null)
        {
            return new NotFoundObjectResult(Failure($"User '{request.UserId}' was not found."));
        }

        var roles = await _db.user_roles
            .AsNoTracking()
            .Where(userRole => userRole.user_id == request.UserId)
            .OrderBy(userRole => userRole.role.name)
            .Select(userRole => new
            {
                Id = userRole.role_id,
                Code = userRole.role.code,
                Name = userRole.role.name,
                AssignedAt = userRole.assigned_at,
                AssignedByUserId = userRole.assigned_by_user_id
            })
            .ToListAsync();

        return new OkObjectResult(Success(new
        {
            User = user,
            Roles = roles
        }));
    }
}

public class UpdateUserService : SpmsCommandServiceBase<UpdateUserRequest>
{
    public UpdateUserService(SpmsDbContext db, IServiceProvider serviceProvider) : base(db, serviceProvider) { }

    protected override async Task<ActionResult> ExecuteAsync(UpdateUserRequest request)
    {
        var user = await _db.app_users.FirstOrDefaultAsync(item => item.id == request.UserId);
        if (user is null)
        {
            return new NotFoundObjectResult(Failure($"User '{request.UserId}' was not found."));
        }

        if (string.IsNullOrWhiteSpace(request.ExternalUserId) ||
            string.IsNullOrWhiteSpace(request.Username) ||
            string.IsNullOrWhiteSpace(request.DisplayName))
        {
            return new BadRequestObjectResult(Failure("externalUserId, username, and displayName are required."));
        }

        var normalizedRoles = NormalizeRoleInputs(request.Roles);
        if (normalizedRoles.Count == 0)
        {
            return new BadRequestObjectResult(Failure("At least one role is required."));
        }

        var roleEntities = await ResolveRolesAsync(normalizedRoles);
        if (roleEntities.Count != normalizedRoles.Count)
        {
            var found = roleEntities.Select(role => role.code).ToHashSet(StringComparer.OrdinalIgnoreCase);
            var missing = normalizedRoles.Where(role => !found.Contains(role)).ToArray();
            return new BadRequestObjectResult(Failure($"Unknown role(s): {string.Join(", ", missing)}"));
        }

        var externalUserId = request.ExternalUserId.Trim();
        if (await _db.app_users
                .AsNoTracking()
                .AnyAsync(item => item.id != request.UserId && item.external_user_id == externalUserId))
        {
            return new ConflictObjectResult(Failure($"externalUserId '{request.ExternalUserId}' already exists."));
        }

        var username = request.Username.Trim();
        if (await _db.app_users
                .AsNoTracking()
                .AnyAsync(item => item.id != request.UserId && item.username == username))
        {
            return new ConflictObjectResult(Failure($"username '{request.Username}' already exists."));
        }

        long? supervisorUserId = null;
        if (request.SupervisorUserId.HasValue)
        {
            if (request.SupervisorUserId.Value == request.UserId)
            {
                return new BadRequestObjectResult(Failure("A user cannot be their own supervisor."));
            }

            supervisorUserId = await _db.app_users
                .AsNoTracking()
                .Where(item => item.id == request.SupervisorUserId.Value)
                .Select(item => (long?)item.id)
                .FirstOrDefaultAsync();

            if (!supervisorUserId.HasValue)
            {
                return new BadRequestObjectResult(Failure($"supervisorUserId '{request.SupervisorUserId}' was not found."));
            }
        }

        user.external_user_id = externalUserId;
        user.username = username;
        user.display_name = request.DisplayName.Trim();
        user.email = request.Email?.Trim();
        user.supervisor_user_id = supervisorUserId;
        user.updated_at = DateTime.UtcNow;

        var currentUserId = await ResolveCurrentUserIdAsync();
        var now = DateTime.UtcNow;

        var existingRoles = await _db.user_roles
            .Where(item => item.user_id == request.UserId)
            .ToListAsync();
        _db.user_roles.RemoveRange(existingRoles);

        foreach (var role in roleEntities)
        {
            _db.user_roles.Add(new user_role
            {
                user_id = user.id,
                role_id = role.id,
                assigned_by_user_id = currentUserId,
                assigned_at = now
            });
        }

        await _db.SaveChangesAsync();

        return new OkObjectResult(Success(new
        {
            user.id,
            user.external_user_id,
            user.username,
            user.display_name,
            user.email,
            user.supervisor_user_id,
            user.is_active,
            Roles = roleEntities.Select(role => new { role.id, role.code, role.name })
        }, "User updated."));
    }
}

public class AssignUserRolesService : SpmsCommandServiceBase<AssignUserRolesRequest>
{
    public AssignUserRolesService(SpmsDbContext db, IServiceProvider serviceProvider) : base(db, serviceProvider) { }

    protected override async Task<ActionResult> ExecuteAsync(AssignUserRolesRequest request)
    {
        var userExists = await _db.app_users
            .AsNoTracking()
            .AnyAsync(item => item.id == request.UserId);

        if (!userExists)
        {
            return new NotFoundObjectResult(Failure($"User '{request.UserId}' was not found."));
        }

        var normalizedRoles = NormalizeRoleInputs(request.Roles);
        if (normalizedRoles.Count == 0)
        {
            return new BadRequestObjectResult(Failure("At least one role is required."));
        }

        var roleEntities = await ResolveRolesAsync(normalizedRoles);
        if (roleEntities.Count != normalizedRoles.Count)
        {
            var found = roleEntities.Select(role => role.code).ToHashSet(StringComparer.OrdinalIgnoreCase);
            var missing = normalizedRoles.Where(role => !found.Contains(role)).ToArray();
            return new BadRequestObjectResult(Failure($"Unknown role(s): {string.Join(", ", missing)}"));
        }

        var existingRoles = await _db.user_roles
            .Where(item => item.user_id == request.UserId)
            .ToListAsync();
        _db.user_roles.RemoveRange(existingRoles);

        var currentUserId = await ResolveCurrentUserIdAsync();
        var now = DateTime.UtcNow;
        foreach (var role in roleEntities)
        {
            _db.user_roles.Add(new user_role
            {
                user_id = request.UserId,
                role_id = role.id,
                assigned_by_user_id = currentUserId,
                assigned_at = now
            });
        }

        await _db.SaveChangesAsync();

        return new OkObjectResult(Success(new
        {
            UserId = request.UserId,
            Roles = roleEntities.Select(role => new { role.id, role.code, role.name })
        }, "User roles updated."));
    }
}

public class UpdateUserStatusService : SpmsCommandServiceBase<UpdateUserStatusRequest>
{
    public UpdateUserStatusService(SpmsDbContext db, IServiceProvider serviceProvider) : base(db, serviceProvider) { }

    protected override async Task<ActionResult> ExecuteAsync(UpdateUserStatusRequest request)
    {
        var user = await _db.app_users.FirstOrDefaultAsync(item => item.id == request.UserId);
        if (user is null)
        {
            return new NotFoundObjectResult(Failure($"User '{request.UserId}' was not found."));
        }

        user.is_active = request.IsActive;
        user.updated_at = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return new OkObjectResult(Success(new
        {
            user.id,
            user.username,
            user.is_active,
            user.updated_at
        }, "User status updated."));
    }
}

public class AssignUserSupervisorService : SpmsCommandServiceBase<AssignUserSupervisorRequest>
{
    public AssignUserSupervisorService(SpmsDbContext db, IServiceProvider serviceProvider) : base(db, serviceProvider) { }

    protected override async Task<ActionResult> ExecuteAsync(AssignUserSupervisorRequest request)
    {
        var user = await _db.app_users.FirstOrDefaultAsync(item => item.id == request.UserId);
        if (user is null)
        {
            return new NotFoundObjectResult(Failure($"User '{request.UserId}' was not found."));
        }

        if (request.SupervisorUserId.HasValue)
        {
            if (request.SupervisorUserId.Value == request.UserId)
            {
                return new BadRequestObjectResult(Failure("A user cannot be their own supervisor."));
            }

            var supervisorExists = await _db.app_users
                .AsNoTracking()
                .AnyAsync(item => item.id == request.SupervisorUserId.Value);

            if (!supervisorExists)
            {
                return new BadRequestObjectResult(Failure($"supervisorUserId '{request.SupervisorUserId}' was not found."));
            }
        }

        user.supervisor_user_id = request.SupervisorUserId;
        user.updated_at = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return new OkObjectResult(Success(new
        {
            user.id,
            user.username,
            user.supervisor_user_id,
            user.updated_at
        }, "User supervisor updated."));
    }
}
