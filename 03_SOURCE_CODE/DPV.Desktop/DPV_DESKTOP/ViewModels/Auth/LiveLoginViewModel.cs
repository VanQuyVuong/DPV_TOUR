using System.Collections.ObjectModel;
using DPV_DESKTOP.Commands;
using DPV_DESKTOP.Models.Api;
using DPV_DESKTOP.Services.Api;

namespace DPV_DESKTOP.ViewModels.Auth;

public sealed record DesktopRoleOption(
    string RoleCode,
    string DisplayName,
    string Subtitle,
    bool IsDesktopWorkspaceReady);

public sealed class LiveLoginViewModel : ViewModelBase
{
    private readonly IDesktopAuthApiService _authApiService;

    private string _apiBaseUrl;
    private string _username = string.Empty;
    private string _password = string.Empty;
    private string _statusMessage = string.Empty;
    private string _statusTone = "INFO";
    private bool _isRoleSelectionMode;
    private AuthenticatedUserApiDto? _authenticatedUser;

    public LiveLoginViewModel(IDesktopAuthApiService authApiService)
    {
        _authApiService = authApiService ?? throw new ArgumentNullException(nameof(authApiService));
        _apiBaseUrl = _authApiService.ApiBaseUrl;

        PageTitle = "Đăng nhập DPV TOUR Desktop";
        PageSubtitle = "Kết nối trực tiếp DPV Backend API • MongoDB Schema V2";

        RoleOptions = new ObservableCollection<DesktopRoleOption>();
        LoginCommand = new AsyncRelayCommand(LoginAsync, () => !IsLoading);
        EnterRoleCommand = new AsyncRelayCommand<string>(EnterRoleAsync, _ => !IsLoading);
        QuickFillUsernameCommand = new RelayCommand<string>(QuickFillUsername);
        CancelRoleSelectionCommand = new RelayCommand(CancelRoleSelection);
    }

    public event EventHandler<DesktopSessionState>? WorkspaceReady;

    public ObservableCollection<DesktopRoleOption> RoleOptions { get; }

    public string ApiBaseUrl
    {
        get => _apiBaseUrl;
        set => SetProperty(ref _apiBaseUrl, value);
    }

    public string Username
    {
        get => _username;
        set
        {
            if (SetProperty(ref _username, value))
            {
                ClearFeedbackIfError();
            }
        }
    }

    public string Password
    {
        get => _password;
        set
        {
            if (SetProperty(ref _password, value))
            {
                ClearFeedbackIfError();
            }
        }
    }

    public string StatusMessage
    {
        get => _statusMessage;
        private set
        {
            if (SetProperty(ref _statusMessage, value))
            {
                OnPropertyChanged(nameof(HasStatusMessage));
            }
        }
    }

    public string StatusTone
    {
        get => _statusTone;
        private set => SetProperty(ref _statusTone, value);
    }

    public bool HasStatusMessage => !string.IsNullOrWhiteSpace(StatusMessage);

    public bool IsRoleSelectionMode
    {
        get => _isRoleSelectionMode;
        private set
        {
            if (SetProperty(ref _isRoleSelectionMode, value))
            {
                OnPropertyChanged(nameof(IsLoginFormVisible));
            }
        }
    }

    public bool IsLoginFormVisible => !IsRoleSelectionMode;

    public string SignedInBanner => _authenticatedUser is null
        ? string.Empty
        : $"{_authenticatedUser.Username} ({_authenticatedUser.Email})";

    public string LoginButtonText => IsLoading ? "Đang xác thực với Backend..." : "Đăng nhập";

    public AsyncRelayCommand LoginCommand { get; }
    public AsyncRelayCommand<string> EnterRoleCommand { get; }
    public RelayCommand<string> QuickFillUsernameCommand { get; }
    public RelayCommand CancelRoleSelectionCommand { get; }

    public void ShowExternalNotice(string message, string tone = "INFO")
    {
        StatusTone = tone;
        StatusMessage = message;
    }

