namespace DPV.Infrastructure.Email;

public sealed class SmtpOptions
{
    public const string SectionName = "Smtp";

    public string Host { get; set; } = string.Empty;
    public int Port { get; set; } = 1025;
    public bool UseSsl { get; set; }
    public bool UseStartTls { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FromAddress { get; set; } = "no-reply@dpv-tour.local";
    public string FromName { get; set; } = "DPV TOUR";
    public int TimeoutSeconds { get; set; } = 15;
}
