using System.Collections.ObjectModel;
using DPV_DESKTOP.Commands;
using DPV_DESKTOP.Models.Api;
using DPV_DESKTOP.Services.Api;

namespace DPV_DESKTOP.ViewModels.Admin;

public sealed record CatalogTabDefinition(string Key, string Label, string CollectionName);

public sealed class LiveAdminWorkspaceViewModel : ViewModelBase
{
    private readonly IAdminApiService _adminApi;
    private readonly DesktopSessionState _session;

    private string _activeSection = "DASHBOARD";
    private string _bannerMessage = string.Empty;
    private string _bannerTone = "INFO";

    // ADM-05 Dashboard
    private AdminDashboardSummaryApiResponse? _dashboard;

    // ADM-01 Accounts
    private string _accountSearch = string.Empty;
    private string _accountRoleFilter = "ALL";
    private string _accountStatusFilter = "ALL";
    private int _accountPage = 1;
    private int _accountTotalPages = 1;
    private long _accountTotalCount;
    private AdminAccountSummaryApiDto? _selectedAccount;
    private AdminAccountDetailApiResponse? _selectedAccountDetail;
    private string _statusChangeReason = string.Empty;

    // ADM-02 Roles
    private AdminAccountSummaryApiDto? _selectedRoleAccount;
    private AccountRoleAssignmentsApiResponse? _selectedAccountRoles;
    private string _assignRoleCode = "TRUONG_BAN";
    private string _roleActionReason = string.Empty;

    // ADM-03 Audit Logs
    private string _auditSearch = string.Empty;
    private string _auditActionFilter = string.Empty;
    private string _auditResultFilter = "ALL";
    private int _auditPage = 1;
    private int _auditTotalPages = 1;
    private long _auditTotalCount;
    private AdminAuditLogSummaryApiDto? _selectedAuditLog;
    private AdminAuditLogDetailApiResponse? _selectedAuditLogDetail;

    // ADM-04 Profile
    private AdminSelfProfileApiResponse? _selfProfile;
    private string _profilePhoneNumber = string.Empty;
    private string _profileStaffFullName = string.Empty;
    private string _profileStaffGender = string.Empty;
    private string _profileStaffAddress = string.Empty;
    private string _profileStaffNote = string.Empty;

    // ADM-05 Catalogs
    private string _selectedCatalogType = "departments";
    private string _catalogSearch = string.Empty;
    private int _catalogPage = 1;
    private int _catalogTotalPages = 1;
    private long _catalogTotalCount;
    private string _catalogCollectionName = "BAN";