    public void EnterRoleSelectionForCurrentSession()
    {
        var session = _authApiService.CurrentSession;
        if (session is null)
        {
            IsRoleSelectionMode = false;
            return;
        }

        _authenticatedUser = session.User;
        PopulateRoleOptions(session.User.Roles);
        OnPropertyChanged(nameof(SignedInBanner));
        IsRoleSelectionMode = true;
        StatusTone = "INFO";
        StatusMessage = "Chọn phân hệ làm việc bạn muốn chuyển sang.";
    }

    private void QuickFillUsername(string? username)
    {
        if (string.IsNullOrWhiteSpace(username))
        {
            return;
        }

        Username = username.Trim();
        StatusTone = "INFO";
        StatusMessage = $"Đã điền tên đăng nhập '{Username}'. Nhập mật khẩu nội bộ để đăng nhập thật vào Backend.";
    }

    private void CancelRoleSelection()
    {
        _authApiService.SignOut();
        _authenticatedUser = null;
        RoleOptions.Clear();
        IsRoleSelectionMode = false;
        StatusTone = "INFO";
        StatusMessage = "Đã đăng xuất phiên làm việc.";
    }

    public async Task LoginAsync()
    {
        var username = Username.Trim();
        if (string.IsNullOrWhiteSpace(username))
        {
            SetFeedback("Vui lòng nhập tên đăng nhập (ten_dang_nhap), ví dụ: demo_admin, demo_truongban, demo_hdv.", "ERROR");
            return;
        }

        if (string.IsNullOrEmpty(Password))
        {
            SetFeedback("Vui lòng nhập mật khẩu.", "ERROR");
            return;
        }

        SetBusy(true);
        try
        {
            _authApiService.ConfigureApiBaseUrl(ApiBaseUrl);
            var loginResponse = await _authApiService.LoginAsync(username, Password);

            // Clear password immediately from ViewModel memory after authentication.
            Password = string.Empty;
            _authenticatedUser = loginResponse.User;
            OnPropertyChanged(nameof(SignedInBanner));

            var roles = loginResponse.User.Roles ?? Array.Empty<string>();
            if (roles.Count == 0)
            {
                _authApiService.SignOut();
                SetFeedback("Tài khoản này chưa được gán vai trò hiệu lực nào trong TAI_KHOAN_VAI_TRO.", "ERROR");
                return;
            }

            PopulateRoleOptions(roles);

            var readyDesktopRoles = RoleOptions.Where(r => r.IsDesktopWorkspaceReady).ToList();
            if (roles.Count == 1 && readyDesktopRoles.Count == 1)
            {
                await VerifyAndOpenRoleAsync(readyDesktopRoles[0].RoleCode);
                return;
            }

            if (readyDesktopRoles.Count == 0)
            {
                if (roles.Contains("QUAN_LY_TONG", StringComparer.OrdinalIgnoreCase))
                {
                    await _authApiService.VerifyWorkspaceAccessAsync("QUAN_LY_TONG");
                    SetFeedback(
                        "Xác thực QUAN_LY_TONG thành công với Backend! Tuy nhiên các API nghiệp vụ MGR-01..MGR-03 đang được thành viên Manager triển khai nên Desktop chưa mở màn hình thật cho vai trò này.",
                        "WARNING");
                }
                else
                {
                    SetFeedback(
                        $"Tài khoản '{loginResponse.User.Username}' chỉ có vai trò {string.Join(", ", roles)} — vai trò Khách hàng sử dụng bản Web (http://localhost:3000/auth/login).",
                        "WARNING");
                }

                _authApiService.SignOut();
                return;
            }

            IsRoleSelectionMode = true;
            SetFeedback("Đăng nhập thành công! Chọn vai trò để mở không gian làm việc Desktop.", "SUCCESS");
        }
        catch (ArgumentException ex)
        {
            SetFeedback(ex.Message, "ERROR");
        }
        catch (DesktopApiException ex)
        {
            SetFeedback(ex.ToUserMessage(), ex.StatusCode == 423 ? "WARNING" : "ERROR");
        }
        catch (Exception ex)
        {
            SetFeedback($"Lỗi không mong đợi khi đăng nhập: {ex.Message}", "ERROR");
        }
        finally
        {
            SetBusy(false);
        }
    }

