using System;
using System.Collections.Generic;

namespace KB.SPMS.Service.Data.Entities;

public partial class material_default_bin
{
    public long material_id { get; set; }

    public long bin_id { get; set; }

    public bool is_primary { get; set; }

    public DateTime created_at { get; set; }

    public virtual bin bin { get; set; } = null!;

    public virtual material material { get; set; } = null!;
}
