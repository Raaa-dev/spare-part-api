using System;
using System.Collections.Generic;

namespace KB.SPMS.Service.Data.Entities;

public partial class app_user
{
    public long id { get; set; }

    public string external_user_id { get; set; } = null!;

    public string username { get; set; } = null!;

    public string display_name { get; set; } = null!;

    public string? email { get; set; }

    public long? supervisor_user_id { get; set; }

    public bool is_active { get; set; }

    public DateTime created_at { get; set; }

    public DateTime updated_at { get; set; }

    public virtual ICollection<app_user> Inversesupervisor_user { get; set; } = new List<app_user>();

    public virtual ICollection<audit_log> audit_logs { get; set; } = new List<audit_log>();

    public virtual ICollection<goods_receipt> goods_receiptcreated_by_users { get; set; } = new List<goods_receipt>();

    public virtual ICollection<goods_receipt> goods_receiptposted_by_users { get; set; } = new List<goods_receipt>();

    public virtual ICollection<inventory_movement> inventory_movements { get; set; } = new List<inventory_movement>();

    public virtual ICollection<material_requisition> material_requisitioncreated_by_users { get; set; } = new List<material_requisition>();

    public virtual ICollection<material_requisition> material_requisitionposted_by_users { get; set; } = new List<material_requisition>();

    public virtual ICollection<material_requisition> material_requisitionreceived_by_users { get; set; } = new List<material_requisition>();

    public virtual ICollection<notification> notifications { get; set; } = new List<notification>();

    public virtual ICollection<storage_transfer> storage_transfercreated_by_users { get; set; } = new List<storage_transfer>();

    public virtual ICollection<storage_transfer> storage_transferposted_by_users { get; set; } = new List<storage_transfer>();

    public virtual app_user? supervisor_user { get; set; }

    public virtual ICollection<user_role> user_roleassigned_by_users { get; set; } = new List<user_role>();

    public virtual ICollection<user_role> user_roleusers { get; set; } = new List<user_role>();
}
