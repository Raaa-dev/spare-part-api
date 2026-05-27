using System.Data;
using System.Net;
using KB.SPMS.Service.Enums;
using KB.SPMS.Service.Middlewares;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace KB.SPMS.Service.MaterialRequisitions.Post;

public class MaterialRequisitionWriteRepository : IMaterialRequisitionWriteRepository
{
    private const string JobType = "MR_POST_DIRECT";
    private const string EntityType = "MATERIAL_REQUISITION";
    private readonly IConfiguration _configuration;

    public MaterialRequisitionWriteRepository(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task<MaterialRequisitionRecord?> GetByMrNoAsync(
        string mrNo,
        CancellationToken cancellationToken = default)
    {
        await using var connection = await OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand(
            """
            SELECT id, mr_no, status, gi_no
            FROM material_requisitions
            WHERE mr_no = @mrNo
            LIMIT 1;
            """,
            connection);

        command.Parameters.AddWithValue("mrNo", mrNo);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        if (!await reader.ReadAsync(cancellationToken))
        {
            return null;
        }

        return new MaterialRequisitionRecord
        {
            Id = reader.GetInt64(0),
            MrNo = reader.GetString(1),
            Status = reader.GetString(2),
            GiNo = reader.IsDBNull(3) ? null : reader.GetString(3)
        };
    }

    public async Task<SapSyncJobRecord?> GetLatestJobByIdempotencyAsync(
        string mrNo,
        string idempotencyKey,
        CancellationToken cancellationToken = default)
    {
        await using var connection = await OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand(
            """
            SELECT id, status, response_payload::text, error_message
            FROM sap_sync_jobs
            WHERE job_type = @jobType
              AND entity_type = @entityType
              AND request_payload ->> 'mrNo' = @mrNo
              AND request_payload ->> 'idempotencyKey' = @idempotencyKey
            ORDER BY id DESC
            LIMIT 1;
            """,
            connection);

        command.Parameters.AddWithValue("jobType", JobType);
        command.Parameters.AddWithValue("entityType", EntityType);
        command.Parameters.AddWithValue("mrNo", mrNo);
        command.Parameters.AddWithValue("idempotencyKey", idempotencyKey);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        if (!await reader.ReadAsync(cancellationToken))
        {
            return null;
        }

        return new SapSyncJobRecord
        {
            Id = reader.GetInt64(0),
            Status = reader.GetString(1),
            ResponsePayloadJson = reader.IsDBNull(2) ? null : reader.GetString(2),
            ErrorMessage = reader.IsDBNull(3) ? null : reader.GetString(3)
        };
    }

    public async Task<long> CreateProcessingJobAsync(
        long materialRequisitionId,
        string requestPayloadJson,
        CancellationToken cancellationToken = default)
    {
        await using var connection = await OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand(
            """
            INSERT INTO sap_sync_jobs (
                job_type,
                direction,
                entity_type,
                entity_id,
                status,
                request_payload,
                created_at,
                updated_at
            )
            VALUES (
                @jobType,
                'PUSH',
                @entityType,
                @entityId,
                'PROCESSING',
                CAST(@requestPayload AS jsonb),
                NOW(),
                NOW()
            )
            RETURNING id;
            """,
            connection);

        command.Parameters.AddWithValue("jobType", JobType);
        command.Parameters.AddWithValue("entityType", EntityType);
        command.Parameters.AddWithValue("entityId", materialRequisitionId);
        command.Parameters.AddWithValue("requestPayload", requestPayloadJson);

        var result = await command.ExecuteScalarAsync(cancellationToken);
        return Convert.ToInt64(result);
    }

    public async Task MarkJobFailedAsync(
        long sapSyncJobId,
        string errorMessage,
        string? responsePayloadJson,
        CancellationToken cancellationToken = default)
    {
        await using var connection = await OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand(
            """
            UPDATE sap_sync_jobs
            SET status = 'FAILED',
                error_message = @errorMessage,
                response_payload = CASE
                    WHEN @responsePayload IS NULL THEN response_payload
                    ELSE CAST(@responsePayload AS jsonb)
                END,
                updated_at = NOW()
            WHERE id = @id;
            """,
            connection);

        command.Parameters.AddWithValue("id", sapSyncJobId);
        command.Parameters.AddWithValue("errorMessage", errorMessage);
        command.Parameters.AddWithValue("responsePayload", (object?)responsePayloadJson ?? DBNull.Value);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task MarkJobPendingVerifyAsync(
        long sapSyncJobId,
        string message,
        string? responsePayloadJson,
        CancellationToken cancellationToken = default)
    {
        await using var connection = await OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand(
            """
            UPDATE sap_sync_jobs
            SET status = 'RETRY',
                retry_count = retry_count + 1,
                next_retry_at = NOW() + INTERVAL '2 minute',
                error_message = @errorMessage,
                response_payload = CASE
                    WHEN @responsePayload IS NULL THEN response_payload
                    ELSE CAST(@responsePayload AS jsonb)
                END,
                updated_at = NOW()
            WHERE id = @id;
            """,
            connection);

        command.Parameters.AddWithValue("id", sapSyncJobId);
        command.Parameters.AddWithValue("errorMessage", message);
        command.Parameters.AddWithValue("responsePayload", (object?)responsePayloadJson ?? DBNull.Value);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task FinalizeSuccessAsync(
        long materialRequisitionId,
        long sapSyncJobId,
        string sapGiNo,
        long? postedByUserId,
        string? materialRequisitionSapResponseJson,
        string? sapSyncResponsePayloadJson,
        CancellationToken cancellationToken = default)
    {
        await using var connection = await OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        try
        {
            await using (var updateMaterialRequisition = new NpgsqlCommand(
                             """
                             UPDATE material_requisitions
                             SET status = 'POSTED',
                                 gi_no = @sapGiNo,
                                 sap_gi_no = @sapGiNo,
                                 sap_response = CASE
                                     WHEN @sapResponse IS NULL THEN sap_response
                                     ELSE CAST(@sapResponse AS jsonb)
                                 END,
                                 posted_by_user_id = @postedByUserId,
                                 posted_at = NOW(),
                                 updated_at = NOW()
                             WHERE id = @materialRequisitionId
                               AND status IN ('RECEIVED', 'POSTED');
                             """,
                             connection,
                             transaction))
            {
                updateMaterialRequisition.Parameters.AddWithValue("materialRequisitionId", materialRequisitionId);
                updateMaterialRequisition.Parameters.AddWithValue("sapGiNo", sapGiNo);
                updateMaterialRequisition.Parameters.AddWithValue(
                    "postedByUserId",
                    (object?)postedByUserId ?? DBNull.Value);
                updateMaterialRequisition.Parameters.AddWithValue(
                    "sapResponse",
                    (object?)materialRequisitionSapResponseJson ?? DBNull.Value);

                var affected = await updateMaterialRequisition.ExecuteNonQueryAsync(cancellationToken);

                if (affected == 0)
                {
                    throw new ApiException(
                        "Material requisition is not in a valid state for posting.",
                        ErrorCodes.Conflict,
                        HttpStatusCode.Conflict);
                }
            }

            await using (var updateJob = new NpgsqlCommand(
                             """
                             UPDATE sap_sync_jobs
                             SET status = 'SUCCESS',
                                 error_message = NULL,
                                 response_payload = CASE
                                     WHEN @responsePayload IS NULL THEN response_payload
                                     ELSE CAST(@responsePayload AS jsonb)
                                 END,
                                 updated_at = NOW()
                             WHERE id = @sapSyncJobId;
                             """,
                             connection,
                             transaction))
            {
                updateJob.Parameters.AddWithValue("sapSyncJobId", sapSyncJobId);
                updateJob.Parameters.AddWithValue(
                    "responsePayload",
                    (object?)sapSyncResponsePayloadJson ?? DBNull.Value);
                await updateJob.ExecuteNonQueryAsync(cancellationToken);
            }

            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<long?> TryGetUserIdByExternalUserIdAsync(
        string? externalUserId,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(externalUserId))
        {
            return null;
        }

        await using var connection = await OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand(
            """
            SELECT id
            FROM app_users
            WHERE external_user_id = @externalUserId
              AND is_active = TRUE
            LIMIT 1;
            """,
            connection);

        command.Parameters.AddWithValue("externalUserId", externalUserId);

        var result = await command.ExecuteScalarAsync(cancellationToken);
        if (result is null || result == DBNull.Value)
        {
            return null;
        }

        return Convert.ToInt64(result);
    }

    private async Task<NpgsqlConnection> OpenConnectionAsync(CancellationToken cancellationToken)
    {
        var connectionString = _configuration.GetConnectionString("Postgres");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new ApiException(
                "PostgreSQL connection is not configured. Missing ConnectionStrings:Postgres.",
                ErrorCodes.InternalError,
                HttpStatusCode.InternalServerError);
        }

        var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        return connection;
    }
}
