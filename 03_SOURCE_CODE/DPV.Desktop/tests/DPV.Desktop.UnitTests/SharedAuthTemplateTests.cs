using DPV_DESKTOP.Models.Auth;
using DPV_DESKTOP.Navigation;
using DPV_DESKTOP.Services.Auth;
using DPV_DESKTOP.ViewModels.Auth;

namespace DPV.Desktop.UnitTests;

public sealed class SharedAuthTemplateTests
{
    [Fact]
    public void AuthShellViewModel_Starts_On_Login_And_Navigates_All_Four_Desktop_Auth_Routes()
    {
        var shell = new AuthShellViewModel();

        Assert.Equal(DesktopAuthRoute.Login, shell.Navigation.CurrentRoute);
        Assert.IsType<LoginViewModel>(shell.CurrentViewModel);
        Assert.Equal("DPVDESKAuthDangNhap", shell.CurrentRouteLabel);

        shell.Navigation.NavigateTo(DesktopAuthRoute.ForgotPassword);
        Assert.IsType<ForgotPasswordViewModel>(shell.CurrentViewModel);
        Assert.Equal("DPVDESKAuthQuenMatKhau", shell.CurrentRouteLabel);

        shell.Navigation.NavigateTo(DesktopAuthRoute.VerifyOtp);
        Assert.IsType<VerifyOtpViewModel>(shell.CurrentViewModel);
        Assert.Equal("DPVDESKAuthXacThucOTP", shell.CurrentRouteLabel);

        shell.Navigation.NavigateTo(DesktopAuthRoute.ResetPassword);
        Assert.IsType<ResetPasswordViewModel>(shell.CurrentViewModel);
        Assert.Equal("DPVDESKAuthDatLaiMatKhau", shell.CurrentRouteLabel);
    }

    [Theory]
    [InlineData("admin@dpv.vn", DesktopAuthRole.Admin, "ADMIN")]
    [InlineData("manager@dpv.vn", DesktopAuthRole.QuanLyTong, "QUAN_LY_TONG")]
    [InlineData("truongban@dpv.vn", DesktopAuthRole.TruongBan, "TRUONG_BAN")]
    public void MockAuthService_Maps_Internal_Desktop_Roles_Correctly(
        string email,
        DesktopAuthRole expectedRole,
        string expectedRoleCode)
    {
        var service = new DesktopAuthMockService();

        var result = service.SimulateLogin(email, "SampleInput99", simulateInvalid: false);

        Assert.Equal(DesktopLoginOutcome.Authenticated, result.Outcome);
        Assert.NotNull(result.User);
        Assert.Equal(expectedRole, result.User!.Role);
        Assert.Equal(expectedRoleCode, result.User.RoleCode);
    }

    [Theory]
    [InlineData("hoangnam.dev@gmail.com")]
    [InlineData("tuananh.hdv@dpv.vn")]
    public void MockAuthService_Blocks_WebOnly_Accounts_On_Desktop(string webOnlyEmail)
    {
        var service = new DesktopAuthMockService();

        var result = service.SimulateLogin(webOnlyEmail, "SampleInput99", simulateInvalid: false);

        Assert.Equal(DesktopLoginOutcome.WebOnlyRole, result.Outcome);
        Assert.Null(result.User);
    }

    [Fact]
    public void MockAuthService_Supports_Simulated_Invalid_Credentials()
    {
        var service = new DesktopAuthMockService();

        var result = service.SimulateLogin("admin@dpv.vn", "SampleInput99", simulateInvalid: true);

        Assert.Equal(DesktopLoginOutcome.InvalidCredentials, result.Outcome);
        Assert.Null(result.User);
    }

