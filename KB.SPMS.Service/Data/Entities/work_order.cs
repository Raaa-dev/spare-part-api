using System;
using System.Collections.Generic;

namespace KB.SPMS.Service.Data.Entities;

public partial class work_order
{
    public long id { get; set; }

    public string sap_work_order_no { get; set; } = null!;

    public string? description { get; set; }

    public string? work_order_type { get; set; }

    public string? sort_field { get; set; }

    public string? cost_center_code { get; set; }

    public string? cost_center_desc { get; set; }

    public string? notification_no { get; set; }

    public string status { get; set; } = null!;

    public DateOnly? created_date { get; set; }

    public DateOnly? closed_date { get; set; }

    public DateTime created_at { get; set; }

    public DateTime updated_at { get; set; }

    public virtual ICollection<material_requisition> material_requisitions { get; set; } = new List<material_requisition>();

    public virtual ICollection<work_order_item> work_order_items { get; set; } = new List<work_order_item>();
}