    public LiveAdminWorkspaceViewModel(IAdminApiService adminApi, DesktopSessionState session)
    {
        _adminApi = adminApi ?? throw new ArgumentNullException(nameof(adminApi));
        _session = session ?? throw new ArgumentNullException(nameof(session));

        PageTitle = "Quản trị hệ thống — ADMIN";
        PageSubtitle = $"Kết nối trực tiếp {_session.ApiBaseUrl} • MongoDB Schema V2";

        RoleFilterOptions = ["ALL", "ADMIN", "QUAN_LY_TONG", "TRUONG_BAN", "HDV", "KHACH_HANG"];
        StatusFilterOptions = ["ALL", "HOAT_DONG", "DA_KHOA"];
        AssignableRoleOptions = ["ADMIN", "QUAN_LY_TONG", "TRUONG_BAN", "HDV", "KHACH_HANG"];
        AuditResultOptions = ["ALL", "THANH_CONG", "THAT_BAI"];
        CatalogTabs =
        [
            new CatalogTabDefinition("departments", "Phòng ban", "BAN"),
            new CatalogTabDefinition("tour-types", "Loại tour", "LOAI_TOUR"),
            new CatalogTabDefinition("countries", "Quốc gia", "QUOC_GIA"),
            new CatalogTabDefinition("provinces", "Tỉnh / Thành", "TINH_THANH"),
            new CatalogTabDefinition("places", "Địa điểm", "DIA_DIEM"),
            new CatalogTabDefinition("languages", "Ngôn ngữ", "NGON_NGU")
        ];

        DashboardRoleBreakdown = new ObservableCollection<AdminDashboardRoleBreakdownApiDto>();
        DashboardRecentLogs = new ObservableCollection<AdminAuditLogSummaryApiDto>();
        DashboardOperationLines = new ObservableCollection<KeyValueDisplayItem>();

        Accounts = new ObservableCollection<AdminAccountSummaryApiDto>();
        RoleCatalog = new ObservableCollection<AdminRoleCatalogItemApiDto>();
        SelectedAccountActiveRoles = new ObservableCollection<AccountActiveRoleItemApiDto>();
        SelectedAccountRoleHistory = new ObservableCollection<AccountRoleHistoryItemApiDto>();

        AuditLogs = new ObservableCollection<AdminAuditLogSummaryApiDto>();
        AuditOldDataItems = new ObservableCollection<KeyValueDisplayItem>();
        AuditNewDataItems = new ObservableCollection<KeyValueDisplayItem>();

        ProfileActiveRoles = new ObservableCollection<AdminAccountRoleApiDto>();
        ProfileInternalRoleCounts = new ObservableCollection<InternalRoleCountApiDto>();

        CatalogItems = new ObservableCollection<AdminCatalogItemApiDto>();

        SelectSectionCommand = new AsyncRelayCommand<string>(SelectSectionAsync);
        RefreshCurrentSectionCommand = new AsyncRelayCommand(RefreshCurrentSectionAsync);
        SwitchRoleCommand = new RelayCommand(() => SwitchRoleRequested?.Invoke(this, EventArgs.Empty));
        SignOutCommand = new RelayCommand(() => SignOutRequested?.Invoke(this, EventArgs.Empty));

        // ADM-01
        SearchAccountsCommand = new AsyncRelayCommand(async () => { _accountPage = 1; await LoadAccountsAsync(); });
        PrevAccountPageCommand = new AsyncRelayCommand(async () => { if (_accountPage > 1) { _accountPage--; await LoadAccountsAsync(); } });
        NextAccountPageCommand = new AsyncRelayCommand(async () => { if (_accountPage < _accountTotalPages) { _accountPage++; await LoadAccountsAsync(); } });
        ToggleSelectedAccountLockCommand = new AsyncRelayCommand(ToggleSelectedAccountLockAsync);

        // ADM-02
        RefreshRolesCommand = new AsyncRelayCommand(LoadRolesSectionAsync);
        AssignRoleCommand = new AsyncRelayCommand(AssignRoleAsync);
        RevokeRoleCommand = new AsyncRelayCommand<string>(RevokeRoleAsync);

        // ADM-03
        SearchAuditLogsCommand = new AsyncRelayCommand(async () => { _auditPage = 1; await LoadAuditLogsAsync(); });
        PrevAuditPageCommand = new AsyncRelayCommand(async () => { if (_auditPage > 1) { _auditPage--; await LoadAuditLogsAsync(); } });
        NextAuditPageCommand = new AsyncRelayCommand(async () => { if (_auditPage < _auditTotalPages) { _auditPage++; await LoadAuditLogsAsync(); } });

        // ADM-04
        SaveProfileCommand = new AsyncRelayCommand(SaveProfileAsync);

        // ADM-05 Catalogs
        SelectCatalogTabCommand = new AsyncRelayCommand<string>(async tab =>
        {
            if (!string.IsNullOrWhiteSpace(tab))
            {
                SelectedCatalogType = tab;
                _catalogPage = 1;
                await LoadCatalogAsync();
            }
        });
        SearchCatalogCommand = new AsyncRelayCommand(async () => { _catalogPage = 1; await LoadCatalogAsync(); });
        PrevCatalogPageCommand = new AsyncRelayCommand(async () => { if (_catalogPage > 1) { _catalogPage--; await LoadCatalogAsync(); } });
        NextCatalogPageCommand = new AsyncRelayCommand(async () => { if (_catalogPage < _catalogTotalPages) { _catalogPage++; await LoadCatalogAsync(); } });
    }

    public event EventHandler? SwitchRoleRequested;
    public event EventHandler? SignOutRequested;
    public event EventHandler<string>? SessionExpired;

    public string CurrentUsername => _session.User.Username;
    public string CurrentEmail => _session.User.Email;
    public string ApiBaseUrl => _session.ApiBaseUrl;
    public bool CanSwitchRole => _session.User.Roles.Count > 1;

