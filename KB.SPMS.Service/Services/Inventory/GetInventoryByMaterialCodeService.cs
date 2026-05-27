using KB.SPMS.Service.Data;
using Microsoft.AspNetCore.Mvc;

namespace KB.SPMS.Service.Inventory;

public class GetInventoryByMaterialCodeService : SpmsCommandServiceBase<GetInventoryByMaterialCodeRequest>
{
    public GetInventoryByMaterialCodeService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider)
    {
    }

    protected override async Task<ActionResult> ExecuteAsync(GetInventoryByMaterialCodeRequest request)
    {
        var data = await BuildMaterialInventoryDataAsync(request.MaterialCode);
        if (data is null)
        {
            return new NotFoundObjectResult(Failure($"Material '{request.MaterialCode}' was not found."));
        }

        return new OkObjectResult(Success(data));
    }
}
