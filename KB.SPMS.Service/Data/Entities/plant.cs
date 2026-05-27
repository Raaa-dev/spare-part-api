using System;
using System.Collections.Generic;

namespace KB.SPMS.Service.Data.Entities;

public partial class plant
{
    public long id { get; set; }

    public string code { get; set; } = null!;

    public string name { get; set; } = null!;

    public bool is_active { get; set; }

    public DateTime created_at { get; set; }

    public DateTime updated_at { get; set; }

    public virtual ICollection<purchase_order> purchase_orders { get; set; } = new List<purchase_order>();

    public virtual ICollection<storage_location> storage_locations { get; set; } = new List<storage_location>();
}
