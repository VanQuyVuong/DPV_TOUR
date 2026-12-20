using System.Collections.ObjectModel;
using DPV_DESKTOP.Commands;
using DPV_DESKTOP.Models.Api;
using DPV_DESKTOP.Services.Api;

namespace DPV_DESKTOP.ViewModels.DepartmentHead;

public sealed class LiveDepartmentHeadWorkspaceViewModel : ViewModelBase
{
    private readonly IDepartmentHeadApiService _api;
    private readonly DesktopSessionState _session;

    private string _activeSection = "DASHBOARD";
    private string _bannerMessage = string.Empty;
    private string _bannerTone = "INFO";
    private bool _isScopeNotAssigned;

    // TB-01 Dashboard
    private DepartmentHeadDashboardApiResponse? _dashboard;

    // TB-02 Review Queue
    private string _queueSearch = string.Empty;
    private int _queuePage = 1;
    private int _queueTotalPages = 1;
    private long _queueTotalCount;

    // TB-03 & TB-04 Selected Tour Detail + Actions
    private TourReviewSummaryApiDto? _selectedQueueTour;
    private TourReviewSummaryApiDto? _selectedDepartmentTour;
    private TourReviewDetailApiResponse? _selectedTourDetail;
    private string _requestChangesReason = string.Empty;

    // TB-05 Department Tours
    private string _toursSearch = string.Empty;
    private string _toursStatusFilter = "ALL";
    private int _toursPage = 1;
    private int _toursTotalPages = 1;
    private long _toursTotalCount;

    // TB-06 Departures
    private string _departuresStatusFilter = "ALL";
    private int _departuresPage = 1;
    private int _departuresTotalPages = 1;
    private long _departuresTotalCount;

    public LiveDepartmentHeadWorkspaceViewModel(IDepartmentHeadApiService api, DesktopSessionState session)
    {
        _api = api ?? throw new ArgumentNullException(nameof(api));
        _session = session ?? throw new ArgumentNullException(nameof(session));

        PageTitle = "Phân hệ Trưởng ban — TRUONG_BAN";
        PageSubtitle = $"Kết nối trực tiếp {_session.ApiBaseUrl} • Duyệt tour & theo dõi phòng ban";

        TourStatusFilterOptions = ["ALL", "CHO_DUYET", "DA_DUYET", "TU_CHOI", "CONG_KHAI", "NGUNG_BAN"];
        DepartureStatusFilterOptions = ["ALL", "MOI_TAO", "MO_DANG_KY", "DA_DAY", "DONG_DANG_KY", "DA_KHOI_HANH", "DANG_DI", "DA_HOAN_THANH", "DA_HUY"];

        AssignedDepartments = new ObservableCollection<AssignedDepartmentApiDto>();
        StatusSummaryLines = new ObservableCollection<KeyValueDisplayItem>();
        DashboardPendingReviews = new ObservableCollection<TourReviewSummaryApiDto>();
        DashboardUpcomingDepartures = new ObservableCollection<DepartmentDepartureSummaryApiDto>();

        ReviewQueue = new ObservableCollection<TourReviewSummaryApiDto>();
        DepartmentTours = new ObservableCollection<TourReviewSummaryApiDto>();
        Departures = new ObservableCollection<DepartmentDepartureSummaryApiDto>();

        TourPlaces = new ObservableCollection<TourPlaceDetailApiDto>();
        TourDeparturesBrief = new ObservableCollection<TourDepartureBriefApiDto>();
        TourReviewHistory = new ObservableCollection<TourReviewHistoryItemApiDto>();

        SelectSectionCommand = new AsyncRelayCommand<string>(SelectSectionAsync);
        RefreshCurrentSectionCommand = new AsyncRelayCommand(RefreshCurrentSectionAsync);
        SwitchRoleCommand = new RelayCommand(() => SwitchRoleRequested?.Invoke(this, EventArgs.Empty));
        SignOutCommand = new RelayCommand(() => SignOutRequested?.Invoke(this, EventArgs.Empty));

        OpenTourReviewCommand = new AsyncRelayCommand<string>(OpenTourReviewAsync);
        SearchQueueCommand = new AsyncRelayCommand(async () => { _queuePage = 1; await LoadReviewQueueAsync(); });
        PrevQueuePageCommand = new AsyncRelayCommand(async () => { if (_queuePage > 1) { _queuePage--; await LoadReviewQueueAsync(); } });
        NextQueuePageCommand = new AsyncRelayCommand(async () => { if (_queuePage < _queueTotalPages) { _queuePage++; await LoadReviewQueueAsync(); } });

        ApproveSelectedTourCommand = new AsyncRelayCommand(ApproveSelectedTourAsync);
        RequestChangesSelectedTourCommand = new AsyncRelayCommand(RequestChangesSelectedTourAsync);

        SearchToursCommand = new AsyncRelayCommand(async () => { _toursPage = 1; await LoadDepartmentToursAsync(); });
        PrevToursPageCommand = new AsyncRelayCommand(async () => { if (_toursPage > 1) { _toursPage--; await LoadDepartmentToursAsync(); } });
        NextToursPageCommand = new AsyncRelayCommand(async () => { if (_toursPage < _toursTotalPages) { _toursPage++; await LoadDepartmentToursAsync(); } });

        SearchDeparturesCommand = new AsyncRelayCommand(async () => { _departuresPage = 1; await LoadDeparturesAsync(); });
        PrevDeparturesPageCommand = new AsyncRelayCommand(async () => { if (_departuresPage > 1) { _departuresPage--; await LoadDeparturesAsync(); } });
        NextDeparturesPageCommand = new AsyncRelayCommand(async () => { if (_departuresPage < _departuresTotalPages) { _departuresPage++; await LoadDeparturesAsync(); } });
    }

