using KB.SPMS.Service.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.SPMS.Service.GoodsReceipts;

public class ListGoodsReceiptsService : SpmsCommandServiceBase<ListGoodsReceiptsRequest>
{
    public ListGoodsReceiptsService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider)
    {
    }

    protected override async Task<ActionResult> ExecuteAsync(ListGoodsReceiptsRequest request)
    {
        var (safePage, safePageSize, skip) = NormalizePaging(request.Page, request.PageSize);
        var query = _db.goods_receipts.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var pattern = BuildLikePattern(request.Search);
            query = query.Where(goodsReceipt =>
                EF.Functions.ILike(goodsReceipt.gr_no, pattern)
                || EF.Functions.ILike(goodsReceipt.po_inbound_no, pattern)
                || (goodsReceipt.supplier_name != null && EF.Functions.ILike(goodsReceipt.supplier_name, pattern))
                || (goodsReceipt.delivery_note != null && EF.Functions.ILike(goodsReceipt.delivery_note, pattern)));
        }

        var total = await query.LongCountAsync();

        var rows = await query
            .OrderByDescending(goodsReceipt => goodsReceipt.created_at)
            .Skip(skip)
            .Take(safePageSize)
            .Select(goodsReceipt => new
            {
                Id = goodsReceipt.id,
                GrNo = goodsReceipt.gr_no,
                PoInboundNo = goodsReceipt.po_inbound_no,
                SupplierCode = goodsReceipt.supplier_code,
                SupplierName = goodsReceipt.supplier_name,
                DocumentDate = goodsReceipt.document_date,
                PostingDate = goodsReceipt.posting_date,
                Status = goodsReceipt.status,
                SapGrNo = goodsReceipt.sap_gr_no,
                CreatedAt = goodsReceipt.created_at,
                PostedAt = goodsReceipt.posted_at,
                ItemCount = goodsReceipt.goods_receipt_items.Count,
                TotalReceivingQty = goodsReceipt.goods_receipt_items.Select(item => (decimal?)item.receiving_qty).Sum() ?? 0m
            })
            .ToListAsync();

        return new OkObjectResult(Paged(rows.Select(item => (object)item).ToList(), total, safePage, safePageSize));
    }
}
