using Asp.Versioning;
using KB.SPMS.API.Controllers;
using KB.SPMS.Service.Bins;
using KB.SPMS.Service.Commons;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KB.SPMS.API.Controllers.v1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}")]
[ApiExplorerSettings(GroupName = "v1")]
[Tags("Bins")]
public class BinsController : BaseController
{
    [HttpPost("bins/qr/export")]
    [Authorize(Roles = "Administrator,Spare Parts Team")]
    public async Task<IActionResult> Exportbinqr([FromBody] BinQrExportRequest? body = null)
    {
        var result = await RunAsync<ActionResult, ExportBinQrRequest>(
            new ExportBinQrRequest
            {
                BinCodes = body?.BinCodes,
                IncludeInactive = body?.IncludeInactive ?? false
            });

        return (IActionResult)result;
    }

    [HttpPost("bins/validate-scan")]
    [Authorize(Roles = "Administrator,Spare Parts Team,Engineer")]
    public async Task<ActionResult<BaseResponse>> Validatebinscan([FromBody] BinValidateRequest body)
    {
        var result = await RunAsync<ActionResult, ValidateBinScanRequest>(
            new ValidateBinScanRequest
            {
                MaterialCode = body.MaterialCode,
                ExpectedBinCode = body.ExpectedBinCode,
                ScannedBinCode = body.ScannedBinCode
            });

        return result;
    }

    [HttpGet("bins/{binCode}")]
    [Authorize(Roles = "Administrator,Spare Parts Team,Engineer,Engineer Supervisor")]
    public async Task<ActionResult<BaseResponse>> Getbinbycode([FromRoute] string bincode)
    {
        var result = await RunAsync<ActionResult, GetBinByCodeRequest>(new GetBinByCodeRequest
        {
            BinCode = bincode
        });

        return result;
    }
}
