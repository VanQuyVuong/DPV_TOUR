using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Domain.Entities;
using DPV.Infrastructure.Persistence.MongoDB.Configuration;
using DPV.Infrastructure.Persistence.MongoDB.Documents;
using MongoDB.Bson;
using MongoDB.Driver;

namespace DPV.Infrastructure.Persistence.MongoDB.Repositories;

public sealed class AdminCrudRepository : IAdminCrudRepository
{
    private readonly MongoDbContext _context;

    public AdminCrudRepository(MongoDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<AdminAccountCrudResultDto> CreateAccountAsync(
        CreateAdminAccountRecord record,
        CancellationToken cancellationToken = default)
    {
        var session = MongoTransactionContext.CurrentSession;

        var usernameExists = await _context.TaiKhoan.CountDocumentsAsync(
            Builders<TaiKhoanDocument>.Filter.Eq(x => x.TenDangNhap, record.Username),
            cancellationToken: cancellationToken) > 0;
        if (usernameExists)
        {
            throw new ConflictAppException("USERNAME_EXISTS", $"Tên đăng nhập '{record.Username}' đã tồn tại.");
        }

        var emailExists = await _context.TaiKhoan.CountDocumentsAsync(
            Builders<TaiKhoanDocument>.Filter.Eq(x => x.Email, record.NormalizedEmail),
            cancellationToken: cancellationToken) > 0;
        if (emailExists)
        {
            throw new ConflictAppException("EMAIL_EXISTS", $"Email '{record.NormalizedEmail}' đã được sử dụng.");
        }

        var roleDocs = await _context.VaiTro
            .Find(Builders<VaiTroDocument>.Filter.In(x => x.MaVaiTro, record.RoleCodes))
            .ToListAsync(cancellationToken);

        if (roleDocs.Count != record.RoleCodes.Count)
        {
            throw new BadRequestAppException("ROLE_NOT_FOUND", "Một hoặc nhiều mã vai trò không tồn tại trong hệ thống.");
        }

        var accountOid = ObjectId.GenerateNewId();
        var accountDoc = new TaiKhoanDocument
        {
            Id = accountOid,
            TenDangNhap = record.Username,
            Email = record.NormalizedEmail,
            SoDienThoai = record.PhoneNumber,
            PasswordHash = record.PasswordHash,
            TrangThai = Account.ActiveStatus,
            EmailDaXacThuc = true,
            SoLanDangNhapThatBai = 0,
            NgayTao = record.CreatedAtUtc,
            NgayCapNhat = record.CreatedAtUtc
        };

        if (session is not null)
        {
            await _context.TaiKhoan.InsertOneAsync(session, accountDoc, cancellationToken: cancellationToken);
        }
        else
        {
            await _context.TaiKhoan.InsertOneAsync(accountDoc, cancellationToken: cancellationToken);
        }

        ObjectId? actorOid = ObjectId.TryParse(record.CreatedByAccountId, out var parsedActor) ? parsedActor : null;
        var assignments = roleDocs.Select(r => new TaiKhoanVaiTroDocument
        {
            Id = ObjectId.GenerateNewId(),
            TaiKhoanId = accountOid,
            VaiTroId = r.Id,
            NgayGan = record.CreatedAtUtc,
            NguoiGanId = actorOid,
            LyDo = "Tạo mới bởi ADMIN"
        }).ToList();

        if (assignments.Count > 0)
        {
            if (session is not null)
            {
                await _context.TaiKhoanVaiTro.InsertManyAsync(session, assignments, cancellationToken: cancellationToken);
            }
            else
            {
                await _context.TaiKhoanVaiTro.InsertManyAsync(assignments, cancellationToken: cancellationToken);
            }
        }

        string? staffFullName = null;
        var hasInternalRole = record.RoleCodes.Any(c => !string.Equals(c, Role.CustomerRoleCode, StringComparison.Ordinal));
        if (hasInternalRole && !string.IsNullOrWhiteSpace(record.FullName))
        {
            staffFullName = record.FullName;
            var staffDoc = new HoSoNhanSuDocument
            {
                Id = ObjectId.GenerateNewId(),
                TaiKhoanId = accountOid,
                MaNhanSu = $"NS-{record.CreatedAtUtc:yyMMdd}-{Guid.NewGuid().ToString("N")[..4].ToUpperInvariant()}",
                HoTen = record.FullName,
                SoDienThoai = record.PhoneNumber,
                TrangThai = "HOAT_DONG",
                NgayVaoLam = record.CreatedAtUtc
            };

            if (session is not null)
            {
                await _context.HoSoNhanSu.InsertOneAsync(session, staffDoc, cancellationToken: cancellationToken);
            }
            else
            {
                await _context.HoSoNhanSu.InsertOneAsync(staffDoc, cancellationToken: cancellationToken);
            }
        }

        return new AdminAccountCrudResultDto(
            AccountId: accountOid.ToString(),
            Username: accountDoc.TenDangNhap,
            Email: accountDoc.Email,
            Status: accountDoc.TrangThai,
            PhoneNumber: accountDoc.SoDienThoai,
            Roles: record.RoleCodes,
            StaffFullName: staffFullName,
            OccurredAtUtc: record.CreatedAtUtc,
            Message: $"Đã tạo tài khoản '{accountDoc.TenDangNhap}' thành công.");
    }

    public async Task<AdminAccountCrudResultDto?> UpdateAccountAsync(
        string accountId,
        UpdateAdminAccountRecord record,
        CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(accountId, out var accountOid))
        {
            return null;
        }

        var existing = await _context.TaiKhoan
            .Find(Builders<TaiKhoanDocument>.Filter.Eq(x => x.Id, accountOid))
            .FirstOrDefaultAsync(cancellationToken);

        if (existing is null)
        {
            return null;
        }

        if (!string.Equals(existing.Email, record.Email, StringComparison.OrdinalIgnoreCase))
        {
            var emailTaken = await _context.TaiKhoan.CountDocumentsAsync(
                Builders<TaiKhoanDocument>.Filter.And(
                    Builders<TaiKhoanDocument>.Filter.Eq(x => x.Email, record.Email),
                    Builders<TaiKhoanDocument>.Filter.Ne(x => x.Id, accountOid)),
                cancellationToken: cancellationToken) > 0;

            if (emailTaken)
            {
                throw new ConflictAppException("EMAIL_EXISTS", $"Email '{record.Email}' đã thuộc về tài khoản khác.");
            }
        }

        var update = Builders<TaiKhoanDocument>.Update
            .Set(x => x.Email, record.Email)
            .Set(x => x.SoDienThoai, record.PhoneNumber)
            .Set(x => x.NgayCapNhat, record.UpdatedAtUtc);

        if (!string.IsNullOrWhiteSpace(record.NewPasswordHash))
        {
            update = update.Set(x => x.PasswordHash, record.NewPasswordHash);
        }

        await _context.TaiKhoan.UpdateOneAsync(
            Builders<TaiKhoanDocument>.Filter.Eq(x => x.Id, accountOid),
            update,
            cancellationToken: cancellationToken);

        if (!string.IsNullOrWhiteSpace(record.FullName))
        {
            await _context.HoSoNhanSu.UpdateOneAsync(
                Builders<HoSoNhanSuDocument>.Filter.Eq(x => x.TaiKhoanId, accountOid),
                Builders<HoSoNhanSuDocument>.Update
                    .Set(x => x.HoTen, record.FullName)
                    .Set(x => x.SoDienThoai, record.PhoneNumber),
                cancellationToken: cancellationToken);
        }

        var activeAssignments = await _context.TaiKhoanVaiTro
            .Find(Builders<TaiKhoanVaiTroDocument>.Filter.And(
                Builders<TaiKhoanVaiTroDocument>.Filter.Eq(x => x.TaiKhoanId, accountOid),
                Builders<TaiKhoanVaiTroDocument>.Filter.Or(
                    Builders<TaiKhoanVaiTroDocument>.Filter.Eq(x => x.NgayKetThuc, null),
                    Builders<TaiKhoanVaiTroDocument>.Filter.Gt(x => x.NgayKetThuc, record.UpdatedAtUtc))))
            .ToListAsync(cancellationToken);

        var roleIds = activeAssignments.Select(a => a.VaiTroId).Distinct().ToList();
        var roles = roleIds.Count == 0
            ? Array.Empty<string>()
            : (await _context.VaiTro
                .Find(Builders<VaiTroDocument>.Filter.In(x => x.Id, roleIds))
                .ToListAsync(cancellationToken))
                .Select(r => r.MaVaiTro)
                .ToArray();

        return new AdminAccountCrudResultDto(
            AccountId: accountOid.ToString(),
            Username: existing.TenDangNhap,
            Email: record.Email,
            Status: existing.TrangThai,
            PhoneNumber: record.PhoneNumber,
            Roles: roles,
            StaffFullName: record.FullName,
            OccurredAtUtc: record.UpdatedAtUtc,
            Message: $"Đã cập nhật thông tin tài khoản '{existing.TenDangNhap}'.");
    }

