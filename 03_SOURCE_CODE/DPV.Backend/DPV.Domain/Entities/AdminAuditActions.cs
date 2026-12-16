namespace DPV.Domain.Entities;

/// <summary>
/// Standardized UPPER_SNAKE action codes for ADMIN module audit entries in
/// NHAT_KY_HE_THONG and LICH_SU_VAI_TRO (kept separate from SystemAuditLog.cs to avoid merge conflicts).
/// </summary>
public static class AdminAuditActions
{
    public const string AssignRole = "ASSIGN_ROLE";
    public const string RevokeRole = "REVOKE_ROLE";
    public const string UpdateAdminProfile = "UPDATE_ADMIN_PROFILE";
}
