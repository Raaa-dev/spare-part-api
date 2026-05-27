using System;
using System.Collections.Generic;

namespace KB.SPMS.Service.Data.Entities;

public partial class role_permission
{
    public long role_id { get; set; }

    public long permission_id { get; set; }

    public DateTime granted_at { get; set; }

    public virtual permission permission { get; set; } = null!;

    public virtual role role { get; set; } = null!;
}
