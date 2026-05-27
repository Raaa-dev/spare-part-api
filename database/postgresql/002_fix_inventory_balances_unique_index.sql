-- Convert expression unique index to NULLS NOT DISTINCT so EF scaffold can read it.
-- PostgreSQL 15+ required.

DROP INDEX IF EXISTS uq_inventory_balances_material_storage_bin;

CREATE UNIQUE INDEX IF NOT EXISTS uq_inventory_balances_material_storage_bin
    ON inventory_balances(material_id, storage_location_id, bin_id) NULLS NOT DISTINCT;
