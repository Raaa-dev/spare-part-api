using System;
using System.Collections.Generic;

namespace KB.SPMS.Service.Data.Entities;

public partial class bin
{
    public long id { get; set; }

    public long storage_location_id { get; set; }

    public string code { get; set; } = null!;

    public bool is_active { get; set; }

    public DateTime created_at { get; set; }

    public DateTime updated_at { get; set; }

    public virtual ICollection<inventory_balance> inventory_balances { get; set; } = new List<inventory_balance>();

    public virtual ICollection<inventory_movement> inventory_movementfrom_bins { get; set; } = new List<inventory_movement>();

    public virtual ICollection<inventory_movement> inventory_movementto_bins { get; set; } = new List<inventory_movement>();

    public virtual ICollection<material_default_bin> material_default_bins { get; set; } = new List<material_default_bin>();

    public virtual ICollection<material_requisition_item> material_requisition_itemexpected_bins { get; set; } = new List<material_requisition_item>();

    public virtual ICollection<material_requisition_item> material_requisition_itemscanned_bins { get; set; } = new List<material_requisition_item>();

    public virtual storage_location storage_location { get; set; } = null!;

    public virtual ICollection<storage_transfer_item> storage_transfer_itemexpected_target_bins { get; set; } = new List<storage_transfer_item>();

    public virtual ICollection<storage_transfer_item> storage_transfer_itemscanned_target_bins { get; set; } = new List<storage_transfer_item>();

    public virtual ICollection<storage_transfer_item> storage_transfer_itemsource_bins { get; set; } = new List<storage_transfer_item>();
}
