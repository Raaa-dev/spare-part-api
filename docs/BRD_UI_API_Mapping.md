# KB SPMS BRD + Mobile UI API Mapping

Source documents reviewed:
- `/Users/apple/Downloads/KB Spare Parts Management System BRD_V1_signed.pdf`
- `/Users/apple/Downloads/UI KB Spare Part.pdf`

Review date: `2026-02-22`

## 1) Confirmed Roles

- `Administrator`
- `SparePartsTeam`
- `Engineer`
- `EngineerSupervisor`

## 2) Role Permission Matrix (From BRD pages 11-13)

- `GoodsReceiving`: `Create/View/Edit` = Admin, SparePartsTeam
- `Transfer`: `Create/View/Edit` = Admin, SparePartsTeam
- `WorkOrder`: `View` = Admin, SparePartsTeam, Engineer, EngineerSupervisor
- `PurchaseOrder`: `View` = Admin, SparePartsTeam
- `MaterialRequisition`:
  - `Create/View` = Admin, SparePartsTeam, Engineer
  - `Edit/Delete/Post` = Admin, SparePartsTeam
  - `Confirm` = Admin, Engineer
- `MaterialMaster`:
  - `View` = all roles
  - `UpdatePicture` = Admin, SparePartsTeam

## 3) Functional Scope by User Story

- `US01-US06`: SAP integration master/transaction APIs (material, bins, WO, GR, MR transfer trigger, GI posting)
- `US07-US13`: Web portal/API admin + transaction views
- `US14-US20`: Mobile app APIs (material, inventory, WO, PO view, GR create/edit/view, transfer, MR create/confirm/post)

## 4) Business Workflow States

- `GoodsReceipt`: `Created -> Posted`
  - only editable in `Created`
  - posting places stock into selected `GR temporary storage location`
- `StorageTransfer`: `Created -> Posted`
  - editable/deletable only in `Created`
  - transfer quantity auto-derived from source storage
  - bin scan must match SAP material bin
- `MaterialRequisition`: `Created -> Received -> Posted`
  - `Engineer Confirm` changes `Created -> Received`
  - `SparePartsTeam Post` changes `Received -> Posted` and triggers SAP GI
  - on `Received`, system triggers SAP transfer to `MR temporary storage`

## 5) API Boundary Recommendation

Use one API service with access control by role and client app.

- `Admin/Web APIs`
  - user master, role assignment, active/disable users
  - transaction list/detail/export (GR, Transfer, MR)
  - material image upload + bulk upload
  - QR generation endpoints (bin/material)
- `Mobile APIs`
  - auth/profile/role context
  - WO/PO/material/inventory query
  - create/edit/view GR
  - create/edit/view/post transfer
  - create/edit/view/confirm/post MR
- `SAP Integration APIs`
  - pull master data (material, bins, WO, stock)
  - push transactions (GR, transfer, GI)
  - async job/retry for reliability and audit trace

## 6) Suggested Endpoint Groups (v1)

- `/api/v1/auth/*`
- `/api/v1/users/*`
- `/api/v1/materials/*`
- `/api/v1/storage-locations/*`
- `/api/v1/work-orders/*`
- `/api/v1/purchase-orders/*`
- `/api/v1/goods-receipts/*`
- `/api/v1/transfers/*`
- `/api/v1/material-requisitions/*`
- `/api/v1/reports/*`
- `/api/v1/sap-sync/*` (internal/admin-protected)

## 7) Important BRD Clarifications Needed

- BRD mentions approval/reject notifications, but later states `No Approval Workflow`.
- One line states MR confirm from `Approved -> Received`, while most lines state `Created -> Received`.
- UI PDF mostly lists screen names; detailed field behaviors are primarily in BRD.
- Need final decision on auth provider (CMG Identity integration details + token claims format).
- Need API contract style for SAP integration: direct sync vs queue/worker mediation.

## 8) Recommended Phase 1 Build (Backend)

1. Foundation
   - JWT auth + role policies
   - audit columns + status enums + common pagination/filtering
2. Read-only master/query APIs
   - material, storage location/bin, work order, purchase order, inventory
3. Transaction APIs
   - goods receipt create/edit/post
   - transfer create/edit/post
   - material requisition create/confirm/post
4. SAP adapters
   - master sync jobs + transactional posting
5. Notifications
   - MR status notifications to engineer + supervisor

This file should be treated as the initial API baseline from BRD/UI for implementation tracking.