    public IReadOnlyList<string> RoleFilterOptions { get; }
    public IReadOnlyList<string> StatusFilterOptions { get; }
    public IReadOnlyList<string> AssignableRoleOptions { get; }
    public IReadOnlyList<string> AuditResultOptions { get; }
    public IReadOnlyList<CatalogTabDefinition> CatalogTabs { get; }

    public ObservableCollection<AdminDashboardRoleBreakdownApiDto> DashboardRoleBreakdown { get; }
    public ObservableCollection<AdminAuditLogSummaryApiDto> DashboardRecentLogs { get; }
    public ObservableCollection<KeyValueDisplayItem> DashboardOperationLines { get; }

    public ObservableCollection<AdminAccountSummaryApiDto> Accounts { get; }
    public ObservableCollection<AdminRoleCatalogItemApiDto> RoleCatalog { get; }
    public ObservableCollection<AccountActiveRoleItemApiDto> SelectedAccountActiveRoles { get; }
    public ObservableCollection<AccountRoleHistoryItemApiDto> SelectedAccountRoleHistory { get; }

    public ObservableCollection<AdminAuditLogSummaryApiDto> AuditLogs { get; }
    public ObservableCollection<KeyValueDisplayItem> AuditOldDataItems { get; }
    public ObservableCollection<KeyValueDisplayItem> AuditNewDataItems { get; }

    public ObservableCollection<AdminAccountRoleApiDto> ProfileActiveRoles { get; }
    public ObservableCollection<InternalRoleCountApiDto> ProfileInternalRoleCounts { get; }

    public ObservableCollection<AdminCatalogItemApiDto> CatalogItems { get; }

    public string ActiveSection
    {
        get => _activeSection;
        private set
        {
            if (SetProperty(ref _activeSection, value))
            {
                OnPropertyChanged(nameof(IsDashboardSection));
                OnPropertyChanged(nameof(IsAccountsSection));
                OnPropertyChanged(nameof(IsRolesSection));
                OnPropertyChanged(nameof(IsAuditLogsSection));
                OnPropertyChanged(nameof(IsProfileSection));
                OnPropertyChanged(nameof(IsCatalogsSection));
                OnPropertyChanged(nameof(ActiveSectionTitle));
            }
        }
    }

    public bool IsDashboardSection => ActiveSection == "DASHBOARD";
    public bool IsAccountsSection => ActiveSection == "ACCOUNTS";
    public bool IsRolesSection => ActiveSection == "ROLES";
    public bool IsAuditLogsSection => ActiveSection == "AUDIT_LOGS";
    public bool IsProfileSection => ActiveSection == "PROFILE";
    public bool IsCatalogsSection => ActiveSection == "CATALOGS";

    public string ActiveSectionTitle => ActiveSection switch
    {
        "DASHBOARD" => "ADM-05 • Tổng quan hệ thống (MongoDB thực tế)",
        "ACCOUNTS" => "ADM-01 • Quản lý tài khoản & Khóa/Mở khóa",
        "ROLES" => "ADM-02 • Danh mục vai trò & Gán/Thu hồi quyền",
        "AUDIT_LOGS" => "ADM-03 • Nhật ký kiểm toán hệ thống (Append-only)",
        "PROFILE" => "ADM-04 • Hồ sơ ADMIN & Chính sách tài khoản đặc quyền",
        "CATALOGS" => "ADM-05 • Danh mục nền tảng (Chỉ đọc)",
        _ => "ADMIN"
    };

    public string BannerMessage
    {
        get => _bannerMessage;
        private set
        {
            if (SetProperty(ref _bannerMessage, value))
            {
                OnPropertyChanged(nameof(HasBanner));
            }
        }
    }

    public string BannerTone
    {
        get => _bannerTone;
        private set => SetProperty(ref _bannerTone, value);
    }

    public bool HasBanner => !string.IsNullOrWhiteSpace(BannerMessage);

    // Dashboard properties
    public AdminDashboardSummaryApiResponse? Dashboard
    {
        get => _dashboard;
        private set
        {
            if (SetProperty(ref _dashboard, value))
            {
                OnPropertyChanged(nameof(HasDashboard));
                OnPropertyChanged(nameof(DashboardGeneratedAtDisplay));
            }
        }
    }

