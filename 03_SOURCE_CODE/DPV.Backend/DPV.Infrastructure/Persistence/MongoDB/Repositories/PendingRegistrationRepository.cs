using DPV.Application.Common.Interfaces;
using DPV.Domain.Entities;
using DPV.Infrastructure.Persistence.MongoDB.Configuration;
using DPV.Infrastructure.Persistence.MongoDB.Documents;
using DPV.Infrastructure.Persistence.MongoDB.Mappings;
using MongoDB.Bson;
using MongoDB.Driver;

namespace DPV.Infrastructure.Persistence.MongoDB.Repositories;

public sealed class PendingRegistrationRepository : IPendingRegistrationRepository
{
    private const int DuplicateKeyErrorCode = 11000;
    private readonly MongoDbContext _context;

    public PendingRegistrationRepository(MongoDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public string GenerateId() => ObjectId.GenerateNewId().ToString();

    public async Task<PendingRegistration?> GetByEmailAsync(
        string normalizedEmail,
        CancellationToken cancellationToken = default)
    {
        var filter = Builders<DangKyChoXacMinhDocument>.Filter.Eq(x => x.Email, normalizedEmail);
        var session = MongoTransactionContext.CurrentSession;

        var doc = session is not null
            ? await _context.DangKyChoXacMinh.Find(session, filter).FirstOrDefaultAsync(cancellationToken)
            : await _context.DangKyChoXacMinh.Find(filter).FirstOrDefaultAsync(cancellationToken);

        return doc is null ? null : IdentityDocumentMapper.ToDomain(doc);
    }

    public async Task<bool> TryCreateAsync(
        PendingRegistration pendingRegistration,
        CancellationToken cancellationToken = default)
    {
        var doc = IdentityDocumentMapper.ToDocument(pendingRegistration);
        var session = MongoTransactionContext.CurrentSession;

        try
        {
            if (session is not null)
            {
                await _context.DangKyChoXacMinh.InsertOneAsync(session, doc, cancellationToken: cancellationToken);
            }
            else
            {
                await _context.DangKyChoXacMinh.InsertOneAsync(doc, cancellationToken: cancellationToken);
            }

            return true;
        }
        catch (MongoWriteException ex) when (ex.WriteError?.Code == DuplicateKeyErrorCode)
        {
            return false;
        }
    }

    public async Task MarkInitialSendSucceededAsync(
        string pendingId,
        DateTime resendAvailableAtUtc,
        DateTime updatedAtUtc,
        CancellationToken cancellationToken = default)
    {
        var objectId = IdentityDocumentMapper.ParseObjectId(pendingId, nameof(pendingId));
        var filter = Builders<DangKyChoXacMinhDocument>.Filter.And(
            Builders<DangKyChoXacMinhDocument>.Filter.Eq(x => x.Id, objectId),
            Builders<DangKyChoXacMinhDocument>.Filter.Eq(x => x.TrangThaiGuiOtp, PendingRegistration.DeliveryStatusSending));

        var update = Builders<DangKyChoXacMinhDocument>.Update
            .Set(x => x.TrangThaiGuiOtp, PendingRegistration.DeliveryStatusSent)
            .Set(x => x.SoLanGuiOtp, 1)
            .Set(x => x.ThoiGianGuiLaiTiepTheo, resendAvailableAtUtc)
            .Set(x => x.NgayCapNhat, updatedAtUtc);

        await _context.DangKyChoXacMinh.UpdateOneAsync(filter, update, cancellationToken: cancellationToken);
    }

    public async Task DeleteByIdAsync(
        string pendingId,
        CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(pendingId, out var objectId))
        {
            return;
        }

        var filter = Builders<DangKyChoXacMinhDocument>.Filter.Eq(x => x.Id, objectId);
        var session = MongoTransactionContext.CurrentSession;

        if (session is not null)
        {
            await _context.DangKyChoXacMinh.DeleteOneAsync(session, filter, cancellationToken: cancellationToken);
        }
        else
        {
            await _context.DangKyChoXacMinh.DeleteOneAsync(filter, cancellationToken: cancellationToken);
        }
    }

    public async Task<bool> DeleteIfExpiredByEmailAsync(
        string normalizedEmail,
        DateTime utcNow,
        CancellationToken cancellationToken = default)
    {
        var filter = Builders<DangKyChoXacMinhDocument>.Filter.And(
            Builders<DangKyChoXacMinhDocument>.Filter.Eq(x => x.Email, normalizedEmail),
            Builders<DangKyChoXacMinhDocument>.Filter.Lte(x => x.ThoiGianHetHan, utcNow));

        var result = await _context.DangKyChoXacMinh.DeleteOneAsync(filter, cancellationToken);
        return result.DeletedCount > 0;
    }

