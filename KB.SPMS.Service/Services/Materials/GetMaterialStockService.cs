using KB.SPMS.Service.Data;
using Microsoft.AspNetCore.Mvc;

namespace KB.SPMS.Service.Materials;

public class GetMaterialStockService : SpmsCommandServiceBase<GetMaterialStockRequest>
{
    public GetMaterialStockService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider)
    {
    }

    protected override async Task<ActionResult> ExecuteAsync(GetMaterialStockRequest request)
    {
        var data = await BuildMaterialInventoryDataAsync(request.MaterialCode);
        if (data is null)
        {
            return new NotFoundObjectResult(Failure($"Material '{request.MaterialCode}' was not found."));
        }

        return new OkObjectResult(Success(data));
    }
}
