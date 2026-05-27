using System;
using System.Collections.Generic;

namespace KB.SPMS.Service.Data.Entities;

public partial class sap_sync_job
{
    public long id { get; set; }

    public string job_type { get; set; } = null!;

    public string direction { get; set; } = null!;

    public string entity_type { get; set; } = null!;

    public long? entity_id { get; set; }

    public string status { get; set; } = null!;

    public string? request_payload { get; set; }

    public string? response_payload { get; set; }

    public string? error_message { get; set; }

    public int retry_count { get; set; }

    public DateTime? next_retry_at { get; set; }

    public DateTime created_at { get; set; }

    public DateTime updated_at { get; set; }
}
