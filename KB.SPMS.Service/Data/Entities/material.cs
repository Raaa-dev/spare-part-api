using System;
using System.Collections.Generic;

namespace KB.SPMS.Service.Data.Entities;

public partial class material
{
    public long id { get; set; }

    public string code { get; set; } = null!;

    public string short_name { get; set; } = null!;

    public string? description { get; set; }

    public string uom { get; set; } = null!;

    public decimal? unit_price { get; set; }

    public string? image_url { get; set; }

    public bool is_active { get; set; }

    public DateTime created_at { get; set; }

    public DateTime updated_at { get; set; }

    public virtual ICollection<goods_receipt_item> goods_receipt_items { get; set; } = new List<goods_receipt_item>();

    public virtual ICollection<inventory_balance> inventory_balances { get; set; } = new List<inventory_balance>();

    public virtual ICollection<inventory_movement> inventory_movements { get; set; } = new List<inventory_movement>();

    public virtual ICollection<material_default_bin> material_default_bins { get; set; } = new List<material_default_bin>();

    public virtual ICollection<material_requisition_item> material_requisition_items { get; set; } = new List<material_requisition_item>();

    public virtual ICollection<purchase_order_item> purchase_order_items { get; set; } = new List<purchase_order_item>();

    public virtual ICollection<storage_transfer_item> storage_transfer_items { get; set; } = new List<storage_transfer_item>();

    public virtual ICollection<work_order_item> work_order_items { get; set; } = new List<work_order_item>();
}
