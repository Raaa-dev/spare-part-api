using KB.SPMS.Service.Commons;

namespace KB.SPMS.Service.SystemHealth;

public class SystemHealthRequest
{
}

public class SystemHealthResponseData
{
    public string ServiceName { get; set; } = string.Empty;

    public string Environment { get; set; } = string.Empty;

    public DateTimeOffset ServerTime { get; set; }
}

public class SystemHealthResponse : BaseResponse
{
    public SystemHealthResponseData? Data { get; set; }
}
