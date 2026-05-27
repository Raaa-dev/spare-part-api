using System;
using System.Collections.Generic;

namespace KB.SPMS.Service.Data.Entities;

public partial class notification
{
    public long id { get; set; }

    public long user_id { get; set; }

    public string channel { get; set; } = null!;

    public string title { get; set; } = null!;

    public string message { get; set; } = null!;

    public string? entity_type { get; set; }

    public long? entity_id { get; set; }

    public bool is_read { get; set; }

    public DateTime created_at { get; set; }

    public DateTime? read_at { get; set; }

    public virtual app_user user { get; set; } = null!;
}
