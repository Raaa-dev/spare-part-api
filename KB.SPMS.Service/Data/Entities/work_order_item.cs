using System;
using System.Collections.Generic;

namespace KB.SPMS.Service.Data.Entities;

public partial class work_order_item
{
    public long id { get; set; }

    public long work_order_id { get; set; }

    public int line_no { get; set; }

    public long? material_id { get; set; }

    public string? material_code { get; set; }

    public string? short_name { get; set; }

    public decimal reqmnt_qty { get; set; }

    public string uom { get; set; } = null!;

    public DateTime created_at { get; set; }

    public DateTime updated_at { get; set; }

    public virtual material? material { get; set; }

    public virtual work_order work_order { get; set; } = null!;
}
