using System;
using System.Collections.Generic;

namespace KB.SPMS.Service.Data.Entities;

public partial class goods_receipt
{
    public long id { get; set; }

    public string gr_no { get; set; } = null!;

    public long? purchase_order_id { get; set; }

    public string po_inbound_no { get; set; } = null!;

    public string? supplier_code { get; set; }

    public string? supplier_name { get; set; }

    public long gr_temp_storage_location_id { get; set; }

    public string? delivery_note { get; set; }

    public string? header_text { get; set; }

    public string? bill_of_lading { get; set; }

    public DateOnly document_date { get; set; }

    public DateOnly posting_date { get; set; }

    public string status { get; set; } = null!;

    public string? remarks { get; set; }

    public string? sap_gr_no { get; set; }

    public string? sap_response { get; set; }

    public long created_by_user_id { get; set; }

    public long? posted_by_user_id { get; set; }

    public DateTime created_at { get; set; }

    public DateTime? posted_at { get; set; }

    public DateTime updated_at { get; set; }

    public virtual app_user created_by_user { get; set; } = null!;

    public virtual ICollection<goods_receipt_item> goods_receipt_items { get; set; } = new List<goods_receipt_item>();

    public virtual storage_location gr_temp_storage_location { get; set; } = null!;

    public virtual app_user? posted_by_user { get; set; }

    public virtual purchase_order? purchase_order { get; set; }
}