    public async Task<PendingRegistration?> TryBeginResendAsync(
        string pendingId,
        string expectedOtpHash,
        DateTime expectedUpdatedAtUtc,
        string newOtpHash,
        DateTime newOtpExpiresAtUtc,
        string? backupOtpHash,
        DateTime? backupOtpExpiresAtUtc,
        int? backupFailedAttempts,
        int maxSendsPerHour,
        DateTime utcNow,
        DateTime staleLockCutoffUtc,
        CancellationToken cancellationToken = default)
    {
        var objectId = IdentityDocumentMapper.ParseObjectId(pendingId, nameof(pendingId));

        var notActivelySendingFilter = Builders<DangKyChoXacMinhDocument>.Filter.Or(
            Builders<DangKyChoXacMinhDocument>.Filter.Ne(x => x.TrangThaiGuiOtp, PendingRegistration.DeliveryStatusSending),
            Builders<DangKyChoXacMinhDocument>.Filter.Lte(x => x.NgayCapNhat, staleLockCutoffUtc));

        var filter = Builders<DangKyChoXacMinhDocument>.Filter.And(
            Builders<DangKyChoXacMinhDocument>.Filter.Eq(x => x.Id, objectId),
            Builders<DangKyChoXacMinhDocument>.Filter.Eq(x => x.OtpHash, expectedOtpHash),
            Builders<DangKyChoXacMinhDocument>.Filter.Gt(x => x.ThoiGianHetHan, utcNow),
            Builders<DangKyChoXacMinhDocument>.Filter.Lte(x => x.ThoiGianGuiLaiTiepTheo, utcNow),
            Builders<DangKyChoXacMinhDocument>.Filter.Lt(x => x.SoLanGuiOtp, maxSendsPerHour),
            notActivelySendingFilter);

        var update = Builders<DangKyChoXacMinhDocument>.Update
            .Set(x => x.OtpHash, newOtpHash)
            .Set(x => x.ThoiGianHetHanOtp, newOtpExpiresAtUtc)
            .Set(x => x.SoLanNhapSai, 0)
            .Set(x => x.TrangThaiGuiOtp, PendingRegistration.DeliveryStatusSending)
            .Set(x => x.OtpHashTruoc, backupOtpHash)
            .Set(x => x.ThoiGianHetHanOtpTruoc, backupOtpExpiresAtUtc)
            .Set(x => x.SoLanNhapSaiTruoc, backupFailedAttempts)
            .Set(x => x.NgayCapNhat, utcNow);

        var options = new FindOneAndUpdateOptions<DangKyChoXacMinhDocument>
        {
            ReturnDocument = ReturnDocument.After
        };

        var updated = await _context.DangKyChoXacMinh.FindOneAndUpdateAsync(filter, update, options, cancellationToken);
        return updated is null ? null : IdentityDocumentMapper.ToDomain(updated);
    }

    public async Task CompleteResendSuccessAsync(
        string pendingId,
        string expectedNewOtpHash,
        DateTime resendAvailableAtUtc,
        DateTime updatedAtUtc,
        CancellationToken cancellationToken = default)
    {
        var objectId = IdentityDocumentMapper.ParseObjectId(pendingId, nameof(pendingId));

        var filter = Builders<DangKyChoXacMinhDocument>.Filter.And(
            Builders<DangKyChoXacMinhDocument>.Filter.Eq(x => x.Id, objectId),
            Builders<DangKyChoXacMinhDocument>.Filter.Eq(x => x.OtpHash, expectedNewOtpHash),
            Builders<DangKyChoXacMinhDocument>.Filter.Eq(x => x.TrangThaiGuiOtp, PendingRegistration.DeliveryStatusSending));

        var update = Builders<DangKyChoXacMinhDocument>.Update
            .Set(x => x.TrangThaiGuiOtp, PendingRegistration.DeliveryStatusSent)
            .Inc(x => x.SoLanGuiOtp, 1)
            .Set(x => x.ThoiGianGuiLaiTiepTheo, resendAvailableAtUtc)
            .Set(x => x.OtpHashTruoc, null)
            .Set(x => x.ThoiGianHetHanOtpTruoc, null)
            .Set(x => x.SoLanNhapSaiTruoc, null)
            .Set(x => x.NgayCapNhat, updatedAtUtc);

        await _context.DangKyChoXacMinh.UpdateOneAsync(filter, update, cancellationToken: cancellationToken);
    }

