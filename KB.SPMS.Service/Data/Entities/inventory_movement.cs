using System;
using System.Collections.Generic;

namespace KB.SPMS.Service.Data.Entities;

public partial class inventory_movement
{
    public long id { get; set; }

    public string movement_type { get; set; } = null!;

    public string reference_type { get; set; } = null!;

    public long reference_id { get; set; }

    public long material_id { get; set; }

    public long? from_storage_location_id { get; set; }

    public long? from_bin_id { get; set; }

    public long? to_storage_location_id { get; set; }

    public long? to_bin_id { get; set; }

    public decimal quantity { get; set; }

    public DateTime movement_at { get; set; }

    public long? performed_by_user_id { get; set; }

    public string? note { get; set; }

    public virtual bin? from_bin { get; set; }

    public virtual storage_location? from_storage_location { get; set; }

    public virtual material material { get; set; } = null!;

    public virtual app_user? performed_by_user { get; set; }

    public virtual bin? to_bin { get; set; }

    public virtual storage_location? to_storage_location { get; set; }
}
