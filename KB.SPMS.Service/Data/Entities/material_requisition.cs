using System;
using System.Collections.Generic;

namespace KB.SPMS.Service.Data.Entities;

public partial class material_requisition
{
    public long id { get; set; }

    public string mr_no { get; set; } = null!;

    public long work_order_id { get; set; }

    public string? gi_no { get; set; }

    public string status { get; set; } = null!;

    public string? equipment_desc { get; set; }

    public string? cost_center_desc { get; set; }

    public string? remarks { get; set; }

    public string? sap_gi_no { get; set; }

    public string? sap_response { get; set; }

    public long created_by_user_id { get; set; }

    public long? received_by_user_id { get; set; }

    public long? posted_by_user_id { get; set; }

    public DateTime created_at { get; set; }

    public DateTime? received_at { get; set; }

    public DateTime? posted_at { get; set; }

    public DateTime updated_at { get; set; }

    public virtual app_user created_by_user { get; set; } = null!;

    public virtual ICollection<material_requisition_item> material_requisition_items { get; set; } = new List<material_requisition_item>();

    public virtual app_user? posted_by_user { get; set; }

    public virtual app_user? received_by_user { get; set; }

    public virtual work_order work_order { get; set; } = null!;
}