    public bool HasDashboard => Dashboard is not null;
    public string DashboardGeneratedAtDisplay => Dashboard is null
        ? string.Empty
        : $"Cập nhật lúc {Dashboard.GeneratedAtUtc.ToLocalTime():HH:mm:ss dd/MM/yyyy}";

    // ADM-01 properties
    public string AccountSearch { get => _accountSearch; set => SetProperty(ref _accountSearch, value); }
    public string AccountRoleFilter { get => _accountRoleFilter; set => SetProperty(ref _accountRoleFilter, value); }
    public string AccountStatusFilter { get => _accountStatusFilter; set => SetProperty(ref _accountStatusFilter, value); }
    public string AccountPaginationText => $"Trang {_accountPage}/{Math.Max(1, _accountTotalPages)} • Tổng {_accountTotalCount} tài khoản";

    public AdminAccountSummaryApiDto? SelectedAccount
    {
        get => _selectedAccount;
        set
        {
            if (SetProperty(ref _selectedAccount, value))
            {
                OnPropertyChanged(nameof(HasSelectedAccount));
                if (value is not null)
                {
                    _ = LoadAccountDetailAsync(value.AccountId);
                }
                else
                {
                    SelectedAccountDetail = null;
                }
            }
        }
    }

    public bool HasSelectedAccount => SelectedAccount is not null;

    public AdminAccountDetailApiResponse? SelectedAccountDetail
    {
        get => _selectedAccountDetail;
        private set
        {
            if (SetProperty(ref _selectedAccountDetail, value))
            {
                OnPropertyChanged(nameof(HasSelectedAccountDetail));
                OnPropertyChanged(nameof(ToggleLockButtonText));
                OnPropertyChanged(nameof(SelectedAccountLinkedProfileSummary));
            }
        }
    }

    public bool HasSelectedAccountDetail => SelectedAccountDetail is not null;
    public string ToggleLockButtonText => SelectedAccountDetail?.Status == "HOAT_DONG" ? "Khóa tài khoản (DA_KHOA)" : "Mở khóa tài khoản (HOAT_DONG)";

    public string SelectedAccountLinkedProfileSummary
    {
        get
        {
            if (SelectedAccountDetail is null) return string.Empty;
            var parts = new List<string>();
            if (SelectedAccountDetail.StaffProfile is { } sp)
            {
                parts.Add($"Nhân sự: {sp.FullName} ({sp.StaffCode}) — {sp.Status}");
            }
            if (SelectedAccountDetail.CustomerProfile is { } cp)
            {
                parts.Add($"Khách hàng: {cp.FullName} ({cp.CustomerCode})");
            }
            return parts.Count == 0 ? "Chưa gắn hồ sơ nhân sự / khách hàng." : string.Join("\n", parts);
        }
    }

    public string StatusChangeReason { get => _statusChangeReason; set => SetProperty(ref _statusChangeReason, value); }

    // ADM-02 properties
    public AdminAccountSummaryApiDto? SelectedRoleAccount
    {
        get => _selectedRoleAccount;
        set
        {
            if (SetProperty(ref _selectedRoleAccount, value))
            {
                if (value is not null)
                {
                    _ = LoadAccountRolesAsync(value.AccountId);
                }
                else
                {
                    SelectedAccountRoles = null;
                }
            }
        }
    }

    public AccountRoleAssignmentsApiResponse? SelectedAccountRoles
    {
        get => _selectedAccountRoles;
        private set
        {
            if (SetProperty(ref _selectedAccountRoles, value))
            {
                OnPropertyChanged(nameof(HasSelectedAccountRoles));
                OnPropertyChanged(nameof(SelectedRoleAccountHeader));
            }
        }
    }

    public bool HasSelectedAccountRoles => SelectedAccountRoles is not null;
    public string SelectedRoleAccountHeader => SelectedAccountRoles is null
        ? "Chọn một tài khoản ở danh sách bên trái để xem và gán/thu hồi vai trò."
        : $"{SelectedAccountRoles.Username} ({SelectedAccountRoles.Email}) • Trạng thái: {SelectedAccountRoles.Status}";

    public string AssignRoleCode { get => _assignRoleCode; set => SetProperty(ref _assignRoleCode, value); }
    public string RoleActionReason { get => _roleActionReason; set => SetProperty(ref _roleActionReason, value); }

