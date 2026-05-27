using Asp.Versioning;
using KB.SPMS.API.Controllers;
using KB.SPMS.Service.Commons;
using KB.SPMS.Service.Materials;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KB.SPMS.API.Controllers.v1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}")]
[ApiExplorerSettings(GroupName = "v1")]
[Tags("Materials")]
public class MaterialsController : BaseController
{
    [HttpGet("materials")]
    [Authorize(Roles = "Administrator,Spare Parts Team,Engineer,Engineer Supervisor")]
    public async Task<ActionResult<BaseResponse>> Listmaterials([FromQuery] int? page = null, [FromQuery] int? pagesize = null, [FromQuery] string? search = null)
    {
        var result = await RunAsync<ActionResult, ListMaterialsRequest>(new ListMaterialsRequest
        {
            Page = page,
            PageSize = pagesize,
            Search = search
        });

        return result;
    }

    [HttpPost("materials/pictures/bulk")]
    [Authorize(Roles = "Administrator,Spare Parts Team")]
    public async Task<ActionResult<BaseResponse>> Bulkuploadmaterialpictures([FromBody] MaterialPictureBulkUploadRequest body)
    {
        var result = await RunAsync<ActionResult, BulkUploadMaterialPicturesRequest>(
            new BulkUploadMaterialPicturesRequest
            {
                OverwriteExisting = body.OverwriteExisting,
                Items = body.Items.Select(item => new BulkUploadMaterialPictureItem
                {
                    MaterialCode = item.MaterialCode,
                    ImageUrl = item.ImageUrl
                }).ToList()
            });

        return result;
    }

    [HttpGet("materials/pictures/upload-result/{jobId}")]
    [Authorize(Roles = "Administrator,Spare Parts Team")]
    public async Task<ActionResult<BaseResponse>> Getmaterialpictureuploadresult([FromRoute] long jobid)
    {
        var result = await RunAsync<ActionResult, GetMaterialPictureUploadResultRequest>(
            new GetMaterialPictureUploadResultRequest { JobId = jobid });

        return result;
    }

    [HttpPost("materials/qr/export")]
    [Authorize(Roles = "Administrator,Spare Parts Team")]
    public async Task<IActionResult> Exportmaterialqr([FromBody] MaterialQrExportRequest? body = null)
    {
        var result = await RunAsync<ActionResult, ExportMaterialQrRequest>(
            new ExportMaterialQrRequest
            {
                IncludeInactive = body?.IncludeInactive ?? false,
                MaterialCodes = body?.MaterialCodes
            });

        return (IActionResult)result;
    }

    [HttpGet("materials/{materialCode}")]
    [Authorize(Roles = "Administrator,Spare Parts Team,Engineer,Engineer Supervisor")]
    public async Task<ActionResult<BaseResponse>> Getmaterialbycode([FromRoute] string materialcode)
    {
        var result = await RunAsync<ActionResult, GetMaterialByCodeRequest>(
            new GetMaterialByCodeRequest { MaterialCode = materialcode });

        return result;
    }

    [HttpPatch("materials/{materialCode}/picture")]
    [Authorize(Roles = "Administrator,Spare Parts Team")]
    public async Task<ActionResult<BaseResponse>> Updatematerialpicture(
        [FromRoute] string materialcode,
        [FromBody] MaterialPictureUpdateRequest body)
    {
        var result = await RunAsync<ActionResult, UpdateMaterialPictureRequest>(
            new UpdateMaterialPictureRequest
            {
                MaterialCode = materialcode,
                ImageUrl = body.ImageUrl
            });

        return result;
    }

    [HttpGet("materials/{materialCode}/stock")]
    [Authorize(Roles = "Administrator,Spare Parts Team,Engineer,Engineer Supervisor")]
    public async Task<ActionResult<BaseResponse>> Getmaterialstock([FromRoute] string materialcode)
    {
        var result = await RunAsync<ActionResult, GetMaterialStockRequest>(
            new GetMaterialStockRequest { MaterialCode = materialcode });

        return result;
    }
}
