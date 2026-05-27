using System;
using System.Collections.Generic;

namespace KB.SPMS.Service.Data.Entities;

public partial class audit_log
{
    public long id { get; set; }

    public long? user_id { get; set; }

    public string action { get; set; } = null!;

    public string entity_type { get; set; } = null!;

    public long? entity_id { get; set; }

    public string? old_data { get; set; }

    public string? new_data { get; set; }

    public DateTime created_at { get; set; }

    public virtual app_user? user { get; set; }
}