    // ADM-03 properties
    public string AuditSearch { get => _auditSearch; set => SetProperty(ref _auditSearch, value); }
    public string AuditActionFilter { get => _auditActionFilter; set => SetProperty(ref _auditActionFilter, value); }
    public string AuditResultFilter { get => _auditResultFilter; set => SetProperty(ref _auditResultFilter, value); }
    public string AuditPaginationText => $"Trang {_auditPage}/{Math.Max(1, _auditTotalPages)} • Tổng {_auditTotalCount} bản ghi nhật ký";

    public AdminAuditLogSummaryApiDto? SelectedAuditLog
    {
        get => _selectedAuditLog;
        set
        {
            if (SetProperty(ref _selectedAuditLog, value))
            {
                if (value is not null)
                {
                    _ = LoadAuditLogDetailAsync(value.AuditLogId);
                }
                else
                {
                    SelectedAuditLogDetail = null;
                }
            }
        }
    }

    public AdminAuditLogDetailApiResponse? SelectedAuditLogDetail
    {
        get => _selectedAuditLogDetail;
        private set
        {
            if (SetProperty(ref _selectedAuditLogDetail, value))
            {
                OnPropertyChanged(nameof(HasSelectedAuditLogDetail));
            }
        }
    }

    public bool HasSelectedAuditLogDetail => SelectedAuditLogDetail is not null;

    // ADM-04 properties
    public AdminSelfProfileApiResponse? SelfProfile
    {
        get => _selfProfile;
        private set
        {
            if (SetProperty(ref _selfProfile, value))
            {
                OnPropertyChanged(nameof(HasSelfProfile));
                OnPropertyChanged(nameof(HasStaffProfile));
                OnPropertyChanged(nameof(StaffProfileNotice));
            }
        }
    }

    public bool HasSelfProfile => SelfProfile is not null;
    public bool HasStaffProfile => SelfProfile?.StaffProfile is not null;
    public string StaffProfileNotice => HasStaffProfile
        ? $"Hồ sơ nhân sự: {SelfProfile!.StaffProfile!.StaffCode} — {SelfProfile.StaffProfile.Status}"
        : "Tài khoản ADMIN hiện chưa gắn bản ghi HO_SO_NHAN_SU (bình thường với tài khoản quản trị thuần). Bạn vẫn có thể cập nhật số điện thoại tài khoản.";

    public string ProfilePhoneNumber { get => _profilePhoneNumber; set => SetProperty(ref _profilePhoneNumber, value); }
    public string ProfileStaffFullName { get => _profileStaffFullName; set => SetProperty(ref _profileStaffFullName, value); }
    public string ProfileStaffGender { get => _profileStaffGender; set => SetProperty(ref _profileStaffGender, value); }
    public string ProfileStaffAddress { get => _profileStaffAddress; set => SetProperty(ref _profileStaffAddress, value); }
    public string ProfileStaffNote { get => _profileStaffNote; set => SetProperty(ref _profileStaffNote, value); }

    // ADM-05 Catalogs properties
    public string SelectedCatalogType { get => _selectedCatalogType; set => SetProperty(ref _selectedCatalogType, value); }
    public string CatalogSearch { get => _catalogSearch; set => SetProperty(ref _catalogSearch, value); }
    public string CatalogCollectionName { get => _catalogCollectionName; private set => SetProperty(ref _catalogCollectionName, value); }
    public string CatalogPaginationText => $"Collection: {CatalogCollectionName} • Trang {_catalogPage}/{Math.Max(1, _catalogTotalPages)} • Tổng {_catalogTotalCount} mục";

    // Commands
    public AsyncRelayCommand<string> SelectSectionCommand { get; }
    public AsyncRelayCommand RefreshCurrentSectionCommand { get; }
    public RelayCommand SwitchRoleCommand { get; }
    public RelayCommand SignOutCommand { get; }

    public AsyncRelayCommand SearchAccountsCommand { get; }
    public AsyncRelayCommand PrevAccountPageCommand { get; }
    public AsyncRelayCommand NextAccountPageCommand { get; }
    public AsyncRelayCommand ToggleSelectedAccountLockCommand { get; }