    public async Task EnterRoleAsync(string? roleCode)
    {
        if (string.IsNullOrWhiteSpace(roleCode))
        {
            return;
        }

        SetBusy(true);
        try
        {
            await VerifyAndOpenRoleAsync(roleCode);
        }
        catch (DesktopApiException ex)
        {
            SetFeedback(ex.ToUserMessage(), "ERROR");
        }
        finally
        {
            SetBusy(false);
        }
    }

    private async Task VerifyAndOpenRoleAsync(string roleCode)
    {
        var normalized = roleCode.Trim().ToUpperInvariant();
        if (!IsDesktopWorkspaceSupported(normalized))
        {
            SetFeedback(
                normalized == "QUAN_LY_TONG"
                    ? "Phân hệ QUAN_LY_TONG (MGR-01..MGR-03) đang được thành viên Manager phát triển, chưa có Backend API thật để mở trên Desktop."
                    : "Vai trò KHACH_HANG sử dụng nền tảng Web (http://localhost:3000/auth/login).",
                "WARNING");
            return;
        }

        await _authApiService.VerifyWorkspaceAccessAsync(normalized);
        _authApiService.SetSelectedRole(normalized);

        if (_authApiService.CurrentSession is not null)
        {
            WorkspaceReady?.Invoke(this, _authApiService.CurrentSession);
        }
    }

    private void PopulateRoleOptions(IReadOnlyList<string> roles)
    {
        RoleOptions.Clear();
        foreach (var role in roles)
        {
            var code = role.Trim().ToUpperInvariant();
            var option = code switch
            {
                "ADMIN" => new DesktopRoleOption("ADMIN", "Quản trị hệ thống (ADMIN)", "ADM-01..ADM-05 • Tài khoản, vai trò, nhật ký, hồ sơ, danh mục", true),
                "TRUONG_BAN" => new DesktopRoleOption("TRUONG_BAN", "Trưởng ban (TRUONG_BAN)", "TB-01..TB-06 • Duyệt tour, theo dõi tour & đợt khởi hành phòng ban", true),
                "HDV" => new DesktopRoleOption("HDV", "Hướng dẫn viên (HDV)", "HDV-01..HDV-03 • Lịch phân công, chi tiết đợt & danh sách hành khách", true),
                "QUAN_LY_TONG" => new DesktopRoleOption("QUAN_LY_TONG", "Quản lý tổng (QUAN_LY_TONG)", "Đang được thành viên Manager phát triển Backend MGR-01..03", false),
                "KHACH_HANG" => new DesktopRoleOption("KHACH_HANG", "Khách hàng (KHACH_HANG)", "Sử dụng trên nền tảng Web (http://localhost:3000)", false),
                _ => new DesktopRoleOption(code, code, "Vai trò chưa cấu hình giao diện Desktop", false)
            };
            RoleOptions.Add(option);
        }
    }

    public static bool IsDesktopWorkspaceSupported(string roleCode) =>
        roleCode is "ADMIN" or "TRUONG_BAN" or "HDV";

    private void SetBusy(bool busy)
    {
        IsLoading = busy;
        OnPropertyChanged(nameof(LoginButtonText));
        LoginCommand.RaiseCanExecuteChanged();
        EnterRoleCommand.RaiseCanExecuteChanged();
    }

    private void SetFeedback(string message, string tone)
    {
        StatusTone = tone;
        StatusMessage = message;
    }

    private void ClearFeedbackIfError()
    {
        if (StatusTone == "ERROR")
        {
            StatusMessage = string.Empty;
        }
    }
}
