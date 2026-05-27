using System;
using System.Collections.Generic;

namespace KB.SPMS.Service.Data.Entities;

public partial class material_requisition_item
{
    public long id { get; set; }

    public long material_requisition_id { get; set; }

    public int line_no { get; set; }

    public long? material_id { get; set; }

    public string? material_code { get; set; }

    public string? short_name { get; set; }

    public string? uom { get; set; }

    public decimal reqmnt_qty { get; set; }

    public decimal? used_qty { get; set; }

    public long? source_storage_location_id { get; set; }

    public long? expected_bin_id { get; set; }

    public long? scanned_bin_id { get; set; }

    public string? scanned_bin_code { get; set; }

    public bool? is_bin_match { get; set; }

    public DateTime created_at { get; set; }

    public DateTime updated_at { get; set; }

    public virtual bin? expected_bin { get; set; }

    public virtual material? material { get; set; }

    public virtual material_requisition material_requisition { get; set; } = null!;

    public virtual bin? scanned_bin { get; set; }

    public virtual storage_location? source_storage_location { get; set; }
}