    public AsyncRelayCommand RefreshRolesCommand { get; }
    public AsyncRelayCommand AssignRoleCommand { get; }
    public AsyncRelayCommand<string> RevokeRoleCommand { get; }

    public AsyncRelayCommand SearchAuditLogsCommand { get; }
    public AsyncRelayCommand PrevAuditPageCommand { get; }
    public AsyncRelayCommand NextAuditPageCommand { get; }

    public AsyncRelayCommand SaveProfileCommand { get; }

    public AsyncRelayCommand<string> SelectCatalogTabCommand { get; }
    public AsyncRelayCommand SearchCatalogCommand { get; }
    public AsyncRelayCommand PrevCatalogPageCommand { get; }
    public AsyncRelayCommand NextCatalogPageCommand { get; }

    public Task InitializeAsync() => SelectSectionAsync("DASHBOARD");

    public async Task SelectSectionAsync(string? section)
    {
        if (string.IsNullOrWhiteSpace(section))
        {
            return;
        }

        ActiveSection = section.Trim().ToUpperInvariant();
        ClearBanner();
        await RefreshCurrentSectionAsync();
    }

    public Task RefreshCurrentSectionAsync() => ActiveSection switch
    {
        "DASHBOARD" => LoadDashboardAsync(),
        "ACCOUNTS" => LoadAccountsAsync(),
        "ROLES" => LoadRolesSectionAsync(),
        "AUDIT_LOGS" => LoadAuditLogsAsync(),
        "PROFILE" => LoadProfileAsync(),
        "CATALOGS" => LoadCatalogAsync(),
        _ => Task.CompletedTask
    };

    public async Task LoadDashboardAsync()
    {
        await RunSafeAsync(async () =>
        {
            var summary = await _adminApi.GetDashboardAsync(10);
            Dashboard = summary;

            DashboardRoleBreakdown.Clear();
            foreach (var role in summary.Accounts.ByRole)
            {
                DashboardRoleBreakdown.Add(role);
            }

            DashboardRecentLogs.Clear();
            foreach (var log in summary.RecentAuditLogs)
            {
                DashboardRecentLogs.Add(log);
            }

            DashboardOperationLines.Clear();
            DashboardOperationLines.Add(new KeyValueDisplayItem("Tour (TOUR)", FormatBreakdown(summary.Operations.ToursTotal, summary.Operations.ToursByStatus)));
            DashboardOperationLines.Add(new KeyValueDisplayItem("Đợt khởi hành (DOT_KHOI_HANH)", FormatBreakdown(summary.Operations.DeparturesTotal, summary.Operations.DeparturesByStatus)));
            DashboardOperationLines.Add(new KeyValueDisplayItem("Booking (BOOKING)", FormatBreakdown(summary.Operations.BookingsTotal, summary.Operations.BookingsByStatus)));
        });
    }

    public async Task LoadAccountsAsync()
    {
        await RunSafeAsync(async () =>
        {
            var role = AccountRoleFilter == "ALL" ? null : AccountRoleFilter;
            var status = AccountStatusFilter == "ALL" ? null : AccountStatusFilter;
            var paged = await _adminApi.GetAccountsAsync(AccountSearch, role, status, _accountPage, 20);

            _accountTotalCount = paged.TotalCount;
            _accountTotalPages = Math.Max(1, paged.TotalPages);
            OnPropertyChanged(nameof(AccountPaginationText));

            var previousId = SelectedAccount?.AccountId;
            Accounts.Clear();
            foreach (var item in paged.Items)
            {
                Accounts.Add(item);
            }

            if (previousId is not null)
            {
                var matched = Accounts.FirstOrDefault(a => a.AccountId == previousId);
                if (matched is not null)
                {
                    SelectedAccount = matched;
                }
            }
        });
    }

    public async Task LoadAccountDetailAsync(string accountId)
    {
        await RunSafeAsync(async () =>
        {
            SelectedAccountDetail = await _adminApi.GetAccountDetailAsync(accountId);
        });
    }