    public async Task RollbackResendFailureAsync(
        string pendingId,
        string expectedNewOtpHash,
        string? restoredOtpHash,
        DateTime? restoredOtpExpiresAtUtc,
        int? restoredFailedAttempts,
        DateTime updatedAtUtc,
        CancellationToken cancellationToken = default)
    {
        var objectId = IdentityDocumentMapper.ParseObjectId(pendingId, nameof(pendingId));

        var filter = Builders<DangKyChoXacMinhDocument>.Filter.And(
            Builders<DangKyChoXacMinhDocument>.Filter.Eq(x => x.Id, objectId),
            Builders<DangKyChoXacMinhDocument>.Filter.Eq(x => x.OtpHash, expectedNewOtpHash),
            Builders<DangKyChoXacMinhDocument>.Filter.Eq(x => x.TrangThaiGuiOtp, PendingRegistration.DeliveryStatusSending));

        UpdateDefinition<DangKyChoXacMinhDocument> update;
        if (!string.IsNullOrWhiteSpace(restoredOtpHash) && restoredOtpExpiresAtUtc.HasValue)
        {
            update = Builders<DangKyChoXacMinhDocument>.Update
                .Set(x => x.OtpHash, restoredOtpHash)
                .Set(x => x.ThoiGianHetHanOtp, restoredOtpExpiresAtUtc.Value)
                .Set(x => x.SoLanNhapSai, restoredFailedAttempts ?? 0)
                .Set(x => x.TrangThaiGuiOtp, PendingRegistration.DeliveryStatusFailed)
                .Set(x => x.OtpHashTruoc, null)
                .Set(x => x.ThoiGianHetHanOtpTruoc, null)
                .Set(x => x.SoLanNhapSaiTruoc, null)
                .Set(x => x.NgayCapNhat, updatedAtUtc);
        }
        else
        {
            // No valid previous OTP existed; expire the undelivered new OTP immediately so it can never be used.
            update = Builders<DangKyChoXacMinhDocument>.Update
                .Set(x => x.ThoiGianHetHanOtp, updatedAtUtc.AddSeconds(-1))
                .Set(x => x.TrangThaiGuiOtp, PendingRegistration.DeliveryStatusFailed)
                .Set(x => x.OtpHashTruoc, null)
                .Set(x => x.ThoiGianHetHanOtpTruoc, null)
                .Set(x => x.SoLanNhapSaiTruoc, null)
                .Set(x => x.NgayCapNhat, updatedAtUtc);
        }

        await _context.DangKyChoXacMinh.UpdateOneAsync(filter, update, cancellationToken: cancellationToken);
    }

    public async Task<int> IncrementFailedAttemptsAsync(
        string pendingId,
        string expectedOtpHash,
        DateTime updatedAtUtc,
        CancellationToken cancellationToken = default)
    {
        var objectId = IdentityDocumentMapper.ParseObjectId(pendingId, nameof(pendingId));

        var filter = Builders<DangKyChoXacMinhDocument>.Filter.And(
            Builders<DangKyChoXacMinhDocument>.Filter.Eq(x => x.Id, objectId),
            Builders<DangKyChoXacMinhDocument>.Filter.Eq(x => x.OtpHash, expectedOtpHash));

        var update = Builders<DangKyChoXacMinhDocument>.Update
            .Inc(x => x.SoLanNhapSai, 1)
            .Set(x => x.NgayCapNhat, updatedAtUtc);

        var options = new FindOneAndUpdateOptions<DangKyChoXacMinhDocument>
        {
            ReturnDocument = ReturnDocument.After
        };

        var updated = await _context.DangKyChoXacMinh.FindOneAndUpdateAsync(filter, update, options, cancellationToken);
        return updated?.SoLanNhapSai ?? 0;
    }

    public async Task<PendingRegistration?> FindOneAndDeleteForVerificationAsync(
        string pendingId,
        string expectedOtpHash,
        DateTime utcNow,
        int maxFailedAttempts,
        CancellationToken cancellationToken = default)
    {
        var objectId = IdentityDocumentMapper.ParseObjectId(pendingId, nameof(pendingId));

        var filter = Builders<DangKyChoXacMinhDocument>.Filter.And(
            Builders<DangKyChoXacMinhDocument>.Filter.Eq(x => x.Id, objectId),
            Builders<DangKyChoXacMinhDocument>.Filter.Eq(x => x.OtpHash, expectedOtpHash),
            Builders<DangKyChoXacMinhDocument>.Filter.Gt(x => x.ThoiGianHetHan, utcNow),
            Builders<DangKyChoXacMinhDocument>.Filter.Gt(x => x.ThoiGianHetHanOtp, utcNow),
            Builders<DangKyChoXacMinhDocument>.Filter.Lt(x => x.SoLanNhapSai, maxFailedAttempts));

        var session = MongoTransactionContext.CurrentSession;

        var deleted = session is not null
            ? await _context.DangKyChoXacMinh.FindOneAndDeleteAsync(session, filter, cancellationToken: cancellationToken)
            : await _context.DangKyChoXacMinh.FindOneAndDeleteAsync(filter, cancellationToken: cancellationToken);

        return deleted is null ? null : IdentityDocumentMapper.ToDomain(deleted);
    }
}