    public event EventHandler? SwitchRoleRequested;
    public event EventHandler? SignOutRequested;
    public event EventHandler<string>? SessionExpired;

    public string CurrentUsername => _session.User.Username;
    public string CurrentEmail => _session.User.Email;
    public string ApiBaseUrl => _session.ApiBaseUrl;
    public bool CanSwitchRole => _session.User.Roles.Count > 1;

    public IReadOnlyList<string> TourStatusFilterOptions { get; }
    public IReadOnlyList<string> DepartureStatusFilterOptions { get; }

    public ObservableCollection<AssignedDepartmentApiDto> AssignedDepartments { get; }
    public ObservableCollection<KeyValueDisplayItem> StatusSummaryLines { get; }
    public ObservableCollection<TourReviewSummaryApiDto> DashboardPendingReviews { get; }
    public ObservableCollection<DepartmentDepartureSummaryApiDto> DashboardUpcomingDepartures { get; }

    public ObservableCollection<TourReviewSummaryApiDto> ReviewQueue { get; }
    public ObservableCollection<TourReviewSummaryApiDto> DepartmentTours { get; }
    public ObservableCollection<DepartmentDepartureSummaryApiDto> Departures { get; }

    public ObservableCollection<TourPlaceDetailApiDto> TourPlaces { get; }
    public ObservableCollection<TourDepartureBriefApiDto> TourDeparturesBrief { get; }
    public ObservableCollection<TourReviewHistoryItemApiDto> TourReviewHistory { get; }

    public string ActiveSection
    {
        get => _activeSection;
        private set
        {
            if (SetProperty(ref _activeSection, value))
            {
                OnPropertyChanged(nameof(IsDashboardSection));
                OnPropertyChanged(nameof(IsReviewQueueSection));
                OnPropertyChanged(nameof(IsToursSection));
                OnPropertyChanged(nameof(IsDeparturesSection));
                OnPropertyChanged(nameof(ActiveSectionTitle));
            }
        }
    }

    public bool IsDashboardSection => ActiveSection == "DASHBOARD";
    public bool IsReviewQueueSection => ActiveSection == "REVIEW_QUEUE";
    public bool IsToursSection => ActiveSection == "TOURS";
    public bool IsDeparturesSection => ActiveSection == "DEPARTURES";

