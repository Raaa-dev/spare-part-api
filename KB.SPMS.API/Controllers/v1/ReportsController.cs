using Asp.Versioning;
using KB.SPMS.API.Controllers;
using KB.SPMS.Service.Commons;
using KB.SPMS.Service.Reports;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KB.SPMS.API.Controllers.v1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}")]
[ApiExplorerSettings(GroupName = "v1")]
[Tags("Reports")]
public class ReportsController : BaseController
{
    [HttpGet("reports/dashboard")]
    [Authorize(Roles = "Administrator,Spare Parts Team,Engineer Supervisor")]
    public async Task<ActionResult<BaseResponse>> Getdashboardreport()
    {
        var result = await RunAsync<ActionResult, GetDashboardReportRequest>(new GetDashboardReportRequest());
        return result;
    }

    [HttpGet("reports/inventory-levels")]
    [Authorize(Roles = "Administrator,Spare Parts Team,Engineer Supervisor")]
    public async Task<ActionResult<BaseResponse>> Getinventorylevelsreport()
    {
        var result = await RunAsync<ActionResult, GetInventoryLevelsReportRequest>(new GetInventoryLevelsReportRequest());
        return result;
    }

    [HttpGet("reports/material-consumption")]
    [Authorize(Roles = "Administrator,Spare Parts Team,Engineer Supervisor")]
    public async Task<ActionResult<BaseResponse>> Getmaterialconsumptionreport()
    {
        var result = await RunAsync<ActionResult, GetMaterialConsumptionReportRequest>(new GetMaterialConsumptionReportRequest());
        return result;
    }

    [HttpGet("reports/stock-movement")]
    [Authorize(Roles = "Administrator,Spare Parts Team,Engineer Supervisor")]
    public async Task<ActionResult<BaseResponse>> Getstockmovementreport()
    {
        var result = await RunAsync<ActionResult, GetStockMovementReportRequest>(new GetStockMovementReportRequest());
        return result;
    }
}
