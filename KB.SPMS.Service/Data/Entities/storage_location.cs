using System;
using System.Collections.Generic;

namespace KB.SPMS.Service.Data.Entities;

public partial class storage_location
{
    public long id { get; set; }

    public long plant_id { get; set; }

    public string code { get; set; } = null!;

    public string name { get; set; } = null!;

    public string location_type { get; set; } = null!;

    public bool is_active { get; set; }

    public DateTime created_at { get; set; }

    public DateTime updated_at { get; set; }

    public virtual ICollection<bin> bins { get; set; } = new List<bin>();

    public virtual ICollection<goods_receipt> goods_receipts { get; set; } = new List<goods_receipt>();

    public virtual ICollection<inventory_balance> inventory_balances { get; set; } = new List<inventory_balance>();

    public virtual ICollection<inventory_movement> inventory_movementfrom_storage_locations { get; set; } = new List<inventory_movement>();

    public virtual ICollection<inventory_movement> inventory_movementto_storage_locations { get; set; } = new List<inventory_movement>();

    public virtual ICollection<material_requisition_item> material_requisition_items { get; set; } = new List<material_requisition_item>();

    public virtual plant plant { get; set; } = null!;

    public virtual ICollection<storage_transfer> storage_transfersource_storage_locations { get; set; } = new List<storage_transfer>();

    public virtual ICollection<storage_transfer> storage_transfertarget_storage_locations { get; set; } = new List<storage_transfer>();
}