    public async Task ToggleSelectedAccountLockAsync()
    {
        if (SelectedAccountDetail is null)
        {
            SetBanner("Vui lòng chọn một tài khoản trước khi khóa/mở khóa.", "WARNING");
            return;
        }

        var targetStatus = SelectedAccountDetail.Status == "HOAT_DONG" ? "DA_KHOA" : "HOAT_DONG";
        await RunSafeAsync(async () =>
        {
            var result = await _adminApi.UpdateAccountStatusAsync(SelectedAccountDetail.AccountId, targetStatus, StatusChangeReason);
            StatusChangeReason = string.Empty;
            SetBanner($"{result.Message} (Audit ID: {result.AuditLogId})", "SUCCESS");
            await LoadAccountsAsync();
            await LoadAccountDetailAsync(result.AccountId);
        });
    }

    public async Task LoadRolesSectionAsync()
    {
        await RunSafeAsync(async () =>
        {
            var catalog = await _adminApi.GetRolesAsync(includePermissions: true);
            RoleCatalog.Clear();
            foreach (var item in catalog.Items)
            {
                RoleCatalog.Add(item);
            }

            var pagedAccounts = await _adminApi.GetAccountsAsync(null, null, null, 1, 50);
            Accounts.Clear();
            foreach (var acc in pagedAccounts.Items)
            {
                Accounts.Add(acc);
            }

            if (SelectedRoleAccount is not null)
            {
                var updated = Accounts.FirstOrDefault(a => a.AccountId == SelectedRoleAccount.AccountId);
                if (updated is not null)
                {
                    await LoadAccountRolesAsync(updated.AccountId);
                }
            }
            else if (Accounts.Count > 0)
            {
                SelectedRoleAccount = Accounts[0];
            }
        });
    }

    public async Task LoadAccountRolesAsync(string accountId)
    {
        await RunSafeAsync(async () =>
        {
            var roles = await _adminApi.GetAccountRolesAsync(accountId, 30);
            SelectedAccountRoles = roles;

            SelectedAccountActiveRoles.Clear();
            foreach (var r in roles.ActiveRoles)
            {
                SelectedAccountActiveRoles.Add(r);
            }

            SelectedAccountRoleHistory.Clear();
            foreach (var h in roles.RoleHistory)
            {
                SelectedAccountRoleHistory.Add(h);
            }
        });
    }

    public async Task AssignRoleAsync()
    {
        if (SelectedAccountRoles is null)
        {
            SetBanner("Vui lòng chọn một tài khoản trước khi gán vai trò.", "WARNING");
            return;
        }

        await RunSafeAsync(async () =>
        {
            var res = await _adminApi.AssignAccountRoleAsync(SelectedAccountRoles.AccountId, AssignRoleCode, RoleActionReason);
            RoleActionReason = string.Empty;
            SetBanner($"{res.Message} (Audit ID: {res.AuditLogId})", "SUCCESS");
            await LoadRolesSectionAsync();
        });
    }

    public async Task RevokeRoleAsync(string? roleCode)
    {
        if (SelectedAccountRoles is null || string.IsNullOrWhiteSpace(roleCode))
        {
            return;
        }

        await RunSafeAsync(async () =>
        {
            var res = await _adminApi.RevokeAccountRoleAsync(SelectedAccountRoles.AccountId, roleCode, RoleActionReason);
            RoleActionReason = string.Empty;
            SetBanner($"{res.Message} (Audit ID: {res.AuditLogId})", "SUCCESS");
            await LoadRolesSectionAsync();
        });
    }

    public async Task LoadAuditLogsAsync()
    {
        await RunSafeAsync(async () =>
        {
            var resultFilter = AuditResultFilter == "ALL" ? null : AuditResultFilter;
            var paged = await _adminApi.GetAuditLogsAsync(
                action: AuditActionFilter,
                resourceType: null,
                result: resultFilter,
                search: AuditSearch,
                page: _auditPage,
                pageSize: 20);

            _auditTotalCount = paged.TotalCount;
            _auditTotalPages = Math.Max(1, paged.TotalPages);
            OnPropertyChanged(nameof(AuditPaginationText));

            AuditLogs.Clear();
            foreach (var item in paged.Items)
            {
                AuditLogs.Add(item);
            }
        });
    }

