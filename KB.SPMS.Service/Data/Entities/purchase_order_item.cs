using System;
using System.Collections.Generic;

namespace KB.SPMS.Service.Data.Entities;

public partial class purchase_order_item
{
    public long id { get; set; }

    public long purchase_order_id { get; set; }

    public int line_no { get; set; }

    public long? material_id { get; set; }

    public string? material_code { get; set; }

    public string? short_name { get; set; }

    public string? uom { get; set; }

    public decimal order_qty { get; set; }

    public decimal outstanding_qty { get; set; }

    public DateOnly? delivery_date { get; set; }

    public DateTime created_at { get; set; }

    public DateTime updated_at { get; set; }

    public virtual material? material { get; set; }

    public virtual purchase_order purchase_order { get; set; } = null!;
}
