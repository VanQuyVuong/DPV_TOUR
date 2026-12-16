using DPV.Infrastructure.Security;

namespace DPV.IntegrationTests.Security;

public sealed class SecureOtpServiceTests
{
    [Fact]
    public void GenerateCode_ProducesSixNumericDigits()
    {
        var service = CreateService();

        for (var i = 0; i < 20; i++)
        {
            var code = service.GenerateCode();
            Assert.Equal(6, code.Length);
            Assert.All(code, ch => Assert.True(char.IsAsciiDigit(ch)));
        }
    }

    [Fact]
    public void ComputeAndVerifyHash_BindsToNormalizedEmailAndUsesConstantTimeCheck()
    {
        var service = CreateService();
        var hash = service.ComputeHash("User@DPV.VN", "042918");

        Assert.NotEqual("042918", hash);
        Assert.True(service.VerifyHash("user@dpv.vn", "042918", hash));
        Assert.False(service.VerifyHash("other@dpv.vn", "042918", hash));
        Assert.False(service.VerifyHash("user@dpv.vn", "042919", hash));
        Assert.False(service.VerifyHash("user@dpv.vn", "042918", "not-valid-hex!!!"));
    }

    [Fact]
    public void Constructor_RejectsShortSecretKey()
    {
        Assert.Throws<InvalidOperationException>(() =>
            new SecureOtpService(new OtpOptions { SecretKey = "too-short" }));
    }

    private static SecureOtpService CreateService() =>
        new(new OtpOptions
        {
            SecretKey = "unit-test-hmac-secret-key-at-least-32-bytes-long!"
        });
}