    public async Task LoadAuditLogDetailAsync(string auditLogId)
    {
        await RunSafeAsync(async () =>
        {
            var detail = await _adminApi.GetAuditLogDetailAsync(auditLogId);
            SelectedAuditLogDetail = detail;

            AuditOldDataItems.Clear();
            if (detail.OldData is not null)
            {
                foreach (var kv in detail.OldData)
                {
                    AuditOldDataItems.Add(new KeyValueDisplayItem(kv.Key, kv.Value ?? "(null)"));
                }
            }

            AuditNewDataItems.Clear();
            if (detail.NewData is not null)
            {
                foreach (var kv in detail.NewData)
                {
                    AuditNewDataItems.Add(new KeyValueDisplayItem(kv.Key, kv.Value ?? "(null)"));
                }
            }
        });
    }

    public async Task LoadProfileAsync()
    {
        await RunSafeAsync(async () =>
        {
            var profile = await _adminApi.GetMyProfileAsync();
            ApplyProfile(profile);
        });
    }

    public async Task SaveProfileAsync()
    {
        if (SelfProfile is null)
        {
            return;
        }

        await RunSafeAsync(async () =>
        {
            var request = HasStaffProfile
                ? new UpdateAdminSelfProfileApiRequest(
                    PhoneNumber: ProfilePhoneNumber,
                    FullName: ProfileStaffFullName,
                    Gender: ProfileStaffGender,
                    Address: ProfileStaffAddress,
                    Note: ProfileStaffNote)
                : new UpdateAdminSelfProfileApiRequest(PhoneNumber: ProfilePhoneNumber);

            var updated = await _adminApi.UpdateMyProfileAsync(request);
            ApplyProfile(updated.Profile);
            SetBanner($"{updated.Message} (Audit ID: {updated.AuditLogId})", "SUCCESS");
        });
    }

    private void ApplyProfile(AdminSelfProfileApiResponse profile)
    {
        SelfProfile = profile;
        ProfilePhoneNumber = profile.Account.PhoneNumber ?? string.Empty;
        ProfileStaffFullName = profile.StaffProfile?.FullName ?? string.Empty;
        ProfileStaffGender = profile.StaffProfile?.Gender ?? string.Empty;
        ProfileStaffAddress = profile.StaffProfile?.Address ?? string.Empty;
        ProfileStaffNote = profile.StaffProfile?.Note ?? string.Empty;

        ProfileActiveRoles.Clear();
        foreach (var r in profile.ActiveRoles)
        {
            ProfileActiveRoles.Add(r);
        }

        ProfileInternalRoleCounts.Clear();
        foreach (var c in profile.PrivilegedPolicy.InternalRoleCounts)
        {
            ProfileInternalRoleCounts.Add(c);
        }
    }

    public async Task LoadCatalogAsync()
    {
        await RunSafeAsync(async () =>
        {
            var paged = await _adminApi.GetCatalogAsync(SelectedCatalogType, CatalogSearch, null, _catalogPage, 20);
            CatalogCollectionName = paged.CollectionName;
            _catalogTotalCount = paged.TotalCount;
            _catalogTotalPages = Math.Max(1, paged.TotalPages);
            OnPropertyChanged(nameof(CatalogPaginationText));

            CatalogItems.Clear();
            foreach (var item in paged.Items)
            {
                CatalogItems.Add(item);
            }
        });
    }

    private async Task RunSafeAsync(Func<Task> action)
    {
        IsLoading = true;
        try
        {
            await action();
        }
        catch (DesktopApiException ex)
        {
            if (ex.StatusCode == 401)
            {
                SessionExpired?.Invoke(this, "Phiên đăng nhập ADMIN đã hết hạn hoặc tài khoản đã bị thu hồi quyền. Vui lòng đăng nhập lại.");
                return;
            }

            SetBanner($"[{ex.ErrorCode}] {ex.ToUserMessage()}", "ERROR");
        }
        catch (Exception ex)
        {
            SetBanner($"Lỗi không mong đợi: {ex.Message}", "ERROR");
        }
        finally
        {
            IsLoading = false;
        }
    }

    private void SetBanner(string message, string tone)
    {
        BannerTone = tone;
        BannerMessage = message;
    }

    private void ClearBanner() => BannerMessage = string.Empty;

    private static string FormatBreakdown(long total, Dictionary<string, long> byStatus)
    {
        if (byStatus.Count == 0)
        {
            return $"Tổng: {total}";
        }

        var parts = byStatus.Select(kv => $"{kv.Key}: {kv.Value}");
        return $"Tổng: {total} ({string.Join(" • ", parts)})";
    }
}
