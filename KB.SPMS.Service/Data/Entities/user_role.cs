using System;
using System.Collections.Generic;

namespace KB.SPMS.Service.Data.Entities;

public partial class user_role
{
    public long user_id { get; set; }

    public long role_id { get; set; }

    public long? assigned_by_user_id { get; set; }

    public DateTime assigned_at { get; set; }

    public virtual app_user? assigned_by_user { get; set; }

    public virtual role role { get; set; } = null!;

    public virtual app_user user { get; set; } = null!;
}
