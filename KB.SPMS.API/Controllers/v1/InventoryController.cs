using Asp.Versioning;
using KB.SPMS.API.Controllers;
using KB.SPMS.Service.Commons;
using KB.SPMS.Service.Inventory;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KB.SPMS.API.Controllers.v1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}")]
[ApiExplorerSettings(GroupName = "v1")]
[Tags("Inventory")]
public class InventoryController : BaseController
{
    [HttpGet("inventory/materials/{materialCode}")]
    [Authorize(Roles = "Administrator,Spare Parts Team,Engineer,Engineer Supervisor")]
    public async Task<ActionResult<BaseResponse>> Getinventorybymaterialcode([FromRoute] string materialcode)
    {
        var result = await RunAsync<ActionResult, GetInventoryByMaterialCodeRequest>(
            new GetInventoryByMaterialCodeRequest { MaterialCode = materialcode });

        return result;
    }

    [HttpGet("inventory/movements")]
    [Authorize(Roles = "Administrator,Spare Parts Team")]
    public async Task<ActionResult<BaseResponse>> Listinventorymovements([FromQuery] int? page = null, [FromQuery] int? pagesize = null)
    {
        var result = await RunAsync<ActionResult, ListInventoryMovementsRequest>(
            new ListInventoryMovementsRequest
            {
                Page = page,
                PageSize = pagesize
            });

        return result;
    }

    [HttpGet("inventory/storage-locations")]
    [Authorize(Roles = "Administrator,Spare Parts Team,Engineer,Engineer Supervisor")]
    public async Task<ActionResult<BaseResponse>> Getinventorystoragelocations()
    {
        var result = await RunAsync<ActionResult, GetInventoryStorageLocationsRequest>(new GetInventoryStorageLocationsRequest());
        return result;
    }

    [HttpGet("inventory/storage-locations/{storageCode}/materials")]
    [Authorize(Roles = "Administrator,Spare Parts Team,Engineer,Engineer Supervisor")]
    public async Task<ActionResult<BaseResponse>> Listinventorybystoragecode([FromRoute] string storagecode)
    {
        var result = await RunAsync<ActionResult, ListInventoryByStorageCodeRequest>(
            new ListInventoryByStorageCodeRequest { StorageCode = storagecode });

        return result;
    }
}