    public async Task<(bool Deleted, string? Username, string? Email)> DeleteAccountAsync(
        string accountId,
        CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(accountId, out var accountOid))
        {
            return (false, null, null);
        }

        var existing = await _context.TaiKhoan
            .Find(Builders<TaiKhoanDocument>.Filter.Eq(x => x.Id, accountOid))
            .FirstOrDefaultAsync(cancellationToken);

        if (existing is null)
        {
            return (false, null, null);
        }

        var session = MongoTransactionContext.CurrentSession;
        var roleFilter = Builders<TaiKhoanVaiTroDocument>.Filter.Eq(x => x.TaiKhoanId, accountOid);
        var accFilter = Builders<TaiKhoanDocument>.Filter.Eq(x => x.Id, accountOid);

        if (session is not null)
        {
            await _context.TaiKhoanVaiTro.DeleteManyAsync(session, roleFilter, cancellationToken: cancellationToken);
            await _context.TaiKhoan.DeleteOneAsync(session, accFilter, cancellationToken: cancellationToken);
        }
        else
        {
            await _context.TaiKhoanVaiTro.DeleteManyAsync(roleFilter, cancellationToken);
            await _context.TaiKhoan.DeleteOneAsync(accFilter, cancellationToken);
        }

        return (true, existing.TenDangNhap, existing.Email);
    }

    public async Task<AdminRoleCrudResultDto> CreateRoleAsync(
        string roleCode,
        string roleName,
        string? description,
        CancellationToken cancellationToken = default)
    {
        var exists = await _context.VaiTro.CountDocumentsAsync(
            Builders<VaiTroDocument>.Filter.Eq(x => x.MaVaiTro, roleCode),
            cancellationToken: cancellationToken) > 0;

        if (exists)
        {
            throw new ConflictAppException("ROLE_CODE_EXISTS", $"Mã vai trò '{roleCode}' đã tồn tại.");
        }

        var doc = new VaiTroDocument
        {
            Id = ObjectId.GenerateNewId(),
            MaVaiTro = roleCode,
            TenVaiTro = roleName,
            MoTa = description
        };

        await _context.VaiTro.InsertOneAsync(doc, cancellationToken: cancellationToken);

        return new AdminRoleCrudResultDto(
            RoleId: doc.Id.ToString(),
            RoleCode: doc.MaVaiTro,
            RoleName: doc.TenVaiTro,
            Description: doc.MoTa,
            Message: $"Đã tạo vai trò '{doc.MaVaiTro}' thành công.");
    }

    public async Task<AdminRoleCrudResultDto?> UpdateRoleAsync(
        string roleId,
        string roleName,
        string? description,
        CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(roleId, out var roleOid))
        {
            return null;
        }

        var existing = await _context.VaiTro
            .Find(Builders<VaiTroDocument>.Filter.Eq(x => x.Id, roleOid))
            .FirstOrDefaultAsync(cancellationToken);

        if (existing is null)
        {
            return null;
        }

        await _context.VaiTro.UpdateOneAsync(
            Builders<VaiTroDocument>.Filter.Eq(x => x.Id, roleOid),
            Builders<VaiTroDocument>.Update
                .Set(x => x.TenVaiTro, roleName)
                .Set(x => x.MoTa, description),
            cancellationToken: cancellationToken);

        return new AdminRoleCrudResultDto(
            RoleId: existing.Id.ToString(),
            RoleCode: existing.MaVaiTro,
            RoleName: roleName,
            Description: description,
            Message: $"Đã cập nhật vai trò '{existing.MaVaiTro}'.");
    }

    public async Task<(bool Deleted, string? RoleCode)> DeleteRoleAsync(
        string roleId,
        CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(roleId, out var roleOid))
        {
            return (false, null);
        }

        var existing = await _context.VaiTro
            .Find(Builders<VaiTroDocument>.Filter.Eq(x => x.Id, roleOid))
            .FirstOrDefaultAsync(cancellationToken);

        if (existing is null)
        {
            return (false, null);
        }

        if (Role.OfficialRoleCodes.Contains(existing.MaVaiTro, StringComparer.Ordinal))
        {
            throw new ConflictAppException(
                "CANNOT_DELETE_SYSTEM_ROLE",
                $"Không thể xóa vai trò cốt lõi của hệ thống ({existing.MaVaiTro}).");
        }

        var activeCount = await _context.TaiKhoanVaiTro.CountDocumentsAsync(
            Builders<TaiKhoanVaiTroDocument>.Filter.And(
                Builders<TaiKhoanVaiTroDocument>.Filter.Eq(x => x.VaiTroId, roleOid),
                Builders<TaiKhoanVaiTroDocument>.Filter.Or(
                    Builders<TaiKhoanVaiTroDocument>.Filter.Eq(x => x.NgayKetThuc, null),
                    Builders<TaiKhoanVaiTroDocument>.Filter.Gt(x => x.NgayKetThuc, DateTime.UtcNow))),
            cancellationToken: cancellationToken);

        if (activeCount > 0)
        {
            throw new ConflictAppException(
                "ROLE_IN_USE",
                $"Vai trò '{existing.MaVaiTro}' đang được gán cho {activeCount} tài khoản. Vui lòng thu hồi trước khi xóa.");
        }

        await _context.VaiTro.DeleteOneAsync(
            Builders<VaiTroDocument>.Filter.Eq(x => x.Id, roleOid),
            cancellationToken);

        return (true, existing.MaVaiTro);
    }
}
