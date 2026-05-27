using System.Net;
using System.Text.Json;
using KB.SPMS.Service.Enums;
using KB.SPMS.Service.Middlewares;
using KB.SPMS.Service.Sap;

namespace KB.SPMS.Service.MaterialRequisitions.Post;

public class PostMaterialRequisitionService
    : BaseCommandService<MaterialRequisitionPostResponse, MaterialRequisitionPostRequest>
{
    private readonly IMaterialRequisitionWriteRepository _repository;
    private readonly ISapMaterialRequisitionClient _sapClient;

    public PostMaterialRequisitionService(
        IMaterialRequisitionWriteRepository repository,
        ISapMaterialRequisitionClient sapClient,
        IServiceProvider serviceProvider)
        : base(serviceProvider)
    {
        _repository = repository;
        _sapClient = sapClient;
    }

    protected override async Task<MaterialRequisitionPostResponse> ExecuteAsync(MaterialRequisitionPostRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.MrNo))
        {
            throw new ApiException("MR No is required.", ErrorCodes.ValidationError, HttpStatusCode.BadRequest);
        }

        if (string.IsNullOrWhiteSpace(request.IdempotencyKey))
        {
            throw new ApiException(
                "Idempotency key is required.",
                ErrorCodes.ValidationError,
                HttpStatusCode.BadRequest);
        }

        var mrNo = request.MrNo.Trim();
        var idempotencyKey = request.IdempotencyKey.Trim();

        var materialRequisition = await _repository.GetByMrNoAsync(mrNo);
        if (materialRequisition is null)
        {
            throw new ApiException(
                $"Material requisition '{mrNo}' was not found.",
                ErrorCodes.NotFound,
                HttpStatusCode.NotFound);
        }

        if (string.Equals(materialRequisition.Status, "POSTED", StringComparison.OrdinalIgnoreCase))
        {
            return CreatePostedResponse(
                materialRequisition.MrNo,
                materialRequisition.GiNo,
                "LOCAL-ALREADY-POSTED",
                true);
        }

        var existingJob = await _repository.GetLatestJobByIdempotencyAsync(mrNo, idempotencyKey);
        if (existingJob is not null)
        {
            return BuildIdempotentResponse(materialRequisition, existingJob);
        }

        if (!string.Equals(materialRequisition.Status, "RECEIVED", StringComparison.OrdinalIgnoreCase))
        {
            throw new ApiException(
                $"Material requisition '{mrNo}' must be in RECEIVED status before posting.",
                ErrorCodes.Conflict,
                HttpStatusCode.Conflict);
        }

        var correlationId = Guid.NewGuid().ToString("N");
        var requestPayload = JsonSerializer.Serialize(new
        {
            mrNo,
            idempotencyKey,
            request.Remarks,
            request.PostedByExternalUserId,
            request.PostedByName,
            correlationId,
            requestedAtUtc = DateTimeOffset.UtcNow
        });

        var sapSyncJobId = await _repository.CreateProcessingJobAsync(materialRequisition.Id, requestPayload);

        var sapRequest = new SapMaterialRequisitionPostRequest
        {
            CorrelationId = correlationId,
            IdempotencyKey = idempotencyKey,
            MrNo = mrNo,
            Remarks = request.Remarks,
            PostedBy = request.PostedByName ?? request.PostedByExternalUserId
        };

        var sapResult = await _sapClient.PostMaterialRequisitionAsync(sapRequest);
        var postedByUserId = await _repository.TryGetUserIdByExternalUserIdAsync(request.PostedByExternalUserId);

        if (sapResult.Outcome == SapCallOutcome.Success)
        {
            var sapGiNo = string.IsNullOrWhiteSpace(sapResult.SapGiNo)
                ? $"UNKNOWN-GI-{DateTimeOffset.UtcNow:yyyyMMddHHmmss}"
                : sapResult.SapGiNo;

            var response = CreatePostedResponse(mrNo, sapGiNo, correlationId, false);
            response.Message = sapResult.Message;

            var responsePayload = JsonSerializer.Serialize(response.Data);

            await _repository.FinalizeSuccessAsync(
                materialRequisition.Id,
                sapSyncJobId,
                sapGiNo,
                postedByUserId,
                sapResult.RawResponse,
                responsePayload);

            return response;
        }

        if (sapResult.Outcome == SapCallOutcome.BusinessError)
        {
            await _repository.MarkJobFailedAsync(sapSyncJobId, sapResult.Message, sapResult.RawResponse);
            throw new ApiException(sapResult.Message, ErrorCodes.BadRequest, HttpStatusCode.BadRequest);
        }

        await _repository.MarkJobPendingVerifyAsync(sapSyncJobId, sapResult.Message, sapResult.RawResponse);

        return new MaterialRequisitionPostResponse
        {
            Success = true,
            Message = "SAP result is pending verification.",
            HttpStatusCode = HttpStatusCode.Accepted,
            Data = new MaterialRequisitionPostResponseData
            {
                MrNo = mrNo,
                MaterialRequisitionStatus = materialRequisition.Status,
                SapGiNo = null,
                CorrelationId = correlationId,
                SyncStatus = "PENDING_VERIFY",
                IdempotencyState = "NEW",
                Note = sapResult.Message
            }
        };
    }

    private static MaterialRequisitionPostResponse BuildIdempotentResponse(
        MaterialRequisitionRecord materialRequisition,
        SapSyncJobRecord existingJob)
    {
        if (string.Equals(existingJob.Status, "SUCCESS", StringComparison.OrdinalIgnoreCase))
        {
            if (!string.IsNullOrWhiteSpace(existingJob.ResponsePayloadJson))
            {
                try
                {
                    var data = JsonSerializer.Deserialize<MaterialRequisitionPostResponseData>(
                                   existingJob.ResponsePayloadJson) ??
                               new MaterialRequisitionPostResponseData();

                    data.IdempotencyState = "REPLAY";

                    return new MaterialRequisitionPostResponse
                    {
                        Success = true,
                        Message = "Idempotent replay.",
                        HttpStatusCode = HttpStatusCode.OK,
                        Data = data
                    };
                }
                catch (JsonException)
                {
                    // Fallback to reconstructed response.
                }
            }

            return CreatePostedResponse(
                materialRequisition.MrNo,
                materialRequisition.GiNo,
                "REPLAY-UNKNOWN-CORRELATION",
                true);
        }

        if (string.Equals(existingJob.Status, "RETRY", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(existingJob.Status, "PROCESSING", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(existingJob.Status, "PENDING", StringComparison.OrdinalIgnoreCase))
        {
            return new MaterialRequisitionPostResponse
            {
                Success = true,
                Message = "A request with this idempotency key is still being processed.",
                HttpStatusCode = HttpStatusCode.Accepted,
                Data = new MaterialRequisitionPostResponseData
                {
                    MrNo = materialRequisition.MrNo,
                    MaterialRequisitionStatus = materialRequisition.Status,
                    CorrelationId = $"JOB-{existingJob.Id}",
                    SyncStatus = "PENDING_VERIFY",
                    IdempotencyState = "REPLAY",
                    Note = existingJob.ErrorMessage
                }
            };
        }

        throw new ApiException(
            existingJob.ErrorMessage ?? "Previous request with the same idempotency key failed.",
            ErrorCodes.Conflict,
            HttpStatusCode.Conflict);
    }

    private static MaterialRequisitionPostResponse CreatePostedResponse(
        string mrNo,
        string? sapGiNo,
        string correlationId,
        bool isReplay)
    {
        return new MaterialRequisitionPostResponse
        {
            Success = true,
            Message = "Material requisition posted to SAP.",
            HttpStatusCode = HttpStatusCode.OK,
            Data = new MaterialRequisitionPostResponseData
            {
                MrNo = mrNo,
                MaterialRequisitionStatus = "POSTED",
                SapGiNo = sapGiNo,
                CorrelationId = correlationId,
                SyncStatus = "POSTED",
                IdempotencyState = isReplay ? "REPLAY" : "NEW"
            }
        };
    }
}