    public string ActiveSectionTitle => ActiveSection switch
    {
        "DASHBOARD" => "TB-01 • Tổng quan phòng ban được phân công",
        "REVIEW_QUEUE" => "TB-02 / TB-03 / TB-04 • Hàng chờ duyệt & Quyết định phê duyệt tour",
        "TOURS" => "TB-05 • Danh sách tour trong phạm vi phòng ban",
        "DEPARTURES" => "TB-06 • Tổng quan đợt khởi hành (không PII / không tài chính)",
        _ => "TRUONG_BAN"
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

    public string BannerTone { get => _bannerTone; private set => SetProperty(ref _bannerTone, value); }
    public bool HasBanner => !string.IsNullOrWhiteSpace(BannerMessage);

    public bool IsScopeNotAssigned
    {
        get => _isScopeNotAssigned;
        private set => SetProperty(ref _isScopeNotAssigned, value);
    }

    public DepartmentHeadDashboardApiResponse? Dashboard
    {
        get => _dashboard;
        private set
        {
            if (SetProperty(ref _dashboard, value))
            {
                OnPropertyChanged(nameof(SeatsSummaryText));
            }
        }
    }

    public string SeatsSummaryText => Dashboard is null
        ? "0 / 0 chỗ"
        : $"{Dashboard.SeatsBooked} / {Dashboard.SeatsCapacity} chỗ";

    // TB-02
    public string QueueSearch { get => _queueSearch; set => SetProperty(ref _queueSearch, value); }
    public string QueuePaginationText => $"Trang {_queuePage}/{Math.Max(1, _queueTotalPages)} • Tổng {_queueTotalCount} tour chờ duyệt";

    public TourReviewSummaryApiDto? SelectedQueueTour
    {
        get => _selectedQueueTour;
        set
        {
            if (SetProperty(ref _selectedQueueTour, value) && value is not null)
            {
                _ = LoadTourDetailAsync(value.TourId);
            }
        }
    }

    public TourReviewSummaryApiDto? SelectedDepartmentTour
    {
        get => _selectedDepartmentTour;
        set
        {
            if (SetProperty(ref _selectedDepartmentTour, value) && value is not null)
            {
                _ = LoadTourDetailAsync(value.TourId);
            }
        }
    }

    public TourReviewDetailApiResponse? SelectedTourDetail
    {
        get => _selectedTourDetail;
        private set
        {
            if (SetProperty(ref _selectedTourDetail, value))
            {
                OnPropertyChanged(nameof(HasSelectedTourDetail));
                OnPropertyChanged(nameof(CanApproveSelectedTour));
                OnPropertyChanged(nameof(CanRequestChangesSelectedTour));
                OnPropertyChanged(nameof(SelectedTourCoverImageUri));
                OnPropertyChanged(nameof(HasSelectedTourCoverImage));
                OnPropertyChanged(nameof(SelectedTourMediaSummary));
            }
        }
    }

    public bool HasSelectedTourDetail => SelectedTourDetail is not null;
    public bool CanApproveSelectedTour => SelectedTourDetail?.CanApprove == true;
    public bool CanRequestChangesSelectedTour => SelectedTourDetail?.CanRequestChanges == true;

    public string? SelectedTourCoverImageUri
    {
        get
        {
            var raw = SelectedTourDetail?.CoverImageUrl?.Trim();
            if (string.IsNullOrWhiteSpace(raw))
            {
                return null;
            }

            var resolved = raw.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                           raw.StartsWith("https://", StringComparison.OrdinalIgnoreCase)
                ? raw
                : $"{_session.ApiBaseUrl.TrimEnd('/')}/{(raw.StartsWith('/') ? raw[1..] : raw)}";

            if (!Uri.TryCreate(resolved, UriKind.Absolute, out var uri))
            {
                return null;
            }

            var path = uri.AbsolutePath.ToLowerInvariant();
            if (path.EndsWith(".jpg") || path.EndsWith(".jpeg") || path.EndsWith(".png") ||
                path.EndsWith(".webp") || path.EndsWith(".bmp") || path.EndsWith(".gif"))
            {
                return uri.ToString();
            }

            return null;
        }
    }

    public bool HasSelectedTourCoverImage => !string.IsNullOrWhiteSpace(SelectedTourCoverImageUri);

    public string SelectedTourMediaSummary
    {
        get
        {
            if (SelectedTourDetail is null)
            {
                return string.Empty;
            }

            var hasCover = !string.IsNullOrWhiteSpace(SelectedTourDetail.CoverImageUrl);
            var extraCount = SelectedTourDetail.Images?.Count ?? 0;
            if (!hasCover && extraCount == 0)
            {
                return "Tour chưa có ảnh bìa hoặc bộ ảnh đính kèm.";
            }

            return hasCover
                ? $"Ảnh bìa: {SelectedTourDetail.CoverImageUrl} • Bộ ảnh đính kèm: {extraCount} ảnh"
                : $"Bộ ảnh đính kèm: {extraCount} ảnh";
        }
    }

    public string RequestChangesReason { get => _requestChangesReason; set => SetProperty(ref _requestChangesReason, value); }

    // TB-05
    public string ToursSearch { get => _toursSearch; set => SetProperty(ref _toursSearch, value); }
    public string ToursStatusFilter { get => _toursStatusFilter; set => SetProperty(ref _toursStatusFilter, value); }
    public string ToursPaginationText => $"Trang {_toursPage}/{Math.Max(1, _toursTotalPages)} • Tổng {_toursTotalCount} tour";

    // TB-06
    public string DeparturesStatusFilter { get => _departuresStatusFilter; set => SetProperty(ref _departuresStatusFilter, value); }
    public string DeparturesPaginationText => $"Trang {_departuresPage}/{Math.Max(1, _departuresTotalPages)} • Tổng {_departuresTotalCount} đợt khởi hành";

    // Commands
    public AsyncRelayCommand<string> SelectSectionCommand { get; }
    public AsyncRelayCommand RefreshCurrentSectionCommand { get; }
    public RelayCommand SwitchRoleCommand { get; }
    public RelayCommand SignOutCommand { get; }

    public AsyncRelayCommand<string> OpenTourReviewCommand { get; }
    public AsyncRelayCommand SearchQueueCommand { get; }
    public AsyncRelayCommand PrevQueuePageCommand { get; }
    public AsyncRelayCommand NextQueuePageCommand { get; }
    public AsyncRelayCommand ApproveSelectedTourCommand { get; }
    public AsyncRelayCommand RequestChangesSelectedTourCommand { get; }

    public AsyncRelayCommand SearchToursCommand { get; }
    public AsyncRelayCommand PrevToursPageCommand { get; }
    public AsyncRelayCommand NextToursPageCommand { get; }

    public AsyncRelayCommand SearchDeparturesCommand { get; }
    public AsyncRelayCommand PrevDeparturesPageCommand { get; }
    public AsyncRelayCommand NextDeparturesPageCommand { get; }

    public Task InitializeAsync() => SelectSectionAsync("DASHBOARD");

    public async Task SelectSectionAsync(string? section)
    {
        if (string.IsNullOrWhiteSpace(section))
        {
            return;
        }

        ActiveSection = section.Trim().ToUpperInvariant();
        BannerMessage = string.Empty;
        await RefreshCurrentSectionAsync();
    }

    public Task RefreshCurrentSectionAsync() => ActiveSection switch
    {
        "DASHBOARD" => LoadDashboardAsync(),
        "REVIEW_QUEUE" => LoadReviewQueueAsync(),
        "TOURS" => LoadDepartmentToursAsync(),
        "DEPARTURES" => LoadDeparturesAsync(),
        _ => Task.CompletedTask
    };

    public async Task LoadDashboardAsync()
    {
        await RunSafeAsync(async () =>
        {
            var data = await _api.GetDashboardAsync();
            IsScopeNotAssigned = false;
            Dashboard = data;

            AssignedDepartments.Clear();
            foreach (var d in data.Departments) AssignedDepartments.Add(d);

            StatusSummaryLines.Clear();
            foreach (var kv in data.TourCountsByStatus)
            {
                StatusSummaryLines.Add(new KeyValueDisplayItem(kv.Key, kv.Value.ToString()));
            }

            DashboardPendingReviews.Clear();
            foreach (var t in data.PendingReviews) DashboardPendingReviews.Add(t);

            DashboardUpcomingDepartures.Clear();
            foreach (var dep in data.UpcomingDepartures) DashboardUpcomingDepartures.Add(dep);
        });
    }

    public async Task LoadReviewQueueAsync()
    {
        await RunSafeAsync(async () =>
        {
            var paged = await _api.GetReviewQueueAsync(QueueSearch, null, _queuePage, 20);
            IsScopeNotAssigned = false;
            _queueTotalCount = paged.TotalCount;
            _queueTotalPages = Math.Max(1, paged.TotalPages);
            OnPropertyChanged(nameof(QueuePaginationText));

            ReviewQueue.Clear();
            foreach (var item in paged.Items) ReviewQueue.Add(item);
        });
    }

    public async Task OpenTourReviewAsync(string? tourId)
    {
        if (string.IsNullOrWhiteSpace(tourId))
        {
            return;
        }

        ActiveSection = "REVIEW_QUEUE";
        await LoadReviewQueueAsync();
        await LoadTourDetailAsync(tourId);
    }

    public async Task LoadTourDetailAsync(string tourId)
    {
        await RunSafeAsync(async () =>
        {
            var detail = await _api.GetTourDetailAsync(tourId);
            IsScopeNotAssigned = false;
            SelectedTourDetail = detail;

            TourPlaces.Clear();
            foreach (var p in detail.Places) TourPlaces.Add(p);

            TourDeparturesBrief.Clear();
            foreach (var d in detail.DeparturesSummary) TourDeparturesBrief.Add(d);

            TourReviewHistory.Clear();
            foreach (var h in detail.ReviewHistory) TourReviewHistory.Add(h);
        });
    }

    public async Task ApproveSelectedTourAsync()
    {
        if (SelectedTourDetail is null)
        {
            SetBanner("Vui lòng chọn một tour chờ duyệt.", "WARNING");
            return;
        }

        await RunSafeAsync(async () =>
        {
            var res = await _api.ApproveTourAsync(SelectedTourDetail.TourId);
            SetBanner($"{res.Message} ({res.PreviousStatus} → {res.Status}, Audit ID: {res.AuditLogId})", "SUCCESS");
            await LoadTourDetailAsync(res.TourId);
            await LoadReviewQueueAsync();
        });
    }

    public async Task RequestChangesSelectedTourAsync()
    {
        if (SelectedTourDetail is null)
        {
            SetBanner("Vui lòng chọn một tour cần yêu cầu chỉnh sửa.", "WARNING");
            return;
        }

        var reason = RequestChangesReason.Trim();
        if (reason.Length < 10)
        {
            SetBanner("Lý do yêu cầu chỉnh sửa phải có tối thiểu 10 ký tự (tối đa 1000 ký tự).", "WARNING");
            return;
        }

        await RunSafeAsync(async () =>
        {
            var res = await _api.RequestTourChangesAsync(SelectedTourDetail.TourId, reason);
            RequestChangesReason = string.Empty;
            SetBanner($"{res.Message} ({res.PreviousStatus} → {res.Status}, Audit ID: {res.AuditLogId})", "SUCCESS");
            await LoadTourDetailAsync(res.TourId);
            await LoadReviewQueueAsync();
        });
    }

    public async Task LoadDepartmentToursAsync()
    {
        await RunSafeAsync(async () =>
        {
            var status = ToursStatusFilter == "ALL" ? null : ToursStatusFilter;
            var paged = await _api.GetDepartmentToursAsync(status, ToursSearch, null, _toursPage, 20);
            IsScopeNotAssigned = false;
            _toursTotalCount = paged.TotalCount;
            _toursTotalPages = Math.Max(1, paged.TotalPages);
            OnPropertyChanged(nameof(ToursPaginationText));

            DepartmentTours.Clear();
            foreach (var item in paged.Items) DepartmentTours.Add(item);
        });
    }

    public async Task LoadDeparturesAsync()
    {
        await RunSafeAsync(async () =>
        {
            var status = DeparturesStatusFilter == "ALL" ? null : DeparturesStatusFilter;
            var paged = await _api.GetDeparturesAsync(status, null, _departuresPage, 20);
            IsScopeNotAssigned = false;
            _departuresTotalCount = paged.TotalCount;
            _departuresTotalPages = Math.Max(1, paged.TotalPages);
            OnPropertyChanged(nameof(DeparturesPaginationText));

            Departures.Clear();
            foreach (var item in paged.Items) Departures.Add(item);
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
                SessionExpired?.Invoke(this, "Phiên đăng nhập TRUONG_BAN đã hết hạn. Vui lòng đăng nhập lại.");
                return;
            }

            if (string.Equals(ex.ErrorCode, "DEPARTMENT_SCOPE_NOT_ASSIGNED", StringComparison.OrdinalIgnoreCase))
            {
                IsScopeNotAssigned = true;
                SetBanner(
                    "Tài khoản TRUONG_BAN này hiện chưa có hồ sơ nhân sự (HO_SO_NHAN_SU) và phân công phòng ban hiệu lực (PHAN_CONG_BAN với vi_tri_trong_ban = TRUONG_BAN, trang_thai = DANG_THAM_GIA). Khi có dữ liệu phân công phòng ban, dashboard và hàng chờ duyệt sẽ hiển thị ngay.",
                    "WARNING");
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
}
