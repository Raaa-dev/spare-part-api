namespace KB.SPMS.Service.Security;

public static class AppRoles
{
    public const string Administrator = "Administrator";
    public const string SparePartsTeam = "Spare Parts Team";
    public const string Engineer = "Engineer";
    public const string EngineerSupervisor = "Engineer Supervisor";

    public static readonly string[] AdminOrSparePartsTeam =
    [
        Administrator,
        SparePartsTeam
    ];

    public static readonly string[] AdminSparePartsOrEngineer =
    [
        Administrator,
        SparePartsTeam,
        Engineer
    ];

    public static readonly string[] AdminOrEngineer =
    [
        Administrator,
        Engineer
    ];

    public static readonly string[] All =
    [
        Administrator,
        SparePartsTeam,
        Engineer,
        EngineerSupervisor
    ];
}
