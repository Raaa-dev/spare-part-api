namespace KB.SPMS.Service.Security;

public static class AppPolicies
{
    public const string UserMasterManage = "UserMaster.Manage";

    public const string GoodsReceivingCreate = "GoodsReceiving.Create";
    public const string GoodsReceivingView = "GoodsReceiving.View";
    public const string GoodsReceivingEdit = "GoodsReceiving.Edit";

    public const string TransferCreate = "Transfer.Create";
    public const string TransferView = "Transfer.View";
    public const string TransferEdit = "Transfer.Edit";

    public const string WorkOrderView = "WorkOrder.View";
    public const string PurchaseOrderView = "PurchaseOrder.View";

    public const string MaterialRequisitionCreate = "MaterialRequisition.Create";
    public const string MaterialRequisitionView = "MaterialRequisition.View";
    public const string MaterialRequisitionEdit = "MaterialRequisition.Edit";
    public const string MaterialRequisitionDelete = "MaterialRequisition.Delete";
    public const string MaterialRequisitionConfirm = "MaterialRequisition.Confirm";
    public const string MaterialRequisitionPost = "MaterialRequisition.Post";

    public const string MaterialMasterView = "MaterialMaster.View";
    public const string MaterialMasterUpdatePicture = "MaterialMaster.UpdatePicture";
}
