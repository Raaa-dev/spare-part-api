using KB.SPMS.Service.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.SPMS.Service.Materials;

public class GetMaterialPictureUploadResultService : SpmsCommandServiceBase<GetMaterialPictureUploadResultRequest>
{
    public GetMaterialPictureUploadResultService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider)
    {
    }

    protected override async Task<ActionResult> ExecuteAsync(GetMaterialPictureUploadResultRequest request)
    {
        var job = await _db.sap_sync_jobs
            .AsNoTracking()
            .FirstOrDefaultAsync(item =>
                item.id == request.JobId &&
                item.job_type == "MATERIAL_PICTURE_BULK_UPLOAD");

        if (job is null)
        {
            return new NotFoundObjectResult(Failure($"Upload job '{request.JobId}' was not found."));
        }

        object? parsedResult = null;
        if (!string.IsNullOrWhiteSpace(job.response_payload))
        {
            parsedResult = TryDeserializeObject(job.response_payload);
        }

        return new OkObjectResult(Success(new
        {
            JobId = job.id,
            JobType = job.job_type,
            job.status,
            job.error_message,
            Result = parsedResult,
            job.created_at,
            job.updated_at
        }));
    }
}
