using System;
using System.Collections.Generic;

namespace KB.SPMS.Service.Data.Entities;

public partial class inventory_balance
{
    public long id { get; set; }

    public long material_id { get; set; }

    public long storage_location_id { get; set; }

    public long? bin_id { get; set; }

    public decimal quantity { get; set; }

    public DateTime? last_movement_at { get; set; }

    public DateTime updated_at { get; set; }

    public virtual bin? bin { get; set; }

    public virtual material material { get; set; } = null!;

    public virtual storage_location storage_location { get; set; } = null!;
}
