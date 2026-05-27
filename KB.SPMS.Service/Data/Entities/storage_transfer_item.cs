using System;
using System.Collections.Generic;

namespace KB.SPMS.Service.Data.Entities;

public partial class storage_transfer_item
{
    public long id { get; set; }

    public long storage_transfer_id { get; set; }

    public int line_no { get; set; }

    public long? material_id { get; set; }

    public string? material_code { get; set; }

    public string? short_name { get; set; }

    public string? uom { get; set; }

    public long? source_bin_id { get; set; }

    public long? expected_target_bin_id { get; set; }

    public long? scanned_target_bin_id { get; set; }

    public string? scanned_target_bin_code { get; set; }

    public bool? is_bin_match { get; set; }

    public decimal transfer_qty { get; set; }

    public DateTime created_at { get; set; }

    public DateTime updated_at { get; set; }

    public virtual bin? expected_target_bin { get; set; }

    public virtual material? material { get; set; }

    public virtual bin? scanned_target_bin { get; set; }

    public virtual bin? source_bin { get; set; }

    public virtual storage_transfer storage_transfer { get; set; } = null!;
}