    [Fact]
    public void MockAuthService_Validates_Otp_Valid_Invalid_And_Expired_States()
    {
        var service = new DesktopAuthMockService();

        var valid = service.ValidateResetOtp("123456", "manager@dpv.vn", forceExpired: false);
        Assert.Equal(DesktopOtpStatus.Verified, valid.Status);
        Assert.False(string.IsNullOrWhiteSpace(valid.MockResetToken));

        var invalid = service.ValidateResetOtp("999999", "manager@dpv.vn", forceExpired: false);
        Assert.Equal(DesktopOtpStatus.Invalid, invalid.Status);
        Assert.Null(invalid.MockResetToken);

        var expiredByCode = service.ValidateResetOtp("000000", "manager@dpv.vn", forceExpired: false);
        Assert.Equal(DesktopOtpStatus.Expired, expiredByCode.Status);

        var expiredByFlag = service.ValidateResetOtp("123456", "manager@dpv.vn", forceExpired: true);
        Assert.Equal(DesktopOtpStatus.Expired, expiredByFlag.Status);
    }

    [Fact]
    public void MockAuthService_Evaluates_Password_Policy_Rules()
    {
        var service = new DesktopAuthMockService();

        var weak = service.EvaluatePasswordRules("abc");
        Assert.False(weak.IsValid);
        Assert.False(weak.MinLength);

        var medium = service.EvaluatePasswordRules("abcdefgh");
        Assert.False(medium.IsValid);
        Assert.True(medium.MinLength);
        Assert.False(medium.HasUppercase);
        Assert.False(medium.HasDigit);

        var strong = service.EvaluatePasswordRules("SecurePass99");
        Assert.True(strong.IsValid);
        Assert.True(strong.MinLength);
        Assert.True(strong.HasUppercase);
        Assert.True(strong.HasLowercase);
        Assert.True(strong.HasDigit);
    }

    [Fact]
    public void LoginViewModel_Shows_Validation_Errors_For_Invalid_Email_And_Empty_Password()
    {
        var service = new DesktopAuthMockService();
        var nav = new DesktopAuthNavigationService();
        var vm = new LoginViewModel(service, nav)
        {
            Email = "khong-hop-le",
            Password = string.Empty
        };

        vm.LoginCommand.Execute(null);

        Assert.True(vm.HasEmailError);
        Assert.True(vm.HasPasswordError);
    }

    [Fact]
    public void VerifyOtpViewModel_Requires_Six_Digits_And_Supports_Expire_Resend_Flow()
    {
        var service = new DesktopAuthMockService();
        var nav = new DesktopAuthNavigationService();
        nav.FlowContext.PendingResetEmail = "admin@dpv.vn";

        var vm = new VerifyOtpViewModel(service, nav);
        vm.OnNavigatedTo();

        Assert.Equal("admin@dpv.vn", vm.Email);
        Assert.False(vm.CanVerify);
        Assert.False(vm.CanResend); // Đang trong thời gian chờ gửi lại mô phỏng

        vm.OtpCode = "123";
        Assert.False(vm.CanVerify);

        vm.OtpCode = "123456";
        Assert.True(vm.CanVerify);

        vm.SimulateExpireCommand.Execute(null);
        Assert.Equal(DesktopOtpStatus.Expired, vm.OtpStatus);
        Assert.True(vm.CanResend);
    }

    [Fact]
    public void ResetPasswordViewModel_Rejects_Weak_Or_Mismatched_Passwords()
    {
        var service = new DesktopAuthMockService();
        var nav = new DesktopAuthNavigationService();
        nav.FlowContext.PendingResetEmail = "truongban@dpv.vn";
        nav.FlowContext.VerifiedResetToken = "DPV-DESK-RST-TRUO-2026";

        var vm = new ResetPasswordViewModel(service, nav);
        vm.OnNavigatedTo();

        vm.NewPassword = "weak";
        vm.ConfirmPassword = "different";
        vm.SubmitResetCommand.Execute(null);

        Assert.True(vm.HasNewPasswordError);
        Assert.True(vm.HasConfirmPasswordError);
        Assert.False(vm.IsCompleted);
    }
}
