using DPV.Domain.Entities;
using DPV.Infrastructure.Persistence.MongoDB.Documents;
using MongoDB.Bson;

namespace DPV.Infrastructure.Persistence.MongoDB.Mappings;

internal static class IdentityDocumentMapper
{
    public static ObjectId ParseObjectId(string id, string paramName)
    {
        if (!ObjectId.TryParse(id, out var objectId))
        {
            throw new ArgumentException($"Giá trị ObjectId không hợp lệ cho '{paramName}'.", paramName);
        }

        return objectId;
    }

    public static TaiKhoanDocument ToDocument(Account account) => new()
    {
        Id = ParseObjectId(account.Id, nameof(account.Id)),
        TenDangNhap = account.Username,
        Email = account.Email,
        PasswordHash = account.PasswordHash,
        TrangThai = account.Status,
        LanDangNhapCuoi = account.LastLoginAtUtc,
        NgayTao = account.CreatedAtUtc,
        NgayCapNhat = account.UpdatedAtUtc,
        EmailDaXacThuc = account.IsEmailVerified,
        SoDienThoai = account.PhoneNumber,
        SoLanDangNhapThatBai = account.FailedLoginCount,
        KhoaDen = account.LockedUntilUtc
    };

    public static Account ToDomain(TaiKhoanDocument doc) => new(
        id: doc.Id.ToString(),
        username: doc.TenDangNhap,
        email: doc.Email,
        passwordHash: doc.PasswordHash,
        status: doc.TrangThai,
        isEmailVerified: doc.EmailDaXacThuc ?? false,
        phoneNumber: doc.SoDienThoai,
        failedLoginCount: doc.SoLanDangNhapThatBai ?? 0,
        lockedUntilUtc: doc.KhoaDen,
        lastLoginAtUtc: doc.LanDangNhapCuoi,
        createdAtUtc: doc.NgayTao,
        updatedAtUtc: doc.NgayCapNhat);

    public static Role ToDomain(VaiTroDocument doc) => new(
        id: doc.Id.ToString(),
        code: doc.MaVaiTro,
        name: doc.TenVaiTro,
        description: doc.MoTa);

    public static TaiKhoanVaiTroDocument ToDocument(AccountRoleAssignment assignment) => new()
    {
        Id = ParseObjectId(assignment.Id, nameof(assignment.Id)),
        TaiKhoanId = ParseObjectId(assignment.AccountId, nameof(assignment.AccountId)),
        VaiTroId = ParseObjectId(assignment.RoleId, nameof(assignment.RoleId)),
        NgayGan = assignment.AssignedAtUtc,
        NgayKetThuc = assignment.EndedAtUtc,
        NguoiGanId = string.IsNullOrWhiteSpace(assignment.AssignedByAccountId)
            ? null
            : ParseObjectId(assignment.AssignedByAccountId, nameof(assignment.AssignedByAccountId)),
        LyDo = assignment.Reason
    };
}
