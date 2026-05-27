using KB.SPMS.Service.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.SPMS.Service.Materials;

public class BulkUploadMaterialPicturesService : SpmsCommandServiceBase<BulkUploadMaterialPicturesRequest>
{
    public BulkUploadMaterialPicturesService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider)
    {
    }

    protected override async Task<ActionResult> ExecuteAsync(BulkUploadMaterialPicturesRequest request)
    {
        if (request.Items is null || request.Items.Count == 0)
        {
            return new BadRequestObjectResult(Failure("items is required and cannot be empty."));
        }

        var job = await EnqueueSapSyncJobAsync(
            "MATERIAL_PICTURE_BULK_UPLOAD",
            "PUSH",
            "MATERIAL",
            null,
            SerializeJson(new { requestedAtUtc = DateTime.UtcNow, total = request.Items.Count }),
            status: "PROCESSING");

        var materialCodes = request.Items
            .Where(item => !string.IsNullOrWhiteSpace(item.MaterialCode))
            .Select(item => item.MaterialCode.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        var materials = await _db.materials
            .Where(item => materialCodes.Contains(item.code))
            .ToDictionaryAsync(item => item.code, StringComparer.OrdinalIgnoreCase);

        var now = DateTime.UtcNow;
        var successCount = 0;
        var errors = new List<object>();

        for (var i = 0; i < request.Items.Count; i++)
        {
            var item = request.Items[i];
            var line = i + 1;

            if (string.IsNullOrWhiteSpace(item.MaterialCode))
            {
                errors.Add(new { Line = line, item.MaterialCode, Error = "materialCode is required." });
                continue;
            }

            if (string.IsNullOrWhiteSpace(item.ImageUrl))
            {
                errors.Add(new { Line = line, item.MaterialCode, Error = "imageUrl is required." });
                continue;
            }

            if (!materials.TryGetValue(item.MaterialCode.Trim(), out var material))
            {
                errors.Add(new { Line = line, item.MaterialCode, Error = "Material not found." });
                continue;
            }

            if (!request.OverwriteExisting && !string.IsNullOrWhiteSpace(material.image_url))
            {
                errors.Add(new { Line = line, item.MaterialCode, Error = "Image already exists and overwriteExisting=false." });
                continue;
            }

            material.image_url = item.ImageUrl.Trim();
            material.updated_at = now;
            successCount++;
        }

        await _db.SaveChangesAsync();

        var failedCount = errors.Count;
        var responsePayload = SerializeJson(new
        {
            JobId = job.id,
            Total = request.Items.Count,
            SuccessCount = successCount,
            FailedCount = failedCount,
            Errors = errors
        });

        job.status = failedCount == 0 ? "SUCCESS" : "FAILED";
        job.error_message = failedCount == 0 ? null : "Some material pictures failed to update.";
        job.response_payload = responsePayload;
        job.updated_at = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return new OkObjectResult(Success(new
        {
            JobId = job.id,
            job.status,
            Total = request.Items.Count,
            SuccessCount = successCount,
            FailedCount = failedCount
        }, "Bulk material picture upload processed."));
    }
}
