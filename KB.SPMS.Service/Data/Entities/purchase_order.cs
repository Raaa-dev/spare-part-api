using System;
using System.Collections.Generic;

namespace KB.SPMS.Service.Data.Entities;

public partial class purchase_order
{
    public long id { get; set; }

    public string po_number { get; set; } = null!;

    public string source_type { get; set; } = null!;

    public string? supplier_code { get; set; }

    public string? supplier_name { get; set; }

    public long? plant_id { get; set; }

    public DateOnly? delivery_date { get; set; }

    public string status { get; set; } = null!;

    public DateTime created_at { get; set; }

    public DateTime updated_at { get; set; }

    public virtual ICollection<goods_receipt> goods_receipts { get; set; } = new List<goods_receipt>();

    public virtual plant? plant { get; set; }

    public virtual ICollection<purchase_order_item> purchase_order_items { get; set; } = new List<purchase_order_item>();
}
