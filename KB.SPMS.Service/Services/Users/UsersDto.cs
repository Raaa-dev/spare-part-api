namespace KB.SPMS.Service.Users;

public class ListUsersRequest
{
    public int? Page { get; set; }

    public int? PageSize { get; set; }

    public string? Search { get; set; }
}

public class CreateUserRequest
{
    public string ExternalUserId { get; set; } = string.Empty;

    public string Username { get; set; } = string.Empty;

    public string DisplayName { get; set; } = string.Empty;

    public string? Email { get; set; }

    public long? SupervisorUserId { get; set; }

    public List<string> Roles { get; set; } = [];
}

public class GetUserByIdRequest
{
    public long UserId { get; set; }
}

public class UpdateUserRequest
{
    public long UserId { get; set; }

    public string ExternalUserId { get; set; } = string.Empty;

    public string Username { get; set; } = string.Empty;

    public string DisplayName { get; set; } = string.Empty;

    public string? Email { get; set; }

    public long? SupervisorUserId { get; set; }

    public List<string> Roles { get; set; } = [];
}

public class AssignUserRolesRequest
{
    public long UserId { get; set; }

    public List<string> Roles { get; set; } = [];
}

public class UpdateUserStatusRequest
{
    public long UserId { get; set; }

    public bool IsActive { get; set; }
}

public class AssignUserSupervisorRequest
{
    public long UserId { get; set; }

    public long? SupervisorUserId { get; set; }
}
