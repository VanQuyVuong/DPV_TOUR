namespace DPV.Domain.Enums;

public static class PassengerType
{
    public const string NguoiLon = "NGUOI_LON";
    public const string TreEm = "TRE_EM";
    public const string EmBe = "EM_BE";

    public static bool IsValid(string? value) =>
        value is NguoiLon or TreEm or EmBe;
}
