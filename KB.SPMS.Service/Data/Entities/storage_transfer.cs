using System;
using System.Collections.Generic;

namespace KB.SPMS.Service.Data.Entities;

public partial class storage_transfer
{
    public long id { get; set; }

    public string transfer_no { get; set; } = null!;

    public string origin_type { get; set; } = null!;

    public long source_storage_location_id { get; set; }

    public long target_storage_location_id { get; set; }

    public string status { get; set; } = null!;

    public string? remarks { get; set; }

    public string? sap_transfer_no { get; set; }

    public string? sap_response { get; set; }

    public long created_by_user_id { get; set; }

    public long? posted_by_user_id { get; set; }

    public DateTime created_at { get; set; }

    public DateTime? posted_at { get; set; }

    public DateTime updated_at { get; set; }

    public virtual app_user created_by_user { get; set; } = null!;

    public virtual app_user? posted_by_user { get; set; }

    public virtual storage_location source_storage_location { get; set; } = null!;

    public virtual ICollection<storage_transfer_item> storage_transfer_items { get; set; } = new List<storage_transfer_item>();

    public virtual storage_location target_storage_location { get; set; } = null!;
}
