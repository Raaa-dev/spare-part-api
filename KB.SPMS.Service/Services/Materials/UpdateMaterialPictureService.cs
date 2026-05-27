using KB.SPMS.Service.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KB.SPMS.Service.Materials;

public class UpdateMaterialPictureService : SpmsCommandServiceBase<UpdateMaterialPictureRequest>
{
    public UpdateMaterialPictureService(SpmsDbContext db, IServiceProvider serviceProvider)
        : base(db, serviceProvider)
    {
    }

    protected override async Task<ActionResult> ExecuteAsync(UpdateMaterialPictureRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.ImageUrl))
        {
            return new BadRequestObjectResult(Failure("imageUrl is required."));
        }

        var material = await _db.materials
            .FirstOrDefaultAsync(item => item.code == request.MaterialCode);

        if (material is null)
        {
            return new NotFoundObjectResult(Failure($"Material '{request.MaterialCode}' was not found."));
        }

        material.image_url = request.ImageUrl.Trim();
        material.updated_at = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return new OkObjectResult(Success(new
        {
            material.id,
            material.code,
            material.image_url,
            material.updated_at
        }, "Material picture updated."));
    }
}
