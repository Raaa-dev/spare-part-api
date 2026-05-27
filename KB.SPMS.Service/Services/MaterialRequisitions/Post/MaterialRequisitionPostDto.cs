using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Text.Json.Serialization;
using KB.SPMS.Service.Commons;

namespace KB.SPMS.Service.MaterialRequisitions.Post;

public class MaterialRequisitionPostRequest
{
    [Required]
    public string MrNo { get; set; } = string.Empty;

    [Required]
    [MaxLength(120)]
    public string IdempotencyKey { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Remarks { get; set; }

    public string? PostedByExternalUserId { get; set; }

    public string? PostedByName { get; set; }
}

public class MaterialRequisitionPostResponse : BaseResponse
{
    [JsonIgnore]
    public HttpStatusCode HttpStatusCode { get; set; } = HttpStatusCode.OK;

    public MaterialRequisitionPostResponseData Data { get; set; } = new();
}

public class MaterialRequisitionPostResponseData
{
    public string MrNo { get; set; } = string.Empty;

    public string MaterialRequisitionStatus { get; set; } = string.Empty;

    public string? SapGiNo { get; set; }

    public string CorrelationId { get; set; } = string.Empty;

    public string SyncStatus { get; set; } = string.Empty;

    public string IdempotencyState { get; set; } = "NEW";

    public string? Note { get; set; }
}
