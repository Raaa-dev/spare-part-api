using System;
using System.Collections.Generic;

namespace KB.SPMS.Service.Data.Entities;

public partial class goods_receipt_item
{
    public long id { get; set; }

    public long goods_receipt_id { get; set; }

    public int line_no { get; set; }

    public long? material_id { get; set; }

    public string? material_code { get; set; }

    public string? short_name { get; set; }

    public string? uom { get; set; }

    public decimal? order_qty { get; set; }

    public decimal receiving_qty { get; set; }

    public DateTime created_at { get; set; }

    public DateTime updated_at { get; set; }

    public virtual goods_receipt goods_receipt { get; set; } = null!;

    public virtual material? material { get; set; }
}
