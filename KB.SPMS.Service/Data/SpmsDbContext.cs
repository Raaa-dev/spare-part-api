using System;
using System.Collections.Generic;
using KB.SPMS.Service.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace KB.SPMS.Service.Data;

public partial class SpmsDbContext : DbContext
{
    public SpmsDbContext(DbContextOptions<SpmsDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<app_user> app_users { get; set; }

    public virtual DbSet<audit_log> audit_logs { get; set; }

    public virtual DbSet<bin> bins { get; set; }

    public virtual DbSet<goods_receipt> goods_receipts { get; set; }

    public virtual DbSet<goods_receipt_item> goods_receipt_items { get; set; }

    public virtual DbSet<inventory_balance> inventory_balances { get; set; }

    public virtual DbSet<inventory_movement> inventory_movements { get; set; }

    public virtual DbSet<material> materials { get; set; }

    public virtual DbSet<material_default_bin> material_default_bins { get; set; }

    public virtual DbSet<material_requisition> material_requisitions { get; set; }

    public virtual DbSet<material_requisition_item> material_requisition_items { get; set; }

    public virtual DbSet<notification> notifications { get; set; }

    public virtual DbSet<permission> permissions { get; set; }

    public virtual DbSet<plant> plants { get; set; }

    public virtual DbSet<purchase_order> purchase_orders { get; set; }

    public virtual DbSet<purchase_order_item> purchase_order_items { get; set; }

    public virtual DbSet<role> roles { get; set; }

    public virtual DbSet<role_permission> role_permissions { get; set; }

    public virtual DbSet<sap_sync_job> sap_sync_jobs { get; set; }

    public virtual DbSet<storage_location> storage_locations { get; set; }

    public virtual DbSet<storage_transfer> storage_transfers { get; set; }

    public virtual DbSet<storage_transfer_item> storage_transfer_items { get; set; }

    public virtual DbSet<user_role> user_roles { get; set; }

    public virtual DbSet<work_order> work_orders { get; set; }

    public virtual DbSet<work_order_item> work_order_items { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasPostgresExtension("pgcrypto");

        modelBuilder.Entity<app_user>(entity =>
        {
            entity.HasKey(e => e.id).HasName("app_users_pkey");

            entity.HasIndex(e => e.external_user_id, "app_users_external_user_id_key").IsUnique();

            entity.HasIndex(e => e.username, "app_users_username_key").IsUnique();

            entity.HasIndex(e => e.supervisor_user_id, "idx_app_users_supervisor_user_id");

            entity.Property(e => e.created_at).HasDefaultValueSql("now()");
            entity.Property(e => e.display_name).HasMaxLength(200);
            entity.Property(e => e.email).HasMaxLength(255);
            entity.Property(e => e.external_user_id).HasMaxLength(100);
            entity.Property(e => e.is_active).HasDefaultValue(true);
            entity.Property(e => e.updated_at).HasDefaultValueSql("now()");
            entity.Property(e => e.username).HasMaxLength(100);

            entity.HasOne(d => d.supervisor_user).WithMany(p => p.Inversesupervisor_user)
                .HasForeignKey(d => d.supervisor_user_id)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_app_users_supervisor");
        });

        modelBuilder.Entity<audit_log>(entity =>
        {
            entity.HasKey(e => e.id).HasName("audit_logs_pkey");

            entity.HasIndex(e => new { e.entity_type, e.entity_id, e.created_at }, "idx_audit_logs_entity").IsDescending(false, false, true);

            entity.Property(e => e.action).HasMaxLength(100);
            entity.Property(e => e.created_at).HasDefaultValueSql("now()");
            entity.Property(e => e.entity_type).HasMaxLength(50);
            entity.Property(e => e.new_data).HasColumnType("jsonb");
            entity.Property(e => e.old_data).HasColumnType("jsonb");

            entity.HasOne(d => d.user).WithMany(p => p.audit_logs)
                .HasForeignKey(d => d.user_id)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_audit_logs_user");
        });

        modelBuilder.Entity<bin>(entity =>
        {
            entity.HasKey(e => e.id).HasName("bins_pkey");

            entity.HasIndex(e => e.storage_location_id, "idx_bins_storage_location_id");

            entity.HasIndex(e => new { e.storage_location_id, e.code }, "uq_bins_storage_location_code").IsUnique();

            entity.Property(e => e.code).HasMaxLength(50);
            entity.Property(e => e.created_at).HasDefaultValueSql("now()");
            entity.Property(e => e.is_active).HasDefaultValue(true);
            entity.Property(e => e.updated_at).HasDefaultValueSql("now()");

            entity.HasOne(d => d.storage_location).WithMany(p => p.bins)
                .HasForeignKey(d => d.storage_location_id)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_bins_storage_location");
        });

        modelBuilder.Entity<goods_receipt>(entity =>
        {
            entity.HasKey(e => e.id).HasName("goods_receipts_pkey");

            entity.HasIndex(e => e.gr_no, "goods_receipts_gr_no_key").IsUnique();

            entity.HasIndex(e => e.created_by_user_id, "idx_goods_receipts_created_by");

            entity.HasIndex(e => e.po_inbound_no, "idx_goods_receipts_po_inbound_no");

            entity.HasIndex(e => e.status, "idx_goods_receipts_status");

            entity.Property(e => e.bill_of_lading).HasMaxLength(100);
            entity.Property(e => e.created_at).HasDefaultValueSql("now()");
            entity.Property(e => e.delivery_note).HasMaxLength(100);
            entity.Property(e => e.gr_no).HasMaxLength(40);
            entity.Property(e => e.header_text).HasMaxLength(500);
            entity.Property(e => e.po_inbound_no).HasMaxLength(40);
            entity.Property(e => e.sap_gr_no).HasMaxLength(40);
            entity.Property(e => e.sap_response).HasColumnType("jsonb");
            entity.Property(e => e.status)
                .HasMaxLength(20)
                .HasDefaultValueSql("'CREATED'::character varying");
            entity.Property(e => e.supplier_code).HasMaxLength(40);
            entity.Property(e => e.supplier_name).HasMaxLength(200);
            entity.Property(e => e.updated_at).HasDefaultValueSql("now()");

            entity.HasOne(d => d.created_by_user).WithMany(p => p.goods_receiptcreated_by_users)
                .HasForeignKey(d => d.created_by_user_id)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_goods_receipts_created_by");

            entity.HasOne(d => d.gr_temp_storage_location).WithMany(p => p.goods_receipts)
                .HasForeignKey(d => d.gr_temp_storage_location_id)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_goods_receipts_temp_storage_location");

            entity.HasOne(d => d.posted_by_user).WithMany(p => p.goods_receiptposted_by_users)
                .HasForeignKey(d => d.posted_by_user_id)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_goods_receipts_posted_by");

            entity.HasOne(d => d.purchase_order).WithMany(p => p.goods_receipts)
                .HasForeignKey(d => d.purchase_order_id)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_goods_receipts_purchase_order");
        });

        modelBuilder.Entity<goods_receipt_item>(entity =>
        {
            entity.HasKey(e => e.id).HasName("goods_receipt_items_pkey");

            entity.HasIndex(e => e.material_id, "idx_goods_receipt_items_material_id");

            entity.HasIndex(e => new { e.goods_receipt_id, e.line_no }, "uq_goods_receipt_items_line").IsUnique();

            entity.Property(e => e.created_at).HasDefaultValueSql("now()");
            entity.Property(e => e.material_code).HasMaxLength(40);
            entity.Property(e => e.order_qty).HasPrecision(18, 3);
            entity.Property(e => e.receiving_qty).HasPrecision(18, 3);
            entity.Property(e => e.short_name).HasMaxLength(200);
            entity.Property(e => e.uom).HasMaxLength(20);
            entity.Property(e => e.updated_at).HasDefaultValueSql("now()");

            entity.HasOne(d => d.goods_receipt).WithMany(p => p.goods_receipt_items)
                .HasForeignKey(d => d.goods_receipt_id)
                .HasConstraintName("fk_goods_receipt_items_goods_receipt");

            entity.HasOne(d => d.material).WithMany(p => p.goods_receipt_items)
                .HasForeignKey(d => d.material_id)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_goods_receipt_items_material");
        });

        modelBuilder.Entity<inventory_balance>(entity =>
        {
            entity.HasKey(e => e.id).HasName("inventory_balances_pkey");

            entity.HasIndex(e => new { e.material_id, e.storage_location_id, e.bin_id }, "idx_inventory_balances_lookup");

            entity.HasIndex(e => new { e.material_id, e.storage_location_id, e.bin_id }, "uq_inventory_balances_material_storage_bin")
                .IsUnique()
                .AreNullsDistinct(false);

            entity.Property(e => e.quantity).HasPrecision(18, 3);
            entity.Property(e => e.updated_at).HasDefaultValueSql("now()");

            entity.HasOne(d => d.bin).WithMany(p => p.inventory_balances)
                .HasForeignKey(d => d.bin_id)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_inventory_balances_bin");

            entity.HasOne(d => d.material).WithMany(p => p.inventory_balances)
                .HasForeignKey(d => d.material_id)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_inventory_balances_material");

            entity.HasOne(d => d.storage_location).WithMany(p => p.inventory_balances)
                .HasForeignKey(d => d.storage_location_id)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_inventory_balances_storage_location");
        });

        modelBuilder.Entity<inventory_movement>(entity =>
        {
            entity.HasKey(e => e.id).HasName("inventory_movements_pkey");

            entity.HasIndex(e => e.material_id, "idx_inventory_movements_material_id");

            entity.HasIndex(e => new { e.reference_type, e.reference_id }, "idx_inventory_movements_reference");

            entity.Property(e => e.movement_at).HasDefaultValueSql("now()");
            entity.Property(e => e.movement_type).HasMaxLength(30);
            entity.Property(e => e.quantity).HasPrecision(18, 3);
            entity.Property(e => e.reference_type).HasMaxLength(30);

            entity.HasOne(d => d.from_bin).WithMany(p => p.inventory_movementfrom_bins)
                .HasForeignKey(d => d.from_bin_id)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_inventory_movements_from_bin");

            entity.HasOne(d => d.from_storage_location).WithMany(p => p.inventory_movementfrom_storage_locations)
                .HasForeignKey(d => d.from_storage_location_id)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_inventory_movements_from_storage_location");

            entity.HasOne(d => d.material).WithMany(p => p.inventory_movements)
                .HasForeignKey(d => d.material_id)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_inventory_movements_material");

            entity.HasOne(d => d.performed_by_user).WithMany(p => p.inventory_movements)
                .HasForeignKey(d => d.performed_by_user_id)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_inventory_movements_performed_by");

            entity.HasOne(d => d.to_bin).WithMany(p => p.inventory_movementto_bins)
                .HasForeignKey(d => d.to_bin_id)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_inventory_movements_to_bin");

            entity.HasOne(d => d.to_storage_location).WithMany(p => p.inventory_movementto_storage_locations)
                .HasForeignKey(d => d.to_storage_location_id)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_inventory_movements_to_storage_location");
        });

        modelBuilder.Entity<material>(entity =>
        {
            entity.HasKey(e => e.id).HasName("materials_pkey");

            entity.HasIndex(e => e.short_name, "idx_materials_short_name");

            entity.HasIndex(e => e.code, "materials_code_key").IsUnique();

            entity.Property(e => e.code).HasMaxLength(40);
            entity.Property(e => e.created_at).HasDefaultValueSql("now()");
            entity.Property(e => e.is_active).HasDefaultValue(true);
            entity.Property(e => e.short_name).HasMaxLength(200);
            entity.Property(e => e.unit_price).HasPrecision(18, 4);
            entity.Property(e => e.uom).HasMaxLength(20);
            entity.Property(e => e.updated_at).HasDefaultValueSql("now()");
        });

        modelBuilder.Entity<material_default_bin>(entity =>
        {
            entity.HasKey(e => new { e.material_id, e.bin_id }).HasName("material_default_bins_pkey");

            entity.Property(e => e.created_at).HasDefaultValueSql("now()");
            entity.Property(e => e.is_primary).HasDefaultValue(false);

            entity.HasOne(d => d.bin).WithMany(p => p.material_default_bins)
                .HasForeignKey(d => d.bin_id)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_material_default_bins_bin");

            entity.HasOne(d => d.material).WithMany(p => p.material_default_bins)
                .HasForeignKey(d => d.material_id)
                .HasConstraintName("fk_material_default_bins_material");
        });

        modelBuilder.Entity<material_requisition>(entity =>
        {
            entity.HasKey(e => e.id).HasName("material_requisitions_pkey");

            entity.HasIndex(e => e.status, "idx_material_requisitions_status");

            entity.HasIndex(e => e.work_order_id, "idx_material_requisitions_work_order_id");

            entity.HasIndex(e => e.mr_no, "material_requisitions_mr_no_key").IsUnique();

            entity.Property(e => e.cost_center_desc).HasMaxLength(200);
            entity.Property(e => e.created_at).HasDefaultValueSql("now()");
            entity.Property(e => e.equipment_desc).HasMaxLength(200);
            entity.Property(e => e.gi_no).HasMaxLength(40);
            entity.Property(e => e.mr_no).HasMaxLength(40);
            entity.Property(e => e.sap_gi_no).HasMaxLength(40);
            entity.Property(e => e.sap_response).HasColumnType("jsonb");
            entity.Property(e => e.status)
                .HasMaxLength(20)
                .HasDefaultValueSql("'CREATED'::character varying");
            entity.Property(e => e.updated_at).HasDefaultValueSql("now()");

            entity.HasOne(d => d.created_by_user).WithMany(p => p.material_requisitioncreated_by_users)
                .HasForeignKey(d => d.created_by_user_id)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_material_requisitions_created_by");

            entity.HasOne(d => d.posted_by_user).WithMany(p => p.material_requisitionposted_by_users)
                .HasForeignKey(d => d.posted_by_user_id)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_material_requisitions_posted_by");

            entity.HasOne(d => d.received_by_user).WithMany(p => p.material_requisitionreceived_by_users)
                .HasForeignKey(d => d.received_by_user_id)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_material_requisitions_received_by");

            entity.HasOne(d => d.work_order).WithMany(p => p.material_requisitions)
                .HasForeignKey(d => d.work_order_id)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_material_requisitions_work_order");
        });

        modelBuilder.Entity<material_requisition_item>(entity =>
        {
            entity.HasKey(e => e.id).HasName("material_requisition_items_pkey");

            entity.HasIndex(e => e.material_id, "idx_material_requisition_items_material_id");

            entity.HasIndex(e => new { e.material_requisition_id, e.line_no }, "uq_material_requisition_items_line").IsUnique();

            entity.Property(e => e.created_at).HasDefaultValueSql("now()");
            entity.Property(e => e.material_code).HasMaxLength(40);
            entity.Property(e => e.reqmnt_qty).HasPrecision(18, 3);
            entity.Property(e => e.scanned_bin_code).HasMaxLength(50);
            entity.Property(e => e.short_name).HasMaxLength(200);
            entity.Property(e => e.uom).HasMaxLength(20);
            entity.Property(e => e.updated_at).HasDefaultValueSql("now()");
            entity.Property(e => e.used_qty).HasPrecision(18, 3);

            entity.HasOne(d => d.expected_bin).WithMany(p => p.material_requisition_itemexpected_bins)
                .HasForeignKey(d => d.expected_bin_id)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_material_requisition_items_expected_bin");

            entity.HasOne(d => d.material).WithMany(p => p.material_requisition_items)
                .HasForeignKey(d => d.material_id)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_material_requisition_items_material");

            entity.HasOne(d => d.material_requisition).WithMany(p => p.material_requisition_items)
                .HasForeignKey(d => d.material_requisition_id)
                .HasConstraintName("fk_material_requisition_items_mr");

            entity.HasOne(d => d.scanned_bin).WithMany(p => p.material_requisition_itemscanned_bins)
                .HasForeignKey(d => d.scanned_bin_id)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_material_requisition_items_scanned_bin");

            entity.HasOne(d => d.source_storage_location).WithMany(p => p.material_requisition_items)
                .HasForeignKey(d => d.source_storage_location_id)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_material_requisition_items_source_storage_location");
        });

        modelBuilder.Entity<notification>(entity =>
        {
            entity.HasKey(e => e.id).HasName("notifications_pkey");

            entity.HasIndex(e => new { e.user_id, e.is_read, e.created_at }, "idx_notifications_user_unread").IsDescending(false, false, true);

            entity.Property(e => e.channel)
                .HasMaxLength(20)
                .HasDefaultValueSql("'IN_APP'::character varying");
            entity.Property(e => e.created_at).HasDefaultValueSql("now()");
            entity.Property(e => e.entity_type).HasMaxLength(30);
            entity.Property(e => e.is_read).HasDefaultValue(false);
            entity.Property(e => e.title).HasMaxLength(200);

            entity.HasOne(d => d.user).WithMany(p => p.notifications)
                .HasForeignKey(d => d.user_id)
                .HasConstraintName("fk_notifications_user");
        });

        modelBuilder.Entity<permission>(entity =>
        {
            entity.HasKey(e => e.id).HasName("permissions_pkey");

            entity.HasIndex(e => e.code, "permissions_code_key").IsUnique();

            entity.Property(e => e.action).HasMaxLength(100);
            entity.Property(e => e.code).HasMaxLength(150);
            entity.Property(e => e.created_at).HasDefaultValueSql("now()");
            entity.Property(e => e.module).HasMaxLength(100);
            entity.Property(e => e.name).HasMaxLength(200);
            entity.Property(e => e.updated_at).HasDefaultValueSql("now()");
        });

        modelBuilder.Entity<plant>(entity =>
        {
            entity.HasKey(e => e.id).HasName("plants_pkey");

            entity.HasIndex(e => e.code, "plants_code_key").IsUnique();

            entity.Property(e => e.code).HasMaxLength(20);
            entity.Property(e => e.created_at).HasDefaultValueSql("now()");
            entity.Property(e => e.is_active).HasDefaultValue(true);
            entity.Property(e => e.name).HasMaxLength(200);
            entity.Property(e => e.updated_at).HasDefaultValueSql("now()");
        });

        modelBuilder.Entity<purchase_order>(entity =>
        {
            entity.HasKey(e => e.id).HasName("purchase_orders_pkey");

            entity.HasIndex(e => e.status, "idx_purchase_orders_status");

            entity.HasIndex(e => e.po_number, "purchase_orders_po_number_key").IsUnique();

            entity.Property(e => e.created_at).HasDefaultValueSql("now()");
            entity.Property(e => e.po_number).HasMaxLength(40);
            entity.Property(e => e.source_type)
                .HasMaxLength(20)
                .HasDefaultValueSql("'PO'::character varying");
            entity.Property(e => e.status)
                .HasMaxLength(20)
                .HasDefaultValueSql("'OPEN'::character varying");
            entity.Property(e => e.supplier_code).HasMaxLength(40);
            entity.Property(e => e.supplier_name).HasMaxLength(200);
            entity.Property(e => e.updated_at).HasDefaultValueSql("now()");

            entity.HasOne(d => d.plant).WithMany(p => p.purchase_orders)
                .HasForeignKey(d => d.plant_id)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_purchase_orders_plant");
        });

        modelBuilder.Entity<purchase_order_item>(entity =>
        {
            entity.HasKey(e => e.id).HasName("purchase_order_items_pkey");

            entity.HasIndex(e => e.material_id, "idx_purchase_order_items_material_id");

            entity.HasIndex(e => new { e.purchase_order_id, e.line_no }, "uq_purchase_order_items_line").IsUnique();

            entity.Property(e => e.created_at).HasDefaultValueSql("now()");
            entity.Property(e => e.material_code).HasMaxLength(40);
            entity.Property(e => e.order_qty).HasPrecision(18, 3);
            entity.Property(e => e.outstanding_qty).HasPrecision(18, 3);
            entity.Property(e => e.short_name).HasMaxLength(200);
            entity.Property(e => e.uom).HasMaxLength(20);
            entity.Property(e => e.updated_at).HasDefaultValueSql("now()");

            entity.HasOne(d => d.material).WithMany(p => p.purchase_order_items)
                .HasForeignKey(d => d.material_id)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_purchase_order_items_material");

            entity.HasOne(d => d.purchase_order).WithMany(p => p.purchase_order_items)
                .HasForeignKey(d => d.purchase_order_id)
                .HasConstraintName("fk_purchase_order_items_purchase_order");
        });

        modelBuilder.Entity<role>(entity =>
        {
            entity.HasKey(e => e.id).HasName("roles_pkey");

            entity.HasIndex(e => e.code, "roles_code_key").IsUnique();

            entity.Property(e => e.code).HasMaxLength(100);
            entity.Property(e => e.created_at).HasDefaultValueSql("now()");
            entity.Property(e => e.is_system).HasDefaultValue(true);
            entity.Property(e => e.name).HasMaxLength(150);
            entity.Property(e => e.updated_at).HasDefaultValueSql("now()");
        });

        modelBuilder.Entity<role_permission>(entity =>
        {
            entity.HasKey(e => new { e.role_id, e.permission_id }).HasName("role_permissions_pkey");

            entity.HasIndex(e => e.permission_id, "idx_role_permissions_permission_id");

            entity.Property(e => e.granted_at).HasDefaultValueSql("now()");

            entity.HasOne(d => d.permission).WithMany(p => p.role_permissions)
                .HasForeignKey(d => d.permission_id)
                .HasConstraintName("fk_role_permissions_permission");

            entity.HasOne(d => d.role).WithMany(p => p.role_permissions)
                .HasForeignKey(d => d.role_id)
                .HasConstraintName("fk_role_permissions_role");
        });

        modelBuilder.Entity<sap_sync_job>(entity =>
        {
            entity.HasKey(e => e.id).HasName("sap_sync_jobs_pkey");

            entity.HasIndex(e => new { e.status, e.next_retry_at }, "idx_sap_sync_jobs_status_retry");

            entity.Property(e => e.created_at).HasDefaultValueSql("now()");
            entity.Property(e => e.direction).HasMaxLength(10);
            entity.Property(e => e.entity_type).HasMaxLength(30);
            entity.Property(e => e.job_type).HasMaxLength(40);
            entity.Property(e => e.request_payload).HasColumnType("jsonb");
            entity.Property(e => e.response_payload).HasColumnType("jsonb");
            entity.Property(e => e.retry_count).HasDefaultValue(0);
            entity.Property(e => e.status)
                .HasMaxLength(20)
                .HasDefaultValueSql("'PENDING'::character varying");
            entity.Property(e => e.updated_at).HasDefaultValueSql("now()");
        });

        modelBuilder.Entity<storage_location>(entity =>
        {
            entity.HasKey(e => e.id).HasName("storage_locations_pkey");

            entity.HasIndex(e => e.location_type, "idx_storage_locations_type");

            entity.HasIndex(e => new { e.plant_id, e.code }, "uq_storage_locations_plant_code").IsUnique();

            entity.Property(e => e.code).HasMaxLength(30);
            entity.Property(e => e.created_at).HasDefaultValueSql("now()");
            entity.Property(e => e.is_active).HasDefaultValue(true);
            entity.Property(e => e.location_type).HasMaxLength(20);
            entity.Property(e => e.name).HasMaxLength(200);
            entity.Property(e => e.updated_at).HasDefaultValueSql("now()");

            entity.HasOne(d => d.plant).WithMany(p => p.storage_locations)
                .HasForeignKey(d => d.plant_id)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_storage_locations_plant");
        });

        modelBuilder.Entity<storage_transfer>(entity =>
        {
            entity.HasKey(e => e.id).HasName("storage_transfers_pkey");

            entity.HasIndex(e => new { e.source_storage_location_id, e.target_storage_location_id }, "idx_storage_transfers_source_target");

            entity.HasIndex(e => e.status, "idx_storage_transfers_status");

            entity.HasIndex(e => e.transfer_no, "storage_transfers_transfer_no_key").IsUnique();

            entity.Property(e => e.created_at).HasDefaultValueSql("now()");
            entity.Property(e => e.origin_type)
                .HasMaxLength(20)
                .HasDefaultValueSql("'GR'::character varying");
            entity.Property(e => e.sap_response).HasColumnType("jsonb");
            entity.Property(e => e.sap_transfer_no).HasMaxLength(40);
            entity.Property(e => e.status)
                .HasMaxLength(20)
                .HasDefaultValueSql("'CREATED'::character varying");
            entity.Property(e => e.transfer_no).HasMaxLength(40);
            entity.Property(e => e.updated_at).HasDefaultValueSql("now()");

            entity.HasOne(d => d.created_by_user).WithMany(p => p.storage_transfercreated_by_users)
                .HasForeignKey(d => d.created_by_user_id)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_storage_transfers_created_by");

            entity.HasOne(d => d.posted_by_user).WithMany(p => p.storage_transferposted_by_users)
                .HasForeignKey(d => d.posted_by_user_id)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_storage_transfers_posted_by");

            entity.HasOne(d => d.source_storage_location).WithMany(p => p.storage_transfersource_storage_locations)
                .HasForeignKey(d => d.source_storage_location_id)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_storage_transfers_source_storage_location");

            entity.HasOne(d => d.target_storage_location).WithMany(p => p.storage_transfertarget_storage_locations)
                .HasForeignKey(d => d.target_storage_location_id)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_storage_transfers_target_storage_location");
        });

        modelBuilder.Entity<storage_transfer_item>(entity =>
        {
            entity.HasKey(e => e.id).HasName("storage_transfer_items_pkey");

            entity.HasIndex(e => e.material_id, "idx_storage_transfer_items_material_id");

            entity.HasIndex(e => new { e.storage_transfer_id, e.line_no }, "uq_storage_transfer_items_line").IsUnique();

            entity.Property(e => e.created_at).HasDefaultValueSql("now()");
            entity.Property(e => e.material_code).HasMaxLength(40);
            entity.Property(e => e.scanned_target_bin_code).HasMaxLength(50);
            entity.Property(e => e.short_name).HasMaxLength(200);
            entity.Property(e => e.transfer_qty).HasPrecision(18, 3);
            entity.Property(e => e.uom).HasMaxLength(20);
            entity.Property(e => e.updated_at).HasDefaultValueSql("now()");

            entity.HasOne(d => d.expected_target_bin).WithMany(p => p.storage_transfer_itemexpected_target_bins)
                .HasForeignKey(d => d.expected_target_bin_id)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_storage_transfer_items_expected_target_bin");

            entity.HasOne(d => d.material).WithMany(p => p.storage_transfer_items)
                .HasForeignKey(d => d.material_id)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_storage_transfer_items_material");

            entity.HasOne(d => d.scanned_target_bin).WithMany(p => p.storage_transfer_itemscanned_target_bins)
                .HasForeignKey(d => d.scanned_target_bin_id)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_storage_transfer_items_scanned_target_bin");

            entity.HasOne(d => d.source_bin).WithMany(p => p.storage_transfer_itemsource_bins)
                .HasForeignKey(d => d.source_bin_id)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_storage_transfer_items_source_bin");

            entity.HasOne(d => d.storage_transfer).WithMany(p => p.storage_transfer_items)
                .HasForeignKey(d => d.storage_transfer_id)
                .HasConstraintName("fk_storage_transfer_items_transfer");
        });

        modelBuilder.Entity<user_role>(entity =>
        {
            entity.HasKey(e => new { e.user_id, e.role_id }).HasName("user_roles_pkey");

            entity.HasIndex(e => e.role_id, "idx_user_roles_role_id");

            entity.Property(e => e.assigned_at).HasDefaultValueSql("now()");

            entity.HasOne(d => d.assigned_by_user).WithMany(p => p.user_roleassigned_by_users)
                .HasForeignKey(d => d.assigned_by_user_id)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_user_roles_assigned_by");

            entity.HasOne(d => d.role).WithMany(p => p.user_roles)
                .HasForeignKey(d => d.role_id)
                .HasConstraintName("fk_user_roles_role");

            entity.HasOne(d => d.user).WithMany(p => p.user_roleusers)
                .HasForeignKey(d => d.user_id)
                .HasConstraintName("fk_user_roles_user");
        });

        modelBuilder.Entity<work_order>(entity =>
        {
            entity.HasKey(e => e.id).HasName("work_orders_pkey");

            entity.HasIndex(e => e.status, "idx_work_orders_status");

            entity.HasIndex(e => e.sap_work_order_no, "work_orders_sap_work_order_no_key").IsUnique();

            entity.Property(e => e.cost_center_code).HasMaxLength(40);
            entity.Property(e => e.cost_center_desc).HasMaxLength(200);
            entity.Property(e => e.created_at).HasDefaultValueSql("now()");
            entity.Property(e => e.notification_no).HasMaxLength(40);
            entity.Property(e => e.sap_work_order_no).HasMaxLength(40);
            entity.Property(e => e.sort_field).HasMaxLength(100);
            entity.Property(e => e.status)
                .HasMaxLength(20)
                .HasDefaultValueSql("'OPEN'::character varying");
            entity.Property(e => e.updated_at).HasDefaultValueSql("now()");
            entity.Property(e => e.work_order_type).HasMaxLength(30);
        });

        modelBuilder.Entity<work_order_item>(entity =>
        {
            entity.HasKey(e => e.id).HasName("work_order_items_pkey");

            entity.HasIndex(e => e.material_id, "idx_work_order_items_material_id");

            entity.HasIndex(e => new { e.work_order_id, e.line_no }, "uq_work_order_items_line").IsUnique();

            entity.Property(e => e.created_at).HasDefaultValueSql("now()");
            entity.Property(e => e.material_code).HasMaxLength(40);
            entity.Property(e => e.reqmnt_qty).HasPrecision(18, 3);
            entity.Property(e => e.short_name).HasMaxLength(200);
            entity.Property(e => e.uom).HasMaxLength(20);
            entity.Property(e => e.updated_at).HasDefaultValueSql("now()");

            entity.HasOne(d => d.material).WithMany(p => p.work_order_items)
                .HasForeignKey(d => d.material_id)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_work_order_items_material");

            entity.HasOne(d => d.work_order).WithMany(p => p.work_order_items)
                .HasForeignKey(d => d.work_order_id)
                .HasConstraintName("fk_work_order_items_work_order");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
