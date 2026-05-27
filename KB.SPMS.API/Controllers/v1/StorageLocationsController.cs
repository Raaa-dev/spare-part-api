using Asp.Versioning;
using KB.SPMS.API.Controllers;
using KB.SPMS.Service.Commons;
using KB.SPMS.Service.StorageLocations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KB.SPMS.API.Controllers.v1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}")]
[ApiExplorerSettings(GroupName = "v1")]
[Tags("Storage Locations")]
public class StorageLocationsController : BaseController
{
    [HttpGet("storage-locations")]
    [Authorize(Roles = "Administrator,Spare Parts Team,Engineer,Engineer Supervisor")]
    public async Task<ActionResult<BaseResponse>> Liststoragelocations()
    {
        var result = await RunAsync<ActionResult, ListStorageLocationsRequest>(new ListStorageLocationsRequest());
        return result;
    }

    [HttpGet("storage-locations/{storageCode}")]
    [Authorize(Roles = "Administrator,Spare Parts Team,Engineer,Engineer Supervisor")]
    public async Task<ActionResult<BaseResponse>> Getstoragelocationbycode([FromRoute] string storagecode)
    {
        var result = await RunAsync<ActionResult, GetStorageLocationByCodeRequest>(new GetStorageLocationByCodeRequest
        {
            StorageCode = storagecode
        });

        return result;
    }

    [HttpGet("storage-locations/{storageCode}/bins")]
    [Authorize(Roles = "Administrator,Spare Parts Team,Engineer,Engineer Supervisor")]
    public async Task<ActionResult<BaseResponse>> Listbinsbystoragecode([FromRoute] string storagecode)
    {
        var result = await RunAsync<ActionResult, ListBinsByStorageCodeRequest>(new ListBinsByStorageCodeRequest
        {
            StorageCode = storagecode
        });

        return result;
    }
}
